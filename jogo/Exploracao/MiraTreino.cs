using System;
using System.Numerics;

namespace Cubetuzas.Exploracao;

internal enum Assistencia { Desligada, Leve, Moderada }

internal readonly record struct MiraTreino(float Rumo,float Erro,float Restante,string Motivo)
{
    internal static MiraTreino Calcular(Assistencia modo,float rumo,Vector3 delta,bool livre)
    {
        const float grau=MathF.PI/180;
        float alvo=MathF.Atan2(delta.X,-delta.Y);
        float desvio=MathF.IEEERemainder(alvo-rumo,2*MathF.PI);
        float erro=MathF.Abs(desvio)/grau;
        bool leve=modo==Assistencia.Leve;
        string motivo=modo==Assistencia.Desligada?"livre":
            delta.LengthSquared()>3.5f*3.5f || MathF.Abs(delta.Z)>1?"fora de alcance":
            !livre?"obstáculo":erro>(leve?26:48)?"fora do cone":"";
        if(motivo.Length>0)return new(rumo,erro,erro,motivo);
        float correcao=MathF.Min(erro*(leve?.5f:.90f),leve?10:30);
        return new(rumo+MathF.CopySign(correcao*grau,desvio),erro,erro-correcao,"");
    }
}
