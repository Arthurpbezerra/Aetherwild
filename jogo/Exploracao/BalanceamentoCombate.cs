using System;
using Cubetuzas.Figuras;

namespace Cubetuzas.Exploracao;

internal sealed record PerfilCombate(float Base,float Velocidade,float Preparo,float Execucao,
    float Recuperacao,float Mobilidade,float Janela,float Pausa,float Cadencia,Golpe[] Serie,float BonusBasico=1)
{
    internal float DanoHabilidade=>Base*BalanceamentoCombate.FatorDanoArmas;
    internal float Dano=>DanoHabilidade*BonusBasico;
    internal RitmoCorte Calcular(AjusteGolpe a,float multiplicador=1,bool ciclo=false)
    {
        float velocidade=Math.Clamp(a.AttackSpeed*multiplicador,.5f,3f)*Velocidade;
        // Média dos fatores da série anterior. O modo manual conserva o tempo por gesto.
        float fator=ciclo?Cadencia:a.Tipo switch {Golpe.Vertical=>1.12f,Golpe.Estocada=>.86f,
            Golpe.Ascendente=>1.05f,_=>1f};
        float inicio=Preparo*a.Preparo*fator/velocidade;
        float fim=inicio+Execucao*a.Execucao*fator/velocidade;
        float duracao=fim+Recuperacao*a.Recuperacao*fator/velocidade;
        return new(inicio,fim,duracao,1-Math.Clamp(Mobilidade*a.Mobilidade,0,1),a.Tipo,a.Corpo);
    }
}

internal sealed record PerfilDisparo(float Base,float Preparo,float Sustentacao,float Retorno,float Velocidade,float Alcance)
{
    internal float Dano=>Base*BalanceamentoCombate.FatorDanoArmas;
    internal float Soltura=>Preparo+Sustentacao;
    internal float Ciclo=>Soltura+Retorno;
}

internal static class BalanceamentoCombate
{
    // Dano base, preparo, sustentação, retorno, blocos por segundo, alcance.
    internal static readonly PerfilDisparo Arco=new(35,.30f,.65f,.27f,32,36);
    internal static readonly PerfilDisparo Cajado=new(45,.36f,.08f,.40f,21,28);
    internal const float DanoCascardo=5f;
    internal static float DanoRegional(int nivel)=>DanoCascardo*(1+.04f*(Math.Min(nivel,10)-1)+.03f*Math.Max(0,nivel-10));
    internal const float FatorDanoArmas=.2f;
    internal const float MeioArcoGuarda=60;
    // Base, velocidade, preparo, execução, recuperação, mobilidade, abertura da fila, pausa máxima.
    // Tempos em segundos. Mobilidade e abertura são frações de 0 a 1.
    internal static readonly PerfilCombate Espada=new(30,1,.12f,.17f,.24f,.90f,.60f,.24f,
        2.86f/3, [Golpe.Descendente,Golpe.DiagonalInversa]);
    internal static readonly PerfilCombate EspadaGrande=new(45,1,.19f,.24f,.31f,.75f,.50f,.30f,
        3.12f/3, [Golpe.HorizontalDireito,Golpe.HorizontalEsquerdo]);
    internal static readonly PerfilCombate Adagas=new(18,1.35f,.10f,.15f,.18f,1f,.42f,.21f,
        3.72f/4, [Golpe.Estocada,Golpe.Estocada],BonusBasico:1.5f);
    internal static readonly PerfilCombate Machado=new(37.5f,1,.13f,.18f,.24f,.85f,.55f,.25f,
        3.05f/3, [Golpe.Descendente,Golpe.Vertical]);
    internal static readonly PerfilCombate Battleaxe=new(60,1,.21f,.25f,.34f,.65f,.46f,.33f,
        3.12f/3, [Golpe.HorizontalDireito,Golpe.HorizontalEsquerdo]);
    internal static readonly PerfilCombate Escudo=new(30,1,.12f,.17f,.24f,.85f,.60f,.24f,
        1, [Golpe.HorizontalDireito,Golpe.HorizontalEsquerdo]);

    internal static PerfilCombate Obter(ItemInicial? arma,bool escudo,bool dupla)=>arma switch {
        ItemInicial.Adaga=>Adagas,
        ItemInicial.Machado=>dupla?Battleaxe:Machado,
        ItemInicial.Espada=>dupla?EspadaGrande:escudo?Escudo:Espada,
        _=>throw new ArgumentException("Arma sem ataque corpo a corpo.")
    };
}
