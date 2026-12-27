using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;
using System.Threading.Tasks;
using Cubetuzas.Voxels;

namespace Cubetuzas.WorldGen;

internal readonly record struct Chunk(int X,int Y);
internal record Parte(Secao Chave,Grade Grade,Malha Malha,Malha Agua,byte[]? Vento);

internal static class Copa
{
    // Cada face tem quatro vértices próprios. Usar a mesma vizinhança
    // para todas as cópias de um canto, inclusive entre seções.
    internal static bool Livre(Grade grade,Vector3 p)
    {
        for(int z=(int)p.Z-1;z<=p.Z;z++)
        for(int y=(int)p.Y-1;y<=p.Y;y++)
        for(int x=(int)p.X-1;x<=p.X;x++)
        {
            byte id=grade[x,y,z];
            if(id!=0 && !Arvore.EhFolha(id))return false;
        }
        return true;
    }

    internal static byte[]? Mascara(Grade grade,Malha malha)
    {
        byte[]? pesos=null;
        var vertices=malha.Vertices;
        for(int i=0;i<vertices.Count;i+=4)
        {
            var a=vertices[i];
            var centro=(a.Position+vertices[i+2].Position-a.Normal)*.5f;
            byte id=grade[(int)centro.X,(int)centro.Y,(int)centro.Z];
            if(id is <Arvore.Madeira or >=66)continue;
            // 0 terreno, 128 madeira ou apoio, 255 folha livre.
            pesos??=new byte[vertices.Count];
            for(int j=i;j<i+4;j++)
                pesos[j]=(byte)(Arvore.EhFolha(id) && Livre(grade,vertices[j].Position)?255:128);
        }
        return pesos;
    }
}
internal record Resultado(Chunk Chave,int Versao,List<Parte> Partes,double DadosMs,double MalhaMs,double VegetacaoMs=0)
{
    internal List<ObjetoVox> Modelos {get;init;}=new();
}

// Somente a thread principal altera a janela. Cada tarefa recebe um recorte independente.
internal sealed class Fluxo(int seed,Vector3[] cores,Floresta? floresta=null,params Arvore[] arvores)
{
    internal IFonteColunas? Fonte { get; init; }
    private const int N=Escalas.Secao, L=Escalas.Janela/N, M=Escalas.Mapa*Escalas.BlocosPorCelula;
    private readonly Queue<Chunk> fila=new();
    private readonly List<Task<Resultado>> ativos=new();
    private readonly HashSet<Chunk> prontos=new();
    private int versao;
    public Chunk Origem { get; private set; } = new(-1,-1);
    public int Pendentes => ativos.Count+fila.Count;
    public int Ativos => ativos.Count;
    public int Descartados { get; private set; }
    public int Residentes => prontos.Count;

    internal static Resultado Gerar(Chunk chave,int pedido,int s,Vector3[] paleta,params Arvore[] arvores)
        => GerarComCamada(chave,pedido,s,paleta,null,arvores);

    internal static Resultado GerarComCamada(Chunk chave,int pedido,int s,Vector3[] paleta,Floresta? floresta,params Arvore[] arvores)
        => GerarFonte(chave,pedido,s,paleta,null,floresta,arvores);

    internal static Resultado GerarFonte(Chunk chave,int pedido,int s,Vector3[] paleta,IFonteColunas? origem,Floresta? floresta=null,params Arvore[] arvores)
    {
        long inicio=Stopwatch.GetTimestamp();
        var fonte=origem ?? floresta?.Fonte ?? new Relevo(s);
        var colunas=new Coluna[N+2,N+2];
        int max=0;
        for (int y=-1;y<=N;y++)
        for (int x=-1;x<=N;x++)
        {
            int gx=chave.X*N+x, gy=chave.Y*N+y;
            var c=(uint)gx<M && (uint)gy<M ? fonte.Amostrar(gx,gy) : new Coluna(-1,0,0);
            colunas[x+1,y+1]=c;
            if ((uint)x<N && (uint)y<N) max=Math.Max(max,Math.Max(c.Topo,c.Agua));
        }
        long inicioVegetacao=Stopwatch.GetTimestamp();
        var recorte=new Dictionary<(int x,int y,int z),byte>();
        if(floresta!=null)
        {
            int a=chave.X*N,b=chave.Y*N;
            foreach(var ((gx,gy,z),id) in floresta.Recorte(a-1,b-1,a+N,b+N))
            {
                int x=gx-a,y=gy-b;
                if(fonte is Povoado vila && vila.Reservado(gx,gy)) continue;
                if(colunas[x+1,y+1].Material(z)!=0 || (uint)z>=Escalas.Altura) continue;
                recorte[(x,y,z)]=id;
                if((uint)x<N && (uint)y<N) max=Math.Max(max,z);
            }
        }
        foreach(var planta in arvores)
        {
            if(!planta.Alcanca(chave)) continue;
            foreach(var ((gx,gy,z),id) in planta.Blocos)
            {
                int x=gx-chave.X*N,y=gy-chave.Y*N;
                if(x< -1 || x>N || y< -1 || y>N || (uint)z>=Escalas.Altura || z<=colunas[x+1,y+1].Topo) continue;
                if(!recorte.TryGetValue((x,y,z),out var antigo) || (Arvore.EhFolha(antigo) && !Arvore.EhFolha(id)))
                    recorte[(x,y,z)]=id;
                if((uint)x<N && (uint)y<N) max=Math.Max(max,z);
            }
        }
        if(fonte is Povoado povoado)
        {
            for(int y=-1;y<=N;y++)
            for(int x=-1;x<=N;x++)
            {
                var blocos=povoado.Blocos(chave.X*N+x,chave.Y*N+y);
                if(blocos==null) continue;
                foreach(var (z,id) in blocos)
                {
                    recorte[(x,y,z)]=id;
                    if((uint)x<N && (uint)y<N) max=Math.Max(max,z);
                }
            }
        }
        var modelos=new List<ObjetoVox>();
        if(fonte is Povoado plantaVila)
        {
            modelos.AddRange(plantaVila.Modelos(chave));
            floresta?.Detalhar(chave,colunas,recorte,modelos);
            // Eliminar braços provisórios também no halo. Pedra ocupa só a base.
            // No .NET 8, Remove não invalida o enumerador do Dictionary.
            foreach(var ((x,y,z),id) in recorte)
            {
                if(id is 69 or 72 && recorte.GetValueOrDefault((x,y,z+1))!=(id==69?70:73))
                    recorte.Remove((x,y,z));
            }
            foreach(var (pos,id) in recorte)
                if(id==70)recorte.Remove(pos);
        }
        bool visual=fonte is Povoado;
        static bool Proxy(byte id)=>id is >=69 and <=73 or 112;
        double vegetacaoMs=Stopwatch.GetElapsedTime(inicioVegetacao).TotalMilliseconds;
        byte Margem(int x,int y,int z)
        {
            byte terreno=colunas[x+1,y+1].Material(z);
            if(terreno!=0)return terreno;
            byte id=recorte.GetValueOrDefault((x,y,z));
            return visual && Proxy(id)?(byte)0:id;
        }
        var grades=new List<Grade>();
        for (int k=0;k<=max/N;k++)
        {
            int baseZ=k*N;
            var g=new Grade(N,N,N,(x,y,z)=>Margem(x,y,baseZ+z));
            for (int y=0;y<N;y++)
            for (int x=0;x<N;x++)
            {
                var c=colunas[x+1,y+1];
                int fim=Math.Min(N-1,Math.Max(c.Topo,c.Agua)-baseZ);
                for (int z=0;z<=fim;z++) g[x,y,z]=c.Material(baseZ+z);
            }
            grades.Add(g);
        }
        foreach(var ((x,y,z),id) in recorte)
            if((uint)x<N && (uint)y<N && (!visual || !Proxy(id))) grades[z/N][x,y,z%N]=id;
        long t=Stopwatch.GetTimestamp();
        var partes=new List<Parte>();
        for (int k=0;k<grades.Count;k++)
        {
            var agua=new Malha();
            var solida=Mesher.Build(grades[k],paleta,agua);
            partes.Add(new(new(chave.X,chave.Y,k),grades[k],solida,agua,Copa.Mascara(grades[k],solida)));
        }
        // Só após a malha, instalar os blocos usados pela física e pela coleta.
        if(visual)
        {
            visual=false;
            foreach(var ((x,y,z),id) in recorte)
            {
                if((uint)x>=N || (uint)y>=N || !Proxy(id))continue;
                grades[z/N][x,y,z%N]=id;
            }
        }
        return new(chave,pedido,partes,Stopwatch.GetElapsedTime(inicio,t).TotalMilliseconds,Stopwatch.GetElapsedTime(t).TotalMilliseconds,vegetacaoMs){Modelos=modelos};
    }

    internal static int Base(float p)=>Math.Clamp((int)MathF.Round(p/N,MidpointRounding.AwayFromZero)-L/2,0,M/N-L);

    public void Planejar(Vector3 pos,Action<Chunk> remover)
    {
        var nova=new Chunk(Base(pos.X),Base(pos.Y));
        if (nova==Origem) return;
        Origem=nova;
        versao++;
        fila.Clear();
        prontos.RemoveWhere(c=>{
            if ((uint)(c.X-nova.X)<L && (uint)(c.Y-nova.Y)<L) return false;
            remover(c);
            return true;
        });
        for (int y=0;y<L;y++)
        for (int x=0;x<L;x++)
        {
            var c=new Chunk(nova.X+x,nova.Y+y);
            if (!prontos.Contains(c)) fila.Enqueue(c);
        }
    }

    public void Inicializar(Action<Resultado> instalar)
    {
        while (fila.TryDequeue(out var c))
        {
            instalar(GerarFonte(c,versao,seed,cores,Fonte,floresta,arvores));
            prontos.Add(c);
        }
    }

    public void Processar(Action<Resultado> instalar)
    {
        for (int i=ativos.Count-1;i>=0;i--)
        {
            if (!ativos[i].IsCompleted) continue;
            var r=ativos[i].GetAwaiter().GetResult();
            ativos.RemoveAt(i);
            if (r.Versao!=versao) { Descartados++; continue; }
            instalar(r);
            prontos.Add(r.Chave);
            break;
        }
        while (ativos.Count<2 && fila.TryDequeue(out var chave))
        {
            var c=chave;
            int pedido=versao;
            ativos.Add(Task.Run(()=>GerarFonte(c,pedido,seed,cores,Fonte,floresta,arvores)));
        }
    }
}
