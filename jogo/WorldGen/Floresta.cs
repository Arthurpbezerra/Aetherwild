using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Linq;
using System.Numerics;

namespace Cubetuzas.WorldGen;

internal readonly record struct Raiz(int X,int Y,int Z,ConfigArvore Tipo);

// Ambiente de ensaio v1. As faixas livres preservam os percursos de colisão e streaming.
internal sealed class Floresta(int seed,bool lago=false)
{
    const int M=Escalas.Mapa*Escalas.BlocosPorCelula, Alcance=24;
    internal static readonly Vector3[] Cores=[
        new(.46f,.47f,.54f),new(.62f,.61f,.64f),new(.70f,.80f,.31f),
        new(.33f,.55f,.14f),new(.52f,.68f,.18f)];
    internal IFonteColunas Fonte { get; } = lago ? new Lago(new Relevo(seed)) : new Relevo(seed);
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
        const int passo=14;
        for(int i=Math.Max(0,x0)/passo;i<=Math.Min(M-1,x1)/passo;i++)
        for(int j=Math.Max(0,y0)/passo;j<=Math.Min(M-1,y1)/passo;j++)
        {
            int x=i*passo+2+(int)(campo.Value(i,j,201)*10)%10;
            int y=j*passo+2+(int)(campo.Value(i,j,202)*10)%10;
            if(x<x0 || y<y0 || x>x1 || y>y1 || x<14 || y<14 || x>=M-14 || y>=M-14) continue;
            int z=Fonte.Amostrar(x,y).Topo;
            int delta=0;
            foreach(var (dx,dy) in Direcoes)
                delta=Math.Max(delta,Math.Abs(Fonte.Amostrar(x+2*dx,y+2*dy).Topo-z));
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

    internal Arvore Criar(Raiz r)=>new(seed,r.X,r.Y,r.Z,r.Tipo);

    // Retângulo inclusivo, com a margem de oclusão já incluída pelo chamador.
    internal Dictionary<(int x,int y,int z),byte> Recorte(int x0,int y0,int x1,int y1)
    {
        var dados=new Dictionary<(int,int,int),byte>();
        bool Dentro(int x,int y)=>x>=x0 && x<=x1 && y>=y0 && y<=y1 && (uint)x<M && (uint)y<M;
        if(cache.Count>192) cache.Clear();
        foreach(var r in Raizes(x0-Alcance,y0-Alcance,x1+Alcance,y1+Alcance).OrderBy(r=>r.X).ThenBy(r=>r.Y))
        {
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
            if(lago && Lago.Distancia(x,y)<11) continue;
            if(campo.Value(x,y,210)>.024 || Caminho(x,y)<4) continue;
            int z=Fonte.Amostrar(x,y).Topo+1;
            double t=campo.Value(x,y,211);
            bool pedra=t<.21, tufo=t>=.21 && t<.84;
            void Por(int i,int j,int k,byte id)
            {
                if(Dentro(i,j)) dados.TryAdd((i,j,k),id);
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
