using System;
using Cubetuzas.Figuras;

namespace Cubetuzas.Exploracao;

internal enum Atributo { Vitalidade, Forca, Destreza, Inteligencia, Resistencia }

// Apenas estes cinco investimentos são persistidos. A distribuição inicial é zero.
internal readonly record struct Pontos(int Vitalidade,int Forca,int Destreza,int Inteligencia,int Resistencia)
{
    internal const int PorNivel=2;
    internal int Livres(int nivel)=>(nivel-1)*PorNivel-Vitalidade-Forca-Destreza-Inteligencia-Resistencia;
    internal bool Validos(int nivel)=>Vitalidade>=0 && Forca>=0 && Destreza>=0 && Inteligencia>=0 &&
        Resistencia>=0 && (long)Vitalidade+Forca+Destreza+Inteligencia+Resistencia<=(nivel-1)*PorNivel;

    internal Pontos Retirar(Atributo atributo,Pontos baseConfirmada)=>atributo switch
    {
        Atributo.Vitalidade when Vitalidade>baseConfirmada.Vitalidade=>this with {Vitalidade=Vitalidade-1},
        Atributo.Forca when Forca>baseConfirmada.Forca=>this with {Forca=Forca-1},
        Atributo.Destreza when Destreza>baseConfirmada.Destreza=>this with {Destreza=Destreza-1},
        Atributo.Inteligencia when Inteligencia>baseConfirmada.Inteligencia=>this with {Inteligencia=Inteligencia-1},
        Atributo.Resistencia when Resistencia>baseConfirmada.Resistencia=>this with {Resistencia=Resistencia-1},
        _=>this
    };

    internal Pontos Investir(Atributo atributo,int nivel)
    {
        if(!Validos(nivel) || Livres(nivel)==0)return this;
        return atributo switch {
            Atributo.Vitalidade=>this with {Vitalidade=Vitalidade+1},
            Atributo.Forca=>this with {Forca=Forca+1},
            Atributo.Destreza=>this with {Destreza=Destreza+1},
            Atributo.Inteligencia=>this with {Inteligencia=Inteligencia+1},
            Atributo.Resistencia=>this with {Resistencia=Resistencia+1},
            _=>throw new ArgumentOutOfRangeException(nameof(atributo))
        };
    }
}

internal readonly record struct Atributos(Pontos Valores,int Defesa=0)
{
    internal static Atributos Calcular(Classe? classe,int nivel,Pontos gastos)
    {
        if(nivel<1 || nivel>Progressao.Limite || !gastos.Validos(nivel))
            throw new ArgumentOutOfRangeException(nameof(gastos));
        // 12 pontos de base. Os dois atributos preferenciais crescem a cada nível.
        int principal=5+nivel-1, secundario=4+nivel-1;
        Pontos baseClasse=classe switch {
            Classe.Aventureiro=>new(principal,secundario,1,1,1),
            Classe.Guerreiro=>new(secundario,principal,1,1,1),
            Classe.Patrulheiro=>new(1,secundario,principal,1,1),
            Classe.Ladino=>new(1,1,principal,1,secundario),
            Classe.Mago=>new(1,1,secundario,principal,1),
            Classe.Paladino=>new(secundario,1,1,1,principal),
            null=>new(nivel-1,nivel-1,0,0,0),
            _=>throw new ArgumentOutOfRangeException(nameof(classe))
        };
        return new(new(baseClasse.Vitalidade+gastos.Vitalidade,baseClasse.Forca+gastos.Forca,
            baseClasse.Destreza+gastos.Destreza,baseClasse.Inteligencia+gastos.Inteligencia,
            baseClasse.Resistencia+gastos.Resistencia));
    }
    internal float VidaMaxima=>Vida.MaximaJogador+4*Valores.Vitalidade;
    internal float Fisico=>1+.02f*Valores.Forca+.005f*System.Math.Max(0,Valores.Forca-10);
    internal float Magico=>1+.02f*Valores.Inteligencia+.005f*System.Math.Max(0,Valores.Inteligencia-10);
    internal float Agilidade=>1+.003f*Valores.Destreza;
    internal float Ritmo=>1+.01f*Valores.Destreza;
    internal float DanoRecebido=>100f/(100+Valores.Resistencia+Defesa);
    internal int ManaMaxima=>100+5*Valores.Inteligencia;
    internal int StaminaMaxima=>100+3*Valores.Resistencia;
}
