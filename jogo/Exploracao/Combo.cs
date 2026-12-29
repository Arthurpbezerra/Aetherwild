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

    internal void Limpar()
    {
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
        var ritmo=perfil.Calcular(ataque,multiplicador);
        tolerancia=perfil.Pausa;
        if(!corte.Iniciar(ritmo))return false;
        Etapa=i+1;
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
