using System;

namespace Cubetuzas.WorldGen;

// Campos contínuos, em ordem y * lado + x. A altitude é dada em blocos.
public readonly record struct CelulaContinental(float Base, float Caos, float Morros, float Altitude);

public sealed class Continentes
{
    public const int Versao=1, Lado=Escalas.Mapa;
    public int Semente { get; }
    private readonly CelulaContinental[] celulas=new CelulaContinental[Lado*Lado];
    public ReadOnlySpan<CelulaContinental> Dados=>celulas;

    public CelulaContinental this[int x,int y]
    {
        get
        {
            if((uint)x>=Lado || (uint)y>=Lado) throw new ArgumentOutOfRangeException();
            return celulas[y*Lado+x];
        }
    }

    public Continentes(int semente)
    {
        Semente=semente;
        var ruido=new Relevo(semente);
        for(int y=0;y<Lado;y++)
        for(int x=0;x<Lado;x++)
            celulas[y*Lado+x]=Gerar(ruido,x,y);
    }

    internal static CelulaContinental Gerar(Relevo ruido,int x,int y)
    {
        // Pares de amostras em eixos oblíquos para evitar alinhar serras com a grade.
        int u=4*x+3*y, v=4*y-3*x;
        double N(int escala,uint dominio)=>2*ruido.Noise(u,v,5*escala,dominio)-1;
        double massa=.52*N(83,301)+.26*N(42,302)+.13*N(21,303)
                    +.06*N(10,304)+.03*N(5,305);
        double caos=Math.Clamp(.5+.39*N(54,306)+.19*N(22,307),0,1);
        double morros=.63*N(17,308)+.25*N(8,309)+.12*N(4,310);
        double dx=(2.0*x+1)/Lado-1, dy=(2.0*y+1)/Lado-1;
        double distancia=dx*dx+dy*dy;
        double baseZ=Escalas.Mar+24+65*massa-37*distancia;
        double detalhe=caos*(32*morros+4*N(2,311));
        double z=Math.Clamp(baseZ+detalhe,0,Escalas.Altura-1);
        return new((float)baseZ,(float)caos,(float)morros,(float)z);
    }
}
