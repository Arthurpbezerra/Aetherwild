using System;
using System.Collections.Generic;
using Cubetuzas.Figuras;

namespace Cubetuzas.Exploracao;

internal sealed record Habilidade(string Id,string Nome,Classe Classe,int Slot,ItemInicial[] Armas,
    float Mana,float Stamina,float Alcance,float Recarga,(int Nivel,float Potencia)[] Graus)
{
    internal int Grau(int nivel)=>Array.FindLastIndex(Graus,g=>nivel>=g.Nivel)+1;
    internal static readonly Habilidade Fogo=new("mago.bola_fogo","Bola de fogo",Classe.Mago,0,
        [ItemInicial.Cajado],40,0,18,0,[(1,2f),(5,2.5f),(10,3f)]);
    private static readonly Habilidade[] Catalogo=[Fogo];
    // Os desbloqueios são função da classe e da experiência persistidas no save.
    internal static Habilidade? Buscar(Classe? classe,int slot)=>
        Array.Find(Catalogo,h=>h.Classe==classe && h.Slot==slot);
}

internal sealed class Habilidades
{
    private readonly Dictionary<string,float> tempos=new();
    internal Habilidade? Preparo {get;private set;}
    internal float Restante(Habilidade h)=>tempos.GetValueOrDefault(h.Id);

    internal void Avancar(float dt)
    {
        if(dt<=0 || !float.IsFinite(dt))return;
        foreach(var (id,t) in tempos)
            if(t<=dt)tempos.Remove(id);
            else tempos[id]=t-dt;
    }

    internal void Interromper()=>Preparo=null;

    internal string Validar(Habilidade h,Classe? classe,int nivel,ItemInicial? arma,bool livre,
        Recursos recursos,float distancia,bool visivel)
    {
        if(classe!=h.Classe || h.Grau(nivel)==0)return "Habilidade bloqueada";
        if(!Array.Exists(h.Armas,a=>a==arma))return "Arma incompatível";
        if(Restante(h)>0)return "Em recarga";
        if(!livre)return "Ação indisponível";
        if(recursos.Estado.Mana<h.Mana)return "Mana insuficiente";
        if(recursos.Estado.Stamina<h.Stamina)return "Stamina insuficiente";
        if(!float.IsFinite(distancia))return "Mire em um inimigo ou no boneco";
        if(distancia>h.Alcance)return "Fora de alcance";
        return visivel?"":"Caminho bloqueado";
    }

    internal bool Preparar(Habilidade h)
    {
        if(Preparo!=null || Restante(h)>0)return false;
        Preparo=h;
        return true;
    }

    // Consome o preparo uma única vez, inclusive quando a mira se perde.
    internal bool Executar(Recursos recursos,Func<bool> emitir)
    {
        if(Preparo is not {} h)return false;
        Preparo=null;
        if(recursos.Tentar(h.Stamina,h.Mana,emitir)!=Falta.Nenhuma)return false;
        if(h.Recarga>0)tempos[h.Id]=h.Recarga;
        return true;
    }
}
