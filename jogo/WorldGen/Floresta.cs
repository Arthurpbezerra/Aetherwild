using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Linq;
using System.Numerics;

namespace Cubetuzas.WorldGen;

internal readonly record struct Raiz(int X,int Y,int Z,ConfigArvore Tipo);

// Apenas o ensaio histórico usa faixas livres. No continente vale o ambiente do mapa.
internal sealed class Floresta(int seed,bool lago=false,TerrenoContinental? continente=null)
{
    internal Povoado? Vila {get;init;}
    const int M=Escalas.Mapa*Escalas.BlocosPorCelula, Alcance=24;
    internal static readonly Vector3[] Cores=[
        new(.46f,.47f,.54f),new(.62f,.61f,.64f),new(.70f,.80f,.31f),
        new(.33f,.55f,.14f),new(.52f,.68f,.18f)];
    internal IFonteColunas Fonte { get; } = continente!=null ? continente : lago ? new Lago(new Relevo(seed)) : new Relevo(seed);
    private readonly (int X,int Y,float Angulo)? rio=continente?.MargemRio();

    private bool Clareira(int x,int y,int raio)
    {
        if(continente==null) return false;
        bool Perto(int a,int b)=>(x-a)*(x-a)+(y-b)*(y-b)<=raio*raio;
        return Perto(continente.Inicio.X,continente.Inicio.Y) || Perto(continente.Costa.X,continente.Costa.Y)
            || (rio is {} r && Perto(r.X,r.Y));
    }

    private Ambiente AmbienteEm(int x,int y)=>continente!.Biomas.Dados[
        y/Escalas.BlocosPorCelula*Escalas.Mapa+x/Escalas.BlocosPorCelula];

    private ConfigArvore? Especie(int x,int y,Coluna solo,int delta)
    {
        if(solo.Agua>=0 || solo.Superficie<86 || delta>2 || Clareira(x,y,8)) return null;
        var a=AmbienteEm(x,y);
        if(a.Tipo is Bioma.Deserto or Bioma.Neve or Bioma.Montanha ||
            campo.Value(x,y,323)>=a.Densidade*1.45) return null;
        foreach(var (dx,dy) in Direcoes)
            if(Fonte.Amostrar(x+dx*3,y+dy*3).Agua>=0) return null;
        float carvalho=a.Tipo==Bioma.Taiga ? 0 : a.Carvalho;
        float pinheiro=a.Tipo==Bioma.Selva ? 0 : a.Pinheiro;
        float soma=carvalho+pinheiro+a.Morta;
        if(soma<=0) return null;
        double sorte=campo.Value(x,y,324)*soma;
        return sorte<carvalho ? ConfigArvore.Carvalho :
            sorte<carvalho+pinheiro ? ConfigArvore.Pinheiro : ConfigArvore.Morta;
    }
    readonly Relevo campo=new(seed);
    readonly ConcurrentDictionary<Raiz,Lazy<Arvore>> cache=new();

    static double Caminho(int x,int y)
    {
        static double Dist(int x,int y,int a,int b,int linha) =>
            Math.Sqrt(Math.Pow(x-Math.Clamp(x,a,b),2)+(y-linha)*(y-linha));
        return Math.Min(Dist(x,y,52,245,40),Dist(x,y,22,42,11));
    }

    internal static bool Valido(double agua,double caminho,bool tunel,int desnivel) =>
        agua>=8 && caminho>=12 && !tunel && desnivel<=3;

    internal IEnumerable<Raiz> Raizes(int x0,int y0,int x1,int y1)
    {
        int passo=continente==null?14:12;
        for(int i=Math.Max(0,x0)/passo;i<=Math.Min(M-1,x1)/passo;i++)
        for(int j=Math.Max(0,y0)/passo;j<=Math.Min(M-1,y1)/passo;j++)
        {
            int x=i*passo+2+(int)(campo.Value(i,j,201)*(passo-4))%(passo-4);
            int y=j*passo+2+(int)(campo.Value(i,j,202)*(passo-4))%(passo-4);
            if(x<x0 || y<y0 || x>x1 || y>y1 || x<14 || y<14 || x>=M-14 || y>=M-14) continue;
            var solo=Fonte.Amostrar(x,y);
            int z=solo.Topo;
            int delta=0;
            foreach(var (dx,dy) in Direcoes)
                delta=Math.Max(delta,Math.Abs(Fonte.Amostrar(x+2*dx,y+2*dy).Topo-z));
            if(continente!=null)
            {
                var tipo=Especie(x,y,solo,delta);
                if(tipo!=null) yield return new(x,y,z+1,tipo);
                continue;
            }
            // Lago e túnel virtuais, sem geometria.
            double agua=Math.Sqrt((x-100)*(x-100)+(y-92)*(y-92))-9;
            if(!Valido(agua,Caminho(x,y),x is >=12 and <=16 && y>65,delta)) continue;
            double umidade=campo.Noise(x,y,48,203);
            double frio=campo.Noise(x,y,64,204);
            if(campo.Value(x,y,205)>=.32+.67*umidade) continue;
            double carvalho=(.15+umidade)*(1.2-frio)*(.3+campo.Noise(x,y,52,206));
            double pinheiro=(.25+frio)*(.3+campo.Noise(x,y,47,207));
            double morta=(1.1-umidade)*(.08+.35*campo.Noise(x,y,55,208));
            double sorte=campo.Value(x,y,209)*(carvalho+pinheiro+morta);
            yield return new(x,y,z+1,sorte<carvalho ? ConfigArvore.Carvalho :
                sorte<carvalho+pinheiro ? ConfigArvore.Pinheiro : ConfigArvore.Morta);
        }
    }
    static readonly (int,int)[] Direcoes=[(1,0),(-1,0),(0,1),(0,-1)];

    // A mesma âncora global identifica a fonte interativa e sua variante visual.
    internal void Detalhar(Chunk chave,Coluna[,] solo,Dictionary<(int,int,int),byte> mapa,List<ObjetoVox> itens)
    {
        const int n=Escalas.Secao;
        for(int x=0;x<n;x++)
        for(int y=0;y<n;y++)
        {
            int gx=chave.X*n+x,gy=chave.Y*n+y;
            var c=solo[x+1,y+1];
            if(c.Topo<0 || c.Agua>=0 || Vila!.Reservado(gx,gy))continue;
            int z=c.Topo+1;
            byte id=mapa.GetValueOrDefault((x,y,z));
            byte cima=mapa.GetValueOrDefault((x,y,z+1));
            var ambiente=AmbienteEm(gx,gy);
            bool mata=ambiente.Tipo is Bioma.Floresta or Bioma.Selva or Bioma.Taiga;
            string tipo;
            if(cima==73)tipo="Bush_Berry";
            else if(cima==70)tipo="Rock_Field";
            else if(id==71)tipo="Herb_Sprig";
            else
            {
                if(id!=0 || cima!=0 || c.Superficie<86 || Clareira(gx,gy,2) ||
                   campo.Value(gx,gy,507)>.006+.018*ambiente.Densidade)continue;
                tipo=mata && campo.Value(gx,gy,508)<.65?"Mushroom_Grove":"Flower_Meadow";
            }
            bool plano=true;
            foreach(var (dx,dy) in Direcoes)
            {
                var vizinho=solo[x+1+dx,y+1+dy];
                if(vizinho.Topo!=c.Topo || vizinho.Agua>=0 || Vila.Reservado(gx+dx,gy+dy) ||
                    mapa.GetValueOrDefault((x+dx,y+dy,z)) is >0 and <69)plano=false;
            }
            if(!plano && tipo is "Flower_Meadow" or "Mushroom_Grove")continue;
            int variante=tipo=="Rock_Field" && !mata?2:campo.Value(gx,gy,509)<(mata?.35:.65)?1:2;
            float angulo=Math.Min(3,(int)(campo.Value(gx,gy,510)*4))*MathF.PI/2;
            itens.Add(new(tipo,variante,new(gx+.5f,gy+.5f,z),angulo,plano?1:.8f));
        }
    }

    internal Arvore Criar(Raiz r)=>new(seed,r.X,r.Y,r.Z,r.Tipo);

    internal bool Detalhe(int x,int y,out int z,out bool pedra,out bool tufo)
    {
        z=0;
        pedra=tufo=false;
        if(lago && Lago.Distancia(x,y)<11) return false;
        double chance=campo.Value(x,y,210);
        if(continente==null ? chance>.024 || Caminho(x,y)<4 : chance>.065 || Clareira(x,y,2)) return false;
        var solo=Fonte.Amostrar(x,y);
        z=solo.Topo+1;
        double t=campo.Value(x,y,211);
        pedra=t<.21; tufo=t>=.21 && t<.84;
        if(continente!=null)
        {
            if(solo.Agua>=0 || z>=Escalas.Altura-1) return false;
            var a=AmbienteEm(x,y);
            bool seco=solo.Superficie<86 || a.Tipo is Bioma.Neve or Bioma.Deserto or Bioma.Montanha;
            if(chance>(seco ? .008 : .022+.043*a.Densidade)) return false;
            pedra=seco || t<.11;
            tufo=!pedra && (t<.86 || a.Densidade<.2);
        }
        return true;
    }

    // Retângulo inclusivo, com a margem de oclusão já incluída pelo chamador.
    internal Dictionary<(int x,int y,int z),byte> Recorte(int x0,int y0,int x1,int y1)
    {
        var dados=new Dictionary<(int,int,int),byte>();
        bool Dentro(int x,int y)=>x>=x0 && x<=x1 && y>=y0 && y<=y1 && (uint)x<M && (uint)y<M;
        if(cache.Count>192) cache.Clear();
        foreach(var r in Raizes(x0-Alcance,y0-Alcance,x1+Alcance,y1+Alcance).OrderBy(r=>r.X).ThenBy(r=>r.Y))
        {
            if(Vila?.Reservado(r.X,r.Y)==true) continue;
            var arvore=cache.GetOrAdd(r,k=>new Lazy<Arvore>(()=>Criar(k))).Value;
            foreach(var (p,id) in arvore.Blocos)
            {
                if(!Dentro(p.x,p.y)) continue;
                if(!dados.TryGetValue(p,out byte anterior) || Arvore.EhFolha(anterior) && !Arvore.EhFolha(id))
                    dados[p]=id;
            }
        }
        for(int x=Math.Max(0,x0-1);x<=Math.Min(M-1,x1+1);x++)
        for(int y=Math.Max(0,y0-1);y<=Math.Min(M-1,y1+1);y++)
        {
            if(!Detalhe(x,y,out int z,out bool pedra,out bool tufo))continue;
            void Por(int i,int j,int k,byte id)
            {
                if(!Dentro(i,j)) return;
                if(continente!=null && (i!=x || j!=y))
                {
                    var lado=Fonte.Amostrar(i,j);
                    if(lado.Agua>=0 || lado.Topo!=z-1 || (!pedra && lado.Superficie<86)) return;
                }
                dados.TryAdd((i,j,k),id);
            }
            Por(x,y,z,(byte)(pedra?69:tufo?71:72));
            if(tufo) continue;
            Por(x,y,z+1,(byte)(pedra?70:73));
            foreach(var (dx,dy) in Direcoes)
                if(campo.Value(x+dx,y+dy,212)<(pedra?.5:.83))
                    Por(x+dx,y+dy,z,(byte)(pedra?69:72));
        }
        return dados;
    }
}
