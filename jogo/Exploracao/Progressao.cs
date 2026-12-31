using System;
using System.Numerics;
using System.Collections.Generic;

namespace Cubetuzas.Exploracao;

internal sealed class Progressao
{
    internal const int Limite=20, PremioBrumelo=100;
    internal const double Intervalo=120;
    internal const float DistanciaSegura=18;
    internal static int Custo(int nivel)=>100+25*(nivel-1);
    internal static int Teto=> (Limite-1)*(Custo(1)+Custo(Limite-1))/2;
    internal int Total {get;private set;}
    internal int Nivel {get;private set;}=1;
    internal int Parcial {get;private set;}
    internal bool Maximo=>Nivel==Limite;

    internal int Receber(int pontos)
    {
        if(pontos<=0 || Maximo)return 0;
        int ganho=Math.Min(pontos,Teto-Total);
        Total+=ganho;
        Parcial+=ganho;
        while(!Maximo && Parcial>=Custo(Nivel))
        {
            Parcial-=Custo(Nivel);
            Nivel++;
        }
        return ganho;
    }

    // A região é definida pelo centro do setor. O terreno define a dificuldade local.
    internal static int NivelRegional(int setor,Vector2 inicio,int dificuldade)
    {
        var centro=new Vector2(setor%Bandos.Setores+.5f,setor/Bandos.Setores+.5f)*Escalas.Secao;
        return Math.Clamp((int)(Vector2.Distance(centro,inicio)/56)+dificuldade,1,Limite);
    }
    internal static int PremioDerrota(Cascardo inimigo,Dictionary<int,double> retornos,double agora)
    {
        if(inimigo.Id<0 || inimigo.Vida.Vivo || !retornos.TryAdd(inimigo.Id,agora+Intervalo))return 0;
        return Premio(inimigo.Nivel);
    }
    internal static int Premio(int nivel)=>25+5*(nivel-1)+Math.Max(0,nivel-5);
    internal static bool PodeVoltar(double restante,Vector3 posto,Vector3 jogador)=>
        restante<=0 && Vector2.DistanceSquared(new(posto.X,posto.Y),new(jogador.X,jogador.Y))>=DistanciaSegura*DistanciaSegura;
}
