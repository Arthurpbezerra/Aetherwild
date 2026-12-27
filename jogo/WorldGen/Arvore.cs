using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace Cubetuzas.WorldGen;

internal enum TipoArvore { Carvalho, Pinheiro, Morta }

internal sealed record ConfigArvore(TipoArvore Tipo,float Tronco,float Raio,
    float Reducao,float Folha,int Niveis,byte Casca,byte InicioFolhas,float Vertical=1)
{
    public static readonly ConfigArvore Carvalho=new(TipoArvore.Carvalho,Escalas.TroncoCarvalho,1.65f,.66f,2.24f,4,12,15);
    public static readonly ConfigArvore Pinheiro=new(TipoArvore.Pinheiro,31,1.24f,.28f,1.95f,1,39,42,.32f);
    public static readonly ConfigArvore Morta=new(TipoArvore.Morta,9,1.82f,.86f,0,3,66,0);
}

internal sealed class Arvore
{
    public const byte Madeira=12, Folha=15;
    public static readonly Vector3[] Cores = [
        new(.38f,.205f,.129f),new(.465f,.26f,.155f),new(.53f,.33f,.19f),
        ..Enumerable.Range(0,24).Select(i=>Vector3.Lerp(new(.09f,.40f,.29f),new(.74f,.84f,.20f),i/23f)),
        new(.29f,.135f,.09f),new(.38f,.19f,.12f),new(.46f,.245f,.15f),
        ..Enumerable.Range(0,24).Select(i=>Vector3.Lerp(new(.035f,.25f,.25f),new(.22f,.63f,.38f),i/23f)),
        new(.265f,.18f,.17f),new(.38f,.265f,.225f),new(.49f,.38f,.315f)];
    public static bool EhFolha(byte id)=>id is >=15 and <39 or >=42 and <66;
    private readonly Dictionary<(int x,int y,int z),byte> blocos=new();
    public IReadOnlyDictionary<(int x,int y,int z),byte> Blocos=>blocos;
    public int Segmentos { get; private set; }
    public int Visitados { get; private set; }
    public int Vazios { get; private set; }
    public int[] PorNivel { get; }
    public int Raizes { get; private set; }
    public float Escala { get; }
    public float Tom { get; }
    public int Altura { get; }
    public static Arvore Inicial(int seed)
    {
        return NoSolo(seed,64,32,ConfigArvore.Carvalho);
    }

    private static Arvore NoSolo(int seed,int x,int y,ConfigArvore tipo) =>
        new(seed,x,y,new Relevo(seed).Amostrar(x,y).Topo+1,tipo);

    // Três locais de demonstração, em ordem de coordenada global da raiz.
    public static Arvore[] Demonstracao(int seed) => [
        NoSolo(seed,36,41,ConfigArvore.Pinheiro),
        NoSolo(seed,55,56,ConfigArvore.Morta),
        Inicial(seed)];

    public bool Alcanca(Chunk c)
    {
        const int n=Escalas.Secao;
        return c.X*n-1<=limite.X && c.Y*n-1<=limite.Y &&
            (c.X+1)*n>=minimo.X && (c.Y+1)*n>=minimo.Y;
    }
    private readonly Vector2 minimo,limite;
    private readonly uint chave;
    private readonly ConfigArvore cfg;

    private static uint Misturar(uint v)
    {
        unchecked {
            v=(v^(v>>16))*0x7feb352du;
            v=(v^(v>>15))*0x846ca68bu;
            return v^(v>>16);
        }
    }

    private float Sorte(int ramo,int campo)=> (Misturar(chave^unchecked((uint)ramo*0x9e3779b9u+(uint)campo))>>8)/16777216f;
    private float Local(int x,int y,int z,uint sal)=>
        (Misturar(chave^sal^unchecked((uint)x*73856093u^(uint)y*19349663u^(uint)z*83492791u))>>8)/16777216f;

    private static uint Chave(int seed,int x,int y)=>
        Misturar((uint)seed^Misturar((uint)x)^Misturar((uint)y+1247u)^0x4F414B31u);

    internal static float EscalaEm(int seed,int x,int y)=>
        .90f+.22f*((Misturar(Chave(seed,x,y)^0x9e3779bau)>>8)/16777216f);

    public Arvore(int seed,int x,int y,int solo,ConfigArvore config)
    {
        cfg=config;
        chave=Chave(seed,x,y);
        PorNivel=new int[cfg.Niveis+1];
        Escala=EscalaEm(seed,x,y);
        Tom=.05f+.90f*Sorte(1,2);
        var origem=new Vector3(x+.5f,y+.5f,solo);
        float raio=cfg.Raio*Escala;
        var baseTronco=origem+Vector3.UnitZ*1.8f;
        var topo=origem+new Vector3(Sorte(1,3)*1.7f-.85f,Sorte(1,4)*1.7f-.85f,cfg.Tronco*Escala);
        Segmento(origem-Vector3.UnitZ,baseTronco,raio*1.24f,raio,0);
        for(int i=0;i<4;i++)
        {
            float a=(i+Sorte(1,5)+.24f*Sorte(1,6+i))*MathF.Tau/4;
            var dir=new Vector3(MathF.Cos(a),MathF.Sin(a),0);
            var fim=origem+dir*(3.8f+Sorte(1,11+i)*1.5f)-Vector3.UnitZ*.85f;
            Segmento(baseTronco,fim,raio*.81f,.59f,0);
            Raizes++;
        }
        switch(cfg.Tipo)
        {
            case TipoArvore.Pinheiro: Pinheiro(baseTronco,topo,raio); break;
            case TipoArvore.Morta: Seco(baseTronco,topo,raio,0,1); break;
            default: Ramo(baseTronco,topo,raio,0,1); break;
        }
        // O recorte da folhagem não pode deixar ilhas suspensas.
        var fila=new Queue<(int,int,int)>();
        var vistos=new HashSet<(int,int,int)>();
        fila.Enqueue((x,y,solo));
        while(fila.TryDequeue(out var p))
        {
            if(!blocos.ContainsKey(p) || !vistos.Add(p)) continue;
            var (i,j,k)=p;
            fila.Enqueue((i+1,j,k)); fila.Enqueue((i-1,j,k));
            fila.Enqueue((i,j+1,k)); fila.Enqueue((i,j-1,k));
            fila.Enqueue((i,j,k+1)); fila.Enqueue((i,j,k-1));
        }
        foreach(var p in blocos.Keys.Where(p=>!vistos.Contains(p)).ToArray()) blocos.Remove(p);
        Altura=blocos.Keys.Max(p=>p.z)-solo+1;
        minimo=new(blocos.Keys.Min(p=>p.x),blocos.Keys.Min(p=>p.y));
        limite=new(blocos.Keys.Max(p=>p.x),blocos.Keys.Max(p=>p.y));
    }

    private void Pinheiro(Vector3 baseTronco,Vector3 topo,float raio)
    {
        PorNivel[0]=1;
        Segmento(baseTronco,topo,raio,.62f,0);
        int total=(int)MathF.Round(34*Escala);
        float giro=Sorte(1,40);
        for(int i=0;i<total;i++)
        {
            float t=(i+.3f*Sorte(i,41))/total;
            float ang=MathF.Tau*(giro+.618034f*i);
            var origem=Vector3.Lerp(baseTronco,topo,.19f+.81f*t);
            float alcance=cfg.Tronco*cfg.Reducao*(1-.91f*t)*(.82f+.23f*Sorte(i,42));
            var dir=new Vector3(MathF.Cos(ang),MathF.Sin(ang),-.21f-.09f*Sorte(i,43));
            float folhas=cfg.Folha*(.78f+.84f*(1-t));
            Segmento(origem,origem+dir*alcance,.68f,.15f,folhas);
            PorNivel[1]++;
        }
    }

    private void Seco(Vector3 a,Vector3 b,float raio,int nivel,int id)
    {
        PorNivel[nivel]++;
        var eixo=Vector3.Normalize(b-a);
        var lateral=Vector3.Normalize(Vector3.Cross(eixo,Math.Abs(eixo.Z)>.9f?Vector3.UnitX:Vector3.UnitZ));
        var meio=Vector3.Lerp(a,b,.56f)+lateral*((Sorte(id,50)-.5f)*2.1f);
        float ponta=Math.Max(.79f,raio*.59f);
        Segmento(a,meio,raio,(raio+ponta)*.5f,0);
        Segmento(meio,b,(raio+ponta)*.5f,ponta,0);
        if(nivel==cfg.Niveis) return;
        int filhos=nivel==0 || Sorte(id,51)>.6f ? 3 : 2;
        for(int i=0;i<filhos;i++)
        {
            int filho=id*4+i;
            float ang=MathF.Tau*(Sorte(id,52)+i*.618034f);
            var inicio=Vector3.Lerp(meio,b,(i+.6f*Sorte(filho,53))/filhos);
            var radial=lateral*MathF.Cos(ang)+Vector3.Cross(eixo,lateral)*MathF.Sin(ang);
            var dir=Vector3.Normalize(radial*.83f+eixo*.49f+Vector3.UnitZ*(.13f+.44f*Sorte(filho,54)));
            float comprimento=(b-a).Length()*cfg.Reducao*(.73f+.33f*Sorte(filho,55));
            Seco(inicio,inicio+dir*comprimento,Math.Max(.84f,raio*.69f),nivel+1,filho);
        }
    }

    private void Ramo(Vector3 a,Vector3 b,float raio,int nivel,int id)
    {
        PorNivel[nivel]++;
        bool fim=nivel==cfg.Niveis;
        float ponta=Math.Max(.52f,raio*.63f);
        Segmento(a,b,raio,ponta,fim ? cfg.Folha*Escala*(.89f+.25f*Sorte(id,15)) : 0);
        if(fim) return;
        var eixo=Vector3.Normalize(b-a);
        var u=Vector3.Normalize(Vector3.Cross(eixo,Math.Abs(eixo.Z)>.9f?Vector3.UnitX:Vector3.UnitZ));
        var v=Vector3.Cross(eixo,u);
        int quant=nivel switch {0=>7,1=>4,2=>3,_=>2};
        for(int i=0;i<quant;i++)
        {
            int filho=id*8+i;
            float t=(i+.25f+.5f*Sorte(filho,20))/quant;
            float ang=MathF.Tau*(Sorte(id,16)+.618034f*i);
            var inicio=Vector3.Lerp(a,b,.42f+.57f*t);
            var lateral=u*MathF.Cos(ang)+v*MathF.Sin(ang);
            var dir=Vector3.Normalize(lateral*(nivel==0?1f:.67f)+eixo*(nivel==0 ? .31f+.55f*t:.74f)+Vector3.UnitZ*.17f);
            float comprimento=(b-a).Length()*cfg.Reducao*(1.08f-.28f*t)*(.9f+.18f*Sorte(filho,21));
            Ramo(inicio,inicio+dir*comprimento,Math.Max(.61f,raio*.72f),nivel+1,filho);
        }
    }

    private void Segmento(Vector3 a,Vector3 b,float r0,float r1,float folhas)
    {
        Segmentos++;
        var margem=new Vector3(Math.Max(folhas,Math.Max(r0,r1)));
        margem.Z=Math.Max(folhas*cfg.Vertical,Math.Max(r0,r1));
        var min=Vector3.Min(a,b)-margem;
        var max=Vector3.Max(a,b)+margem;
        var ab=b-a;
        float inv=1f/ab.LengthSquared();
        var eixoFolha=ab;
        eixoFolha.Z/=cfg.Vertical;
        float invFolha=1f/eixoFolha.LengthSquared();
        for(int z=(int)MathF.Ceiling(min.Z-.5f);z+.5f<=max.Z;z++)
        for(int y=(int)MathF.Ceiling(min.Y-.5f);y+.5f<=max.Y;y++)
        for(int x=(int)MathF.Ceiling(min.X-.5f);x+.5f<=max.X;x++)
        {
            Visitados++;
            var p=new Vector3(x+.5f,y+.5f,z+.5f);
            float t=Math.Clamp(Vector3.Dot(p-a,ab)*inv,0,1);
            float d=Vector3.DistanceSquared(p,a+ab*t);
            float r=r0+(r1-r0)*t;
            var key=(x,y,z);
            if(d<=r*r) blocos[key]=(byte)(cfg.Casca+(int)(Local(x,y,z,31)*3));
            else if(folhas>0 && !blocos.ContainsKey(key))
            {
                if(cfg.Vertical!=1)
                {
                    var delta=p-a;
                    delta.Z/=cfg.Vertical;
                    float f=Math.Clamp(Vector3.Dot(delta,eixoFolha)*invFolha,0,1);
                    d=Vector3.DistanceSquared(delta,eixoFolha*f);
                }
                if(d>folhas*folhas) continue;
                if(Local(x,y,z,32)<.135f) { Vazios++; continue; }
                blocos[key]=(byte)(cfg.InicioFolhas+(int)(24*(.8f*Tom+.2f*Local(x,y,z,33))));
            }
        }
    }
}
