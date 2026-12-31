using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Cubetuzas.WorldGen;

namespace Cubetuzas.Exploracao;

internal record Visita(int Entrada,int Versao,int Salas,EstadoSaque Bau);
internal record EstadoRuinas(int Ativa,Visita[] Visitas);

internal sealed class Expedicoes
{
    private readonly Dictionary<int,Visita> historico=new();
    internal Ruinas? Atual {get;private set;}
    internal int Reveladas {get;private set;}
    internal Saque Tesouro {get;private set;}=new();
    internal int Ativa=>Atual?.Entrada??-1;

    internal void Restaurar(EstadoRuinas? e)
    {
        historico.Clear();
        if(e!=null)foreach(var v in e.Visitas)historico.Add(v.Entrada,v);
    }
    internal void Iniciar(Ruinas mapa)
    {
        Atual=mapa;
        var visita=historico.GetValueOrDefault(Ativa);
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
        if(Atual!=null)historico[Ativa]=new(Ativa,Ruinas.Versao,Reveladas,Tesouro.Capturar());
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
            v.Versao<1 || v.Salas is <1 or >4095 || v.Bau==null) ||
            e.Visitas.Select(v=>v.Entrada).Distinct().Count()!=e.Visitas.Length ||
            e.Ativa!=-1 && !e.Visitas.Any(v=>v.Entrada==e.Ativa))throw new InvalidDataException("Registro de ruínas inválido.");
        var ids=new HashSet<Guid>(fora?.Pendentes.Select(a=>a.Item.Id)??[]);
        foreach(var v in e.Visitas)
        {
            Saque.Validar(v.Bau,itens);
            if(v.Bau.Abertos.Any(i=>i!=v.Entrada) || v.Bau.Pendentes.Length>v.Bau.Abertos.Length ||
                v.Bau.Pendentes.Any(a=>!ids.Add(a.Item.Id)))throw new InvalidDataException("Tesouro repetido.");
        }
    }
}
