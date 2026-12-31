using System;
using System.Collections.Generic;
using System.Numerics;

namespace Cubetuzas.WorldGen;

internal sealed record Entrada(int Id,int X,int Y,int Piso,byte Bioma)
{
    internal Vector3 Frente=>new(X+.5f,Y-2.5f,Piso+1);
    internal string Nome=>$"Ruínas da Floresta · {Id+1:00}";
}

internal sealed partial class Povoado
{
    internal readonly List<Entrada> Ruinas=new();

    // Um candidato aceito por quadrante de 256 blocos. O ID independe da ordem dos chunks.
    private void PlanejarRuinas()
    {
        const int lado=Escalas.Mapa*Escalas.BlocosPorCelula/4;
        for(int id=0;id<16;id++)
        for(int i=0;i<480;i++)
        {
            int x=id%4*lado+14+(int)(sorte.Value(id,i,811)*(lado-28));
            int y=id/4*lado+14+(int)(sorte.Value(id,i,812)*(lado-28));
            var c=baseMundo.Amostrar(x,y);
            if(c.Superficie is not (86 or 87 or 92 or 93 or 94 or 95) || c.Topo+10>=Escalas.Altura ||
                Vector2.DistanceSquared(new(x,y),new(baseMundo.Inicio.X,baseMundo.Inicio.Y))<32*32 ||
                Vector2.DistanceSquared(new(x,y),new(Ponto(0,0).X,Ponto(0,0).Y))<48*48 ||
                Ruinas.Exists(r=>(r.X-x)*(r.X-x)+(r.Y-y)*(r.Y-y)<128*128))continue;
            if(!Acesso(x,y,c.Topo))continue;
            var entrada=new Entrada(id,x,y,c.Topo,c.Superficie);
            Ruinas.Add(entrada);
            ConstruirRuina(entrada);
            break;
        }
    }

    private bool Acesso(int x,int y,int altura)
    {
        for(int u=-6;u<=6;u++)
        for(int v=-10;v<=4;v++)
        {
            var c=baseMundo.Amostrar(x+u,y+v);
            if(Reservado(x+u,y+v) || c.Agua>=0 || c.Topo<0 ||
                Math.Abs(c.Topo-altura)>(v>=-4?2:4))return false;
            if(Math.Abs(u)<=2 && v< -4)
            {
                int proximo=v==-5?altura:baseMundo.Amostrar(x+u,y+v+1).Topo;
                if(Math.Abs(c.Topo-proximo)>1)return false;
            }
        }
        return true;
    }

    private void ConstruirRuina(Entrada r)
    {
        for(int u=-6;u<=6;u++)
        for(int v=-9;v<=4;v++)
        {
            var p=(r.X+u,r.Y+v);
            var c=baseMundo.Amostrar(p.Item1,p.Item2);
            int z=v>=-4 && Math.Abs(u)<=5?r.Piso:c.Topo;
            byte cor=Math.Abs(u)<=2 && v<=1?(byte)98:c.Superficie;
            pisos[p]=new(z,cor,c.Rocha);
        }
        void Pedra(int u,int v,int h,int material)
        {
            var p=(r.X+u,r.Y+v);
            if(!estruturas.TryGetValue(p,out var coluna))estruturas[p]=coluna=new();
            coluna[r.Piso+h]=(byte)material;
        }
        // A grade dá sustentação ao portal. As aduelas e pilares finos vêm do modelo VOX.
        for(int u=-3;u<=3;u++)
        for(int h=1;h<=(Math.Abs(u)<=1?6:5);h++)
            Pedra(u,1,h,78);
        foreach(int lado in new[]{-1,1})
        for(int v=-1;v<=0;v++)
        for(int h=1;h<=3;h++)Pedra(lado*3,v,h,78);
    }
}
