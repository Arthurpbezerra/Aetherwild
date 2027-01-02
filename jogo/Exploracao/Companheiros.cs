using System;
using System.IO;

namespace Cubetuzas.Exploracao;

internal enum EspeciePet { Brumelo, Luneco }

// Pet em Partida mantém a posição e a conquista original. Só o ativo soma percurso.
internal readonly record struct Companheiros(EspeciePet Ativo,bool LunecoDomado,float TrilhaBrumelo,float TrilhaLuneco)
{
    internal const int Limite=400;
    internal float Percurso=>Ativo==EspeciePet.Brumelo?TrilhaBrumelo:TrilhaLuneco;
    internal float Espera=>EsperaPorNivel(Nivel);
    internal static float EsperaPorNivel(int nivel)=>2-.25f*(nivel-1);
    internal int Nivel=>1+(int)Percurso/100;
    internal Companheiros Avancar(float distancia)
    {
        float total=Math.Min(Limite,Percurso+distancia);
        return Ativo==EspeciePet.Brumelo?this with {TrilhaBrumelo=total}:this with {TrilhaLuneco=total};
    }

    internal Companheiros Alternar()=>!LunecoDomado?this:this with {
        Ativo=Ativo==EspeciePet.Brumelo?EspeciePet.Luneco:EspeciePet.Brumelo};

    internal void Validar(bool amigo)
    {
        static bool Valido(float n)=>n is >=0 and <=Limite;
        if(!Enum.IsDefined(Ativo) || !Valido(TrilhaBrumelo) || !Valido(TrilhaLuneco) ||
            !amigo && this!=default || !LunecoDomado && (Ativo==EspeciePet.Luneco || TrilhaLuneco!=0))
            throw new InvalidDataException("Vínculo de companheiro inválido.");
    }
}
