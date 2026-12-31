using System;

namespace Cubetuzas.Exploracao;

internal readonly record struct EstadoRecursos(float Stamina,float Mana,float Combate,
    float PausaStamina,float PausaMana,bool Exausto)
{
    internal static EstadoRecursos Cheio(Atributos a)=>new(a.StaminaMaxima,a.ManaMaxima,0,0,0,false);
    internal bool Valido(Atributos a)=>Stamina>=0 && Stamina<=a.StaminaMaxima &&
        Mana>=0 && Mana<=a.ManaMaxima && Combate is >=0 and <=Recursos.Seguranca &&
        PausaStamina is >=0 and <=Recursos.Descanso && PausaMana is >=0 and <=Recursos.DescansoMana &&
        (!Exausto || Stamina<Recursos.Retomar) && (Stamina>0 || Exausto);
}

internal enum Falta { Nenhuma, Stamina, Mana, Recusada }

internal sealed class Recursos
{
    internal const float Seguranca=5, CustoEsquiva=20, CorridaPorSegundo=15, Retomar=25;
    internal const float Descanso=.6f, DescansoMana=1, RegeneraStamina=20, RegeneraMana=12;
    private Atributos limites;
    internal EstadoRecursos Estado {get;private set;}=EstadoRecursos.Cheio(default);
    internal bool EmCombate=>Estado.Combate>0;
    internal bool PodeCorrer=>!EmCombate || !Estado.Exausto;

    internal void Restaurar(Atributos a,EstadoRecursos? salvo=null)
    {
        if(salvo is {} s && !s.Valido(a))throw new ArgumentException("Recursos fora dos limites.");
        limites=a;
        Estado=salvo??EstadoRecursos.Cheio(a);
    }

    internal void Ajustar(Atributos a,bool manterSaldo=false)
    {
        float vigor=Math.Clamp(Estado.Stamina+(manterSaldo?0:a.StaminaMaxima-limites.StaminaMaxima),0,a.StaminaMaxima);
        Estado=Estado with {
            Stamina=vigor, Exausto=vigor==0 || Estado.Exausto && vigor<Retomar,
            Mana=Math.Clamp(Estado.Mana+(manterSaldo?0:a.ManaMaxima-limites.ManaMaxima),0,a.ManaMaxima)
        };
        limites=a;
    }

    internal void RecuperarLenda(float vigor,float mana)
    {
        float stamina=Math.Min(limites.StaminaMaxima,Estado.Stamina+vigor);
        Estado=Estado with {Stamina=stamina,Exausto=Estado.Exausto && stamina<Retomar,
            Mana=Math.Min(limites.ManaMaxima,Estado.Mana+mana)};
    }

    internal void Hostilidade()=>Estado=Estado with {Combate=Seguranca};

    // Reserva síncrona. Uma ação recusada devolve o saldo e os tempos de recuperação.
    internal Falta Tentar(float stamina,float mana,Func<bool> iniciar)
    {
        if(!float.IsFinite(stamina) || !float.IsFinite(mana) || stamina<0 || mana<0)return Falta.Recusada;
        var antes=Estado;
        if(antes.Stamina<stamina)return Falta.Stamina;
        if(antes.Mana<mana)return Falta.Mana;
        Estado=antes with {
            Stamina=antes.Stamina-stamina, Mana=antes.Mana-mana,
            PausaStamina=stamina>0?Descanso:antes.PausaStamina,
            PausaMana=mana>0?DescansoMana:antes.PausaMana,
            Exausto=antes.Exausto || antes.Stamina==stamina
        };
        bool aceita=false;
        try { aceita=iniciar(); return aceita?Falta.Nenhuma:Falta.Recusada; }
        finally { if(!aceita)Estado=antes; }
    }

    internal void Avancar(float dt,bool correndo)
    {
        if(dt<=0 || !float.IsFinite(dt))return;
        var e=Estado;
        bool gastar=correndo && EmCombate && PodeCorrer;
        float vigor=gastar?Math.Max(0,e.Stamina-CorridaPorSegundo*Math.Min(dt,e.Combate)):
            Math.Min(limites.StaminaMaxima,e.Stamina+RegeneraStamina*Math.Max(0,dt-e.PausaStamina));
        float mana=Math.Min(limites.ManaMaxima,e.Mana+RegeneraMana*Math.Max(0,dt-e.PausaMana));
        Estado=new(vigor,mana,Math.Max(0,e.Combate-dt),gastar?Descanso:Math.Max(0,e.PausaStamina-dt),
            Math.Max(0,e.PausaMana-dt),vigor==0 || e.Exausto && vigor<Retomar);
    }
}
