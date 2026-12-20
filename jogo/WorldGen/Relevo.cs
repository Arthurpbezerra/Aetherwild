using System;
using Cubetuzas.Voxels;

namespace Cubetuzas.WorldGen;

public readonly record struct Coluna(int Topo, byte Superficie, byte Rocha,int Agua=-1)
{
    public byte Material(int z) => z < 0 ? (byte)0 : z > Topo ? (z<=Agua ? Liquido.Id : (byte)0) :
        z == Topo ? Superficie : z >= Topo-3 ? (byte)2 : Rocha;
}

public interface IFonteColunas
{
    Coluna Amostrar(int x,int y);
}

// v1: ruído de valor em coordenadas globais. Cada escala tem domínio próprio.
public sealed class Relevo(int seed) : IFonteColunas
{
    internal double Value(int x,int y,uint domain)
    {
        unchecked
        {
            uint h = (uint)seed ^ domain ^ ((uint)x*0x9e3779b1u) ^ ((uint)y*0x85ebca77u);
            h = (h ^ (h >> 16))*0x7feb352du;
            h = (h ^ (h >> 15))*0x846ca68bu;
            return (h ^ (h >> 16))/(double)uint.MaxValue;
        }
    }

    internal double Noise(int x,int y,int scale,uint domain)
    {
        double u=x/(double)scale, v=y/(double)scale;
        int i=(int)Math.Floor(u), j=(int)Math.Floor(v);
        static double Smooth(double t) => t*t*(3-2*t);
        static double Mix(double a,double b,double t) => a+(b-a)*t;
        double a=Smooth(u-i), b=Smooth(v-j);
        return Mix(Mix(Value(i,j,domain),Value(i+1,j,domain),a),
                   Mix(Value(i,j+1,domain),Value(i+1,j+1,domain),a),b);
    }

    public Coluna Amostrar(int x,int y)
    {
        double h = 6 + 36*Noise(x,y,42,101) + 12*Noise(x,y,19,102) + 4*Noise(x,y,8,103);
        int z=(int)Math.Floor(h);
        int tone = Math.Clamp((int)((h-13)/5+Noise(x,y,6,104)*1.6),0,8);
        return new(z,(byte)(3+tone),1);
    }
}

public static class Janela
{
    public static Secoes Gerar(IFonteColunas fonte,bool inverter=false)
    {
        const int n=Escalas.Secao, lado=Escalas.Janela/n;
        var mundo=new Secoes();
        var colunas=new Coluna[n*n];
        for (int k=0;k<lado*lado;k++)
        {
            int i=inverter ? lado*lado-1-k : k;
            int cx=i%lado, cy=i/lado, max=0;
            for (int y=0;y<n;y++)
            for (int x=0;x<n;x++)
            {
                var c=fonte.Amostrar(cx*n+x,cy*n+y);
                if ((uint)c.Topo>=Escalas.Altura) throw new ArgumentOutOfRangeException(nameof(c.Topo));
                colunas[y*n+x]=c;
                max=Math.Max(max,Math.Max(c.Topo,c.Agua));
            }
            for (int sz=0;sz<=max/n;sz++)
            {
                int baseZ=sz*n;
                mundo.Adicionar(new Secao(cx,cy,sz),g=>{
                    for (int y=0;y<n;y++)
                    for (int x=0;x<n;x++)
                    {
                        var c=colunas[y*n+x];
                        int fim=Math.Min(n-1,Math.Max(c.Topo,c.Agua)-baseZ);
                        for (int z=0;z<=fim;z++) g[x,y,z]=c.Material(baseZ+z);
                    }
                });
            }
        }
        return mundo;
    }
}
