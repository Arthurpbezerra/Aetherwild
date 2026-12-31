using System;
using System.Collections.Generic;
using System.Numerics;
using Cubetuzas.Voxels;
using Cubetuzas.Figuras;

namespace Cubetuzas.Exploracao;

internal enum Arte { Giro,Avanco,Tormenta,Sismo,Salto,Furia,Rapido,Veu,Danca,
    Leque,Perfurante,Chuva,Fogo,Teleporte,Meteoro,Escudo,Cura,Barreira }

internal sealed record Habilidade(string Id,string Nome,Classe Classe,int Slot,ItemInicial[] Armas,
    float Mana,float Stamina,float Alcance,float Recarga,(int Nivel,float Potencia)[] Graus)
{
    internal int Grau(int nivel)=>Array.FindLastIndex(Graus,g=>nivel>=g.Nivel)+1;
    internal Arte Tipo {get;init;}
    internal float Potencia(int nivel)=>Graus[Grau(nivel)-1].Potencia;
    internal bool Aceita(ItemInicial? arma,bool escudo)=>Array.Exists(Armas,a=>a==arma)
        && (Classe!=Classe.Paladino || escudo);

    private static Habilidade Nova(Arte tipo,Classe classe,int slot,string nome,int custo,float alcance,float baseGrau)
        =>new($"{classe}.{tipo}".ToLowerInvariant(),nome,classe,slot,[Equipamento.Inicial(classe).Direita],
            custo,0,alcance,0,[(1,baseGrau),(5,baseGrau*1.25f),(10,baseGrau*1.5f)]){Tipo=tipo};

    internal static readonly Habilidade Fogo=Nova(Arte.Fogo,Classe.Mago,0,"Bola de fogo",40,18,2) with {Id="mago.bola_fogo"};
    private static readonly Habilidade[] Catalogo=[
        Nova(Arte.Giro,Classe.Aventureiro,0,"Corte giratório",18,3,1.6f),
        Nova(Arte.Avanco,Classe.Aventureiro,1,"Investida",24,10,2),
        Nova(Arte.Tormenta,Classe.Aventureiro,2,"Tempestade de lâminas",55,4,1.25f),
        Nova(Arte.Sismo,Classe.Guerreiro,0,"Golpe sísmico",35,3.5f,1.4f),
        Nova(Arte.Salto,Classe.Guerreiro,1,"Salto esmagador",28,6,2.4f),
        Nova(Arte.Furia,Classe.Guerreiro,2,"Fúria",50,0,1.5f),
        Nova(Arte.Rapido,Classe.Ladino,0,"Ataque veloz",14,4.5f,1.8f),
        Nova(Arte.Veu,Classe.Ladino,1,"Invisibilidade",30,0,4),
        Nova(Arte.Danca,Classe.Ladino,2,"Dança das adagas",50,3,1.05f),
        Nova(Arte.Leque,Classe.Patrulheiro,0,"Disparo múltiplo",18,26,.9f),
        Nova(Arte.Perfurante,Classe.Patrulheiro,1,"Flecha perfurante",25,32,2),
        Nova(Arte.Chuva,Classe.Patrulheiro,2,"Chuva de flechas",55,24,1.2f),
        Fogo,
        Nova(Arte.Teleporte,Classe.Mago,1,"Teleporte",24,12,1),
        Nova(Arte.Meteoro,Classe.Mago,2,"Meteoro",60,22,4.8f),
        Nova(Arte.Escudo,Classe.Paladino,0,"Impacto de escudo",18,3,1.8f),
        Nova(Arte.Cura,Classe.Paladino,1,"Cura",32,0,30),
        Nova(Arte.Barreira,Classe.Paladino,2,"Barreira sagrada",55,0,4)
    ];
    // Os desbloqueios são função da classe e da experiência persistidas no save.
    internal static Habilidade? Buscar(Classe? classe,int slot)=>
        Array.Find(Catalogo,h=>h.Classe==classe && h.Slot==slot);
}

internal sealed class Habilidades
{
    private readonly Dictionary<string,float> tempos=new();
    internal float Furia {get;private set;}
    internal float Multiplicador {get;private set;}=1;
    internal float Veu {get;private set;}
    internal float Barreira {get;private set;}
    internal static bool FaixaInvestida(Secoes mundo,Vector3 de,Vector3 ate,Vector3 frente,Vector3 alvo)
    {
        var delta=ate-de;
        float t=Math.Clamp(Vector3.Dot(alvo-de,delta)/Math.Max(.00001f,delta.LengthSquared()),0,1);
        var origem=Vector3.Lerp(de,ate,t);
        var d=alvo-origem;
        float longo=Vector3.Dot(d,frente);
        float lateral=d.X*frente.Y-d.Y*frente.X;
        return longo>=-.2f && longo<=2.5f && Math.Abs(lateral)<=1.65f && Math.Abs(d.Z)<=1.45f &&
            Interacao.CaminhoLivre(mundo,origem,alvo);
    }

    internal static bool Alcanca(Secoes mundo,Vector3 centro,Vector3 ponto,float raio,Vector3? frente)
    {
        var d=ponto-centro;
        return d.LengthSquared()<=raio*raio && (frente==null || Vector3.Dot(d,frente.Value)>=.4f*d.Length())
            && Interacao.CaminhoLivre(mundo,centro,ponto);
    }
    internal void Revelar()=>Veu=0;
    internal void LimparEfeitos(){Furia=Veu=Barreira=0;Multiplicador=1;}
    internal void Ativar(Arte tipo,float potencia)
    {
        switch(tipo)
        {
            case Arte.Furia: Furia=6;Multiplicador=potencia;break;
            case Arte.Veu: Veu=potencia;break;
            case Arte.Barreira: Barreira=potencia;break;
        }
    }
    internal Habilidade? Preparo {get;private set;}
    internal float Restante(Habilidade h)=>tempos.GetValueOrDefault(h.Id);

    internal void Avancar(float dt)
    {
        if(dt<=0 || !float.IsFinite(dt))return;
        Furia=Math.Max(0,Furia-dt);
        if(Furia==0)Multiplicador=1;
        Veu=Math.Max(0,Veu-dt);
        Barreira=Math.Max(0,Barreira-dt);
        foreach(var (id,t) in tempos)
            if(t<=dt)tempos.Remove(id);
            else tempos[id]=t-dt;
    }

    internal void Interromper()=>Preparo=null;

    internal string Validar(Habilidade h,Classe? classe,int nivel,ItemInicial? arma,bool livre,
        Recursos recursos,float distancia,bool visivel,bool escudo=false)
    {
        if(classe!=h.Classe || h.Grau(nivel)==0)return "Habilidade bloqueada";
        if(!h.Aceita(arma,escudo))return "Arma incompatível";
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
