using System;
using System.Numerics;

namespace Cubetuzas.Exploracao;

internal readonly record struct PassoDefensivo(bool Dash,float Entrada=0)
{
    internal float Duracao=>Dash?.18f:Math.Min(.34f,Distancia/Math.Max(1,Entrada));
    internal float Distancia=>Dash?3.5f:4;
    internal float Recuperacao=>Dash?.26f:0f;
    internal float Fim=>Duracao+Recuperacao;
    private float Base=>Dash?0:Entrada>0?Math.Min(1,Entrada*Duracao/Distancia):.85f;
    internal float Pico=>(1.5f-.5f*Base)*Distancia/Duracao;
    internal float Fracao(float t)=>Math.Clamp(t/Duracao,0,1);
    internal float Percurso(float t)
    {
        float u=Fracao(t);
        float curva=u*u*(3-2*u);
        return Distancia*(Base*u+(1-Base)*curva);
    }
    internal string Fase(float t)=>t<0?"Espera":t<Duracao?"Deslocamento":t<Fim?"Recuperação":"Livre";
}

internal sealed class Esquiva
{
    internal const float Intervalo=1.1f;
    internal PassoDefensivo Passo {get;private set;}
    internal Vector2 Direcao {get;private set;}
    internal float Tempo {get;private set;}=Intervalo;
    internal bool Ativa=>Tempo<Passo.Fim;
    internal bool Protegido=>protecao && Tempo>=.05f && Tempo<.17f;
    private bool protecao;

    internal bool Iniciar(Vector2 rumo,bool dash,bool proteger,CorteEspada ataque,float velocidade=0)
    {
        if(Tempo<Intervalo || rumo.LengthSquared()<.001f ||
           ataque.EmCurso && ataque.Tempo>=ataque.Ritmo.Inicio && ataque.Tempo<ataque.Ritmo.Fim)return false;
        Direcao=Vector2.Normalize(rumo);
        Passo=new(dash,velocidade);
        protecao=proteger;
        Tempo=0;
        return true;
    }

    // Integrar pela diferença do percurso acumulado, inclusive no último quadro parcial.
    internal float Avancar(float dt)
    {
        float antes=Tempo;
        Tempo=Math.Min(Intervalo,Tempo+dt);
        return Passo.Percurso(Tempo)-Passo.Percurso(antes);
    }

    internal void Interromper()=>Tempo=Math.Max(Tempo,Passo.Fim);
    internal void Reiniciar()=>Tempo=Intervalo;
}
