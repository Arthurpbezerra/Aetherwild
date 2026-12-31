using System;
using System.Collections.Generic;
using System.Linq;

namespace Cubetuzas.Exploracao;

internal enum EstiloArmadura { Nenhum,Leve,Medio,Pesado,Mistico }

internal readonly record struct Traje(EstiloArmadura Cabeca,EstiloArmadura Peito,EstiloArmadura Luvas,
    EstiloArmadura Calcas,EstiloArmadura Botas,bool Colar);

internal static class Armaduras
{
    internal static IEnumerable<ModeloItem> Catalogo()
    {
        foreach(var (id,nome,linha) in new[]{
            ("folha","Folha",EstiloArmadura.Leve),("cedro","Cedro",EstiloArmadura.Medio),
            ("ferro","Ferro",EstiloArmadura.Pesado),("lume","Lume",EstiloArmadura.Mistico)})
        foreach(var (chave,parte,slot) in new[]{
            ("elmo","Capacete",LocalItem.Capacete),("peito","Peitoral",LocalItem.Peitoral),
            ("luvas","Luvas",LocalItem.Luvas),("calcas","Calças",LocalItem.Calcas),("botas","Botas",LocalItem.Botas)})
        {
            int defesa=linha switch {EstiloArmadura.Pesado=>4,EstiloArmadura.Medio=>3,_=>1};
            yield return new($"armadura.{id}.{chave}",$"{parte} · {nome}",null,null,false,slot,linha,
                defesa+(slot==LocalItem.Peitoral?2:0));
        }
        yield return new("colar.aurora","Colar · Aurora",null,null,false,LocalItem.Colar);
    }

    internal static Atributos Aplicar(Atributos baseFicha,IEnumerable<Exemplar> itens)
    {
        var p=baseFicha.Valores;
        int defesa=0;
        foreach(var i in itens)
        {
            if(i.Local is LocalItem.Mochila or LocalItem.Principal or LocalItem.Secundaria)continue;
            defesa+=ModeloItem.Buscar(i.Modelo).Defesa;
            foreach(var b in i.Bonus)
            {
                int n=(int)b.Valor;
                p=b.Tipo switch {
                    BonusItem.Vitalidade=>p with {Vitalidade=p.Vitalidade+n},
                    BonusItem.Forca=>p with {Forca=p.Forca+n},
                    BonusItem.Inteligencia=>p with {Inteligencia=p.Inteligencia+n},
                    BonusItem.Destreza=>p with {Destreza=p.Destreza+n},
                    BonusItem.Resistencia=>p with {Resistencia=p.Resistencia+n},
                    _=>throw new System.IO.InvalidDataException("Bônus de traje inválido.")
                };
            }
        }
        return new(p,defesa);
    }
}

internal sealed partial class Inventario
{
    internal bool KitArmaduras {get;private set;}
    internal bool OcultarElmo {get;set;}
    internal Atributos ComTraje(Atributos ficha)=>Armaduras.Aplicar(ficha,itens);
    internal Traje Aparato
    {
        get
        {
            EstiloArmadura EmParte(LocalItem l)=>Em(l) is {} p?Modelo(p).Estilo:EstiloArmadura.Nenhum;
            return new(OcultarElmo?EstiloArmadura.Nenhum:EmParte(LocalItem.Capacete),EmParte(LocalItem.Peitoral),
                EmParte(LocalItem.Luvas),EmParte(LocalItem.Calcas),EmParte(LocalItem.Botas),Em(LocalItem.Colar)!=null);
        }
    }

    internal string ReceberArmaduras()
    {
        if(KitArmaduras)return "Armaduras já recebidas.";
        var vagas=Enumerable.Range(0,Capacidade).Except(itens.Select(i=>i.Celula??-1)).ToArray();
        var modelos=Armaduras.Catalogo().ToArray();
        if(vagas.Length<modelos.Length)return $"Libere {modelos.Length-vagas.Length} espaços.";
        var novos=new List<Exemplar>(itens);
        for(int i=0;i<modelos.Length;i++)
        {
            var m=modelos[i];
            var atributo=m.Estilo switch {
                EstiloArmadura.Leve=>BonusItem.Destreza,
                EstiloArmadura.Medio=>m.Encaixe is LocalItem.Peitoral or LocalItem.Calcas?BonusItem.Vitalidade:BonusItem.Forca,
                EstiloArmadura.Pesado=>m.Encaixe is LocalItem.Luvas or LocalItem.Botas?BonusItem.Resistencia:BonusItem.Vitalidade,
                EstiloArmadura.Mistico=>BonusItem.Inteligencia,
                _=>BonusItem.Resistencia};
            novos.Add(new(Guid.NewGuid(),m.Chave,1,Raridade.Incomum,
                [new(atributo,m.Encaixe==LocalItem.Colar?3:m.Encaixe==LocalItem.Peitoral?2:1)],LocalItem.Mochila,vagas[i]));
        }
        CarregarItens(novos.ToArray());
        KitArmaduras=true;
        return "";
    }
}
