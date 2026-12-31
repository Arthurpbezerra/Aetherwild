using System;
using System.Numerics;
using Cubetuzas.Figuras;

namespace Cubetuzas.Exploracao;

internal sealed class Combo
{
    private float tolerancia;
    internal int Etapa {get;private set;}
    internal bool Pendente {get;private set;}
    internal bool Esquerda {get;private set;}
    private float pausa;
    private RitmoCorte proximo;
    private bool proximaEsquerda;
    internal TransicaoCombo Ligacao {get;private set;}

    internal void Animar(RitmoCorte ritmo,float tempo,float dt,bool repetir)
    {
        if(tempo<0)
        {
            // Soltar no último quadro não deve reservar mais um ataque.
            Ligacao=Ligacao with {Peso=Math.Max(0,Ligacao.Peso-dt/.09f)};
            return;
        }
        if(tempo<ritmo.Inicio && Ligacao.Peso>0)
        {
            var de=Ligacao.De;
            Ligacao=TransicaoCombo.Amostrar(de,ritmo,Ligacao.MaoAnterior,Esquerda,
                de.Duracao-de.Fim+tempo,Math.Min(1,Ligacao.Peso+dt/.075f));
            return;
        }
        if(tempo<ritmo.Fim){Ligacao=default;return;}
        float alvo=Pendente || repetir?1:0;
        float peso=Math.Clamp(alvo,Ligacao.Peso-dt/.085f,Ligacao.Peso+dt/.085f);
        Ligacao=peso>0?TransicaoCombo.Amostrar(ritmo,proximo,Esquerda,proximaEsquerda,
            tempo-ritmo.Fim,peso):default;
    }

    internal void Limpar()
    {
        Ligacao=default;
        Etapa=0;
        pausa=0;
        Pendente=Esquerda=false;
    }

    internal static bool Frontal(Vector3 delta,float yaw)
    {
        var d=new Vector2(delta.X,delta.Y);
        return d.LengthSquared()>.0001f &&
            Vector2.Dot(Vector2.Normalize(d),new(-MathF.Sin(yaw),MathF.Cos(yaw)))>=MathF.Cos(BalanceamentoCombate.MeioArcoGuarda*MathF.PI/180);
    }

    // Um clique no fim da ação reserva somente o próximo golpe.
    internal bool Solicitar(CorteEspada corte,ItemInicial arma,bool escudo,bool dupla,AjusteGolpe ajuste,bool manual,float multiplicador=1)
    {
        if(arma is not (ItemInicial.Adaga or ItemInicial.Machado or ItemInicial.Espada))return false;
        var perfil=BalanceamentoCombate.Obter(arma,escudo,dupla);
        if(corte.EmCurso)
        {
            if(!manual && corte.Tempo>=corte.Ritmo.Inicio+perfil.Janela*(corte.Ritmo.Fim-corte.Ritmo.Inicio))
                Pendente=true;
            return false;
        }
        int i=manual?0:Etapa%perfil.Serie.Length;
        var ataque=ajuste with {Tipo=manual?ajuste.Tipo:perfil.Serie[i]};
        var ritmo=perfil.Calcular(ataque,multiplicador,!manual);
        tolerancia=perfil.Pausa;
        if(!corte.Iniciar(ritmo))return false;
        Etapa=i+1;
        int j=Etapa%perfil.Serie.Length;
        proximo=perfil.Calcular(ajuste with {Tipo=perfil.Serie[j]},multiplicador,true);
        proximaEsquerda=arma==ItemInicial.Adaga && j%2==1;
        if(manual)Ligacao=default;
        Esquerda=arma==ItemInicial.Adaga && i%2==1;
        pausa=0;
        Pendente=false;
        return true;
    }

    internal bool Atualizar(float dt)
    {
        if(Pendente)return true;
        if(Etapa!=0 && (pausa+=dt)>=tolerancia)Limpar();
        return false;
    }
}
