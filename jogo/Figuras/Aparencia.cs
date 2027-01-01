using Godot;
using System;
using System.Collections.Generic;

namespace Cubetuzas.Figuras;

internal enum Especie { Vareli, Silvane, Brumor }
internal enum EstiloVisual { Masculino, Feminino }
internal enum CorpoVisual { Regular, Robusto, Esbelto }
internal enum Corte { Raspado, Franja, Longo, Coque, CoqueAlto, RaboAlto, TrancaLateral, TrancasCurtas, Medio }
internal enum BarbaVisual { Nenhuma, Curta, Cheia }
internal enum RoupaVisual { Tunica, Faixa, Couro, Manto, Placas, Gala }
internal enum Olhar { Aberto, Estreito }

internal record PaletaEspecie(string[] Peles,string[] Cabelos,string[] Olhos);

// Fichas antigas e NPCs conservam a paleta da espécie.
internal sealed record Aparencia(Especie Especie,CorpoVisual Corpo,Corte Corte,BarbaVisual Barba,
    int Pele,int Cabelo,int Olhos,RoupaVisual Roupa,Olhar Olhar=Olhar.Aberto,EstiloVisual Estilo=EstiloVisual.Masculino)
{
    internal static readonly IReadOnlyDictionary<Especie,PaletaEspecie> Paletas=
        new Dictionary<Especie,PaletaEspecie>
        {
            [Especie.Vareli]=new(["FFD1A6","DB976B","AE6948","744337"],
                ["80428F","F2BE59","292436","F2EFE5","D64C22","754129"],
                ["1CBAC1","67AC54","DF9233","628EE3"]),
            [Especie.Silvane]=new(["FFE0BE","EFB184","B67B59","81503A"],
                ["8B568F","FFD56C","242539","E6EEFF","EB6C32","865134"],
                ["48CED0","52AC66","CE8129","689EEF"]),
            [Especie.Brumor]=new(["F6BD91","CC8258","945539","5F3931"],
                ["694178","D79E49","261E26","EDE1D6","ED5422","774026"],
                ["38AAA6","8EBA4A","FFAB38","688ED7"])
        };

    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]
    public bool PaletaComum {get;init;}
    internal PaletaEspecie Cores=>Paletas[PaletaComum?Especie.Vareli:Especie];

    internal static readonly IReadOnlyList<(string Nome,Aparencia Visual)> Modelos=
    [
        ("Aventureiro",new(Especie.Vareli,CorpoVisual.Regular,Corte.Franja,BarbaVisual.Nenhuma,0,0,0,RoupaVisual.Tunica)),
        ("Patrulheiro",new(Especie.Silvane,CorpoVisual.Regular,Corte.Longo,BarbaVisual.Nenhuma,1,1,1,RoupaVisual.Faixa)),
        ("Ladino",new(Especie.Vareli,CorpoVisual.Regular,Corte.Coque,BarbaVisual.Curta,2,2,2,RoupaVisual.Couro,Olhar.Estreito)),
        ("Mago",new(Especie.Silvane,CorpoVisual.Robusto,Corte.Coque,BarbaVisual.Cheia,3,3,3,RoupaVisual.Manto)),
        ("Guerreiro",new(Especie.Brumor,CorpoVisual.Robusto,Corte.Raspado,BarbaVisual.Curta,1,4,2,RoupaVisual.Placas,Olhar.Estreito)),
        ("Paladino",new(Especie.Brumor,CorpoVisual.Regular,Corte.Franja,BarbaVisual.Nenhuma,0,5,1,RoupaVisual.Gala))
    ];

    // Pontos de partida da criação. O carregamento usa sempre as peças gravadas.
    internal static Aparencia Inicial(int modelo,EstiloVisual estilo)
    {
        var baseVisual=modelo<0
            ?new Aparencia(Especie.Vareli,CorpoVisual.Regular,Corte.Raspado,BarbaVisual.Nenhuma,0,5,0,RoupaVisual.Tunica)
            :Modelos[modelo].Visual;
        baseVisual=baseVisual with {PaletaComum=true};
        if(estilo==EstiloVisual.Masculino)return baseVisual;
        return baseVisual with {
            Estilo=estilo, Barba=BarbaVisual.Nenhuma,
            Corpo=baseVisual.Especie switch {
                Especie.Silvane=>CorpoVisual.Esbelto,Especie.Brumor=>CorpoVisual.Robusto,_=>CorpoVisual.Regular},
            Corte=baseVisual.Especie switch {
                Especie.Silvane=>Corte.TrancaLateral,Especie.Brumor=>Corte.TrancasCurtas,
                _=>modelo==2?Corte.RaboAlto:Corte.CoqueAlto}
        };
    }

    internal ModeloD Montar()
    {
        var p=Cores;
        string tecido=Roupa switch {
            RoupaVisual.Faixa=>"448044", RoupaVisual.Couro=>"303148", RoupaVisual.Manto=>"713DA2",
            RoupaVisual.Placas=>"BA3534", RoupaVisual.Gala=>"416DA0", _=>"118F98"
        };
        return new ModeloD {
            Visual=this,
            Penteado=Corte switch {
                Corte.CoqueAlto=>PenteadoLocal.CoqueAlto,Corte.RaboAlto=>PenteadoLocal.RaboAlto,
                Corte.TrancaLateral=>PenteadoLocal.TrancaLateral,Corte.TrancasCurtas=>PenteadoLocal.TrancasCurtas,
                _=>PenteadoLocal.Original},
            Paleta=new(){Pele=new(p.Peles[Pele]),Cabelo=new(p.Cabelos[Cabelo]),Tunica=new(tecido)},
            Mochila=Roupa is RoupaVisual.Tunica or RoupaVisual.Faixa
        };
    }
}
