using System;

namespace Cubetuzas.Exploracao;

internal sealed class Vida
{
    internal const float MaximaJogador=100f;
    private float maxima;
    internal float Maxima=>maxima;
    internal void AjustarMaxima(float limite,bool manterSaldo=false)
    {
        if(!float.IsFinite(limite) || Quantizar(limite)<=0)throw new ArgumentOutOfRangeException(nameof(limite));
        float anterior=maxima;
        maxima=Quantizar(limite);
        if(Vivo)Restaurar(manterSaldo?Atual:Atual+maxima-anterior);
    }
    internal float Atual {get;private set;}
    internal float Fracao=>Atual/maxima;
    internal bool Vivo=>Atual>0;
    internal int Exibida=>Vivo?Math.Max(1,(int)MathF.Round(Atual,MidpointRounding.AwayFromZero)):0;

    // Uma única resolução para dano, cura e restauração. Evita resíduos após golpes repetidos.
    private static float Quantizar(float valor)=>MathF.Round(valor,3,MidpointRounding.AwayFromZero);

    internal Vida(float limite)
    {
        if(!float.IsFinite(limite) || Quantizar(limite)<=0)
            throw new ArgumentOutOfRangeException(nameof(limite));
        maxima=Atual=Quantizar(limite);
    }

    internal static bool Valida(float valor,float limite,bool aceitaZero)=>
        float.IsFinite(valor) && valor>=0 && valor<=limite &&
        (aceitaZero || Quantizar(valor)>0);

    internal void Restaurar(float valor)
    {
        if(!float.IsFinite(valor))throw new ArgumentOutOfRangeException(nameof(valor));
        Atual=Quantizar(Math.Clamp(valor,0,maxima));
    }

    internal void Curar(float valor)
    {
        if(Vivo && float.IsFinite(valor) && valor>0)
            Restaurar(Atual+Math.Min(maxima-Atual,Quantizar(valor)));
    }

    // Só o golpe que cruza o zero sinaliza a derrota.
    internal bool Ferir(float dano)
    {
        if(!Vivo || !float.IsFinite(dano) || dano<=0)return false;
        Restaurar(Atual-Quantizar(dano));
        return !Vivo;
    }
}
