using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Cubetuzas.WorldGen;

namespace Cubetuzas.Exploracao;

internal record Visita(int Entrada,int Versao,int Salas,EstadoSaque Bau,int Mortos=0,Marco Marcos=Marco.Nenhum,int Tentativa=1);
internal record EstadoRuinas(int Ativa,Visita[] Visitas);

internal sealed class Expedicoes
{
    private readonly Dictionary<int,Visita> historico=new();
    internal Ruinas? Atual {get;private set;}
    internal int Reveladas {get;private set;}
    internal Saque Tesouro {get;private set;}=new();
    internal Mecanismos Desafios {get;private set;}=null!;
    internal int Tentativa {get;private set;}=1;
    internal int SementeSaque(int seed)=>unchecked(seed^(Tentativa-1)*104729);
    internal bool Visitada(int entrada)=>historico.ContainsKey(entrada);
    internal bool Compativel(int entrada)=>!historico.TryGetValue(entrada,out var v) || v.Versao is Ruinas.Topologia or Ruinas.Versao;
    internal int Numero(int entrada)=>historico.GetValueOrDefault(entrada)?.Tentativa??1;

    // A confirmação é feita no portal. Nunca reiniciar uma visita na saída comum.
    internal void NovaTentativa(Ruinas mapa)
    {
        if(Atual!=null)throw new InvalidOperationException("Saia da instância antes de reiniciar.");
        var anterior=historico.GetValueOrDefault(mapa.Entrada);
        var ponto=mapa.Inicio+System.Numerics.Vector3.UnitX*3;
        var itens=anterior?.Bau.Pendentes.Select(a=>a with {Ponto=ponto,Resgate=true}).ToArray()??[];
        historico[mapa.Entrada]=new(mapa.Entrada,Ruinas.Versao,1,new(0,[],itens),
            Tentativa:checked((anterior?.Tentativa??0)+1));
    }
    internal int Mortos {get;private set;}
    internal bool Vencer(Cascardo h,int seed,int bioma)
    {
        if(Atual==null || !h.Guardiao || h.Vida.Vivo || (Mortos&(1<<h.Id))!=0)return false;
        Mortos|=1<<h.Id;
        Tesouro.Derrota(SementeSaque(seed)^Ativa,h,bioma);
        return true;
    }
    internal int Ativa=>Atual?.Entrada??-1;

    internal void Restaurar(EstadoRuinas? e)
    {
        Atual=null;
        historico.Clear();
        if(e!=null)foreach(var v in e.Visitas)historico.Add(v.Entrada,v);
    }
    internal void Iniciar(Ruinas mapa)
    {
        if(!Compativel(mapa.Entrada))throw new InvalidOperationException("Planta incompatível");
        Tentativa=Numero(mapa.Entrada);
        Atual=mapa;
        var visita=historico.GetValueOrDefault(Ativa);
        // Mesma árvore e IDs na v2, mas coordenadas antigas não são mais transitáveis.
        if(visita is {Versao:Ruinas.Topologia})
        {
            var ponto=mapa.Inicio+System.Numerics.Vector3.UnitX*3;
            var pendentes=visita.Bau.Pendentes.Select(a=>a with {Ponto=ponto,Resgate=true}).ToArray();
            visita=visita with {Versao=Ruinas.Versao,Bau=visita.Bau with {Pendentes=pendentes}};
        }
        Mortos=visita?.Versao==Ruinas.Versao?visita.Mortos:0;
        Desafios=new(mapa,visita?.Versao==Ruinas.Versao?visita.Marcos:Marco.Nenhum);
        Reveladas=visita?.Versao==Ruinas.Versao?visita.Salas|1:1;
        Tesouro=new Saque();
        Tesouro.Restaurar(visita?.Bau);
    }
    internal void Revelar(int i)
    {
        if(i>=0 && Atual!=null && i<Atual.Salas.Length)Reveladas|=1<<i;
    }
    private void Registrar()
    {
        if(Atual!=null)historico[Ativa]=new(Ativa,Ruinas.Versao,Reveladas,Tesouro.Capturar(),Mortos,Desafios.Estado,Tentativa);
    }
    internal void Sair(){Registrar();Atual=null;}
    internal EstadoRuinas Capturar()
    {
        Registrar();
        return new(Ativa,historico.Values.OrderBy(v=>v.Entrada).ToArray());
    }
    internal static void Validar(EstadoRuinas e,Exemplar[] itens,EstadoSaque? fora)
    {
        if(e.Visitas==null || e.Visitas.Length>16 || e.Visitas.Any(v=>v==null || (uint)v.Entrada>=16 ||
            v.Tentativa is <1 or int.MaxValue || v.Versao<1 || v.Salas is <1 or >4095 || v.Bau==null) ||
            e.Visitas.Select(v=>v.Entrada).Distinct().Count()!=e.Visitas.Length ||
            e.Ativa!=-1 && !e.Visitas.Any(v=>v.Entrada==e.Ativa))throw new InvalidDataException("Registro de ruínas inválido.");
        var ids=new HashSet<Guid>(fora?.Pendentes.Select(a=>a.Item.Id)??[]);
        foreach(var v in e.Visitas)
        {
            Saque.Validar(v.Bau,itens);
            if((uint)v.Marcos>7 || (v.Marcos & (Marco.Chave|Marco.Portao))==Marco.Portao ||
                v.Bau.Abertos.Any(i=>i!=v.Entrada && i!=v.Entrada+16 && i!=v.Entrada+32) || (uint)v.Mortos>=1<<24 ||
                v.Bau.Derrotas!=System.Numerics.BitOperations.PopCount((uint)v.Mortos) ||
                v.Bau.Pendentes.Count(a=>!a.Resgate)>v.Bau.Abertos.Length+v.Bau.Derrotas ||
                v.Bau.Pendentes.Any(a=>!ids.Add(a.Item.Id)))throw new InvalidDataException("Tesouro repetido.");
        }
    }
}
