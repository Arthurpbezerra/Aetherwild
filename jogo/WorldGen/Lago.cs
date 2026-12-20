using System;

namespace Cubetuzas.WorldGen;

// Bacia sintética v1. Coordenadas globais, inclusive na margem de oclusão.
internal sealed class Lago(Relevo baseTerreno) : IFonteColunas
{
    public const int X=100,Y=92,Nivel=32;
    public static double Distancia(int x,int y)=>Math.Sqrt((x-X)*(x-X)+(y-Y)*(y-Y));

    public Coluna Amostrar(int x,int y)
    {
        var c=baseTerreno.Amostrar(x,y);
        double d=Distancia(x,y);
        if(d>=17) return c;
        if(d<9)
        {
            int fundo=Nivel-1-(int)((9-d)*.35);
            byte areia=(byte)(74+(int)(baseTerreno.Noise(x,y,3,301)*3)%3);
            return new(fundo,areia,c.Rocha,Nivel);
        }
        double t=Math.Clamp((d-11)/6,0,1);
        int topo=Nivel+(int)Math.Round((c.Topo-Nivel)*t*t*(3-2*t));
        return new(topo,d<10.5 ? (byte)76 : c.Superficie,c.Rocha);
    }
}
