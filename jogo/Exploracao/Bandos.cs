using System;
using System.Collections.Generic;
using System.Numerics;
using Cubetuzas.WorldGen;
using Cubetuzas.Voxels;

namespace Cubetuzas.Exploracao;

internal readonly record struct EstadoBando(int Id,float Vida,double? Restante=null);

internal static class Bandos
{
    internal const int Lado=Escalas.Mapa*Escalas.BlocosPorCelula;
    internal const int Setores=Lado/Escalas.Secao;
    internal static int Dificuldade(int superficie)=>superficie switch {
        86 or 87 or 94 or 95=>3, 88 or 89 or 90 or 91 or 92 or 93=>2,
        82 or 83 or 84 or 85=>1,_=>0};

    // Cada setor tem até três postos permanentes, independentes da ordem de carregamento.
    internal static IEnumerable<(int Id,Vector3 Ponto)> Planejar(int semente,int sx,int sy,
        IFonteColunas terreno,Secoes mundo,Vector2 inicio,Vector2 vila)
    {
        if((uint)sx>=Setores || (uint)sy>=Setores)yield break;
        int setor=sy*Setores+sx;
        uint estado=unchecked((uint)(semente*73856093+setor*19349663));
        int Sortear(int limite)
        {
            estado=unchecked(estado*1664525+1013904223);
            return (int)((estado>>8)%(uint)limite);
        }
        int x=sx*Escalas.Secao+9+Sortear(14),y=sy*Escalas.Secao+9+Sortear(14);
        int qtd=Dificuldade(terreno.Amostrar(x,y).Superficie);
        if(qtd==0 || Sortear(100)>=75)yield break;
        var pontos=new List<Vector3>(3);
        for(int i=0;i<qtd;i++)
        for(int tentativa=0;tentativa<24;tentativa++)
        {
            int a=x+Sortear(9)-4,b=y+Sortear(9)-4;
            var p=new Vector2(a+.5f,b+.5f);
            if(Vector2.DistanceSquared(p,inicio)<26*26 || Vector2.DistanceSquared(p,vila)<38*38)continue;
            var c=terreno.Amostrar(a,b);
            if(c.Topo<0 || c.Agua>c.Topo || c.Superficie<82 || c.Superficie>95)continue;
            var pos=new Vector3(p,c.Topo+1);
            if(!Brumelo.Livre(mundo,pos) || pontos.Exists(outro=>Vector3.DistanceSquared(pos,outro)<6.25f))continue;
            pontos.Add(pos);
            yield return (setor*3+i,pos);
            break;
        }
    }
}
