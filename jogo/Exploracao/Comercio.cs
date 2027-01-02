using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using Cubetuzas.Figuras;

namespace Cubetuzas.Exploracao;

internal enum PedidoLocal { Disponivel, EmAndamento, Concluido }
internal record Banca(string Id,Exemplar[] Pecas);
internal record Economia(int Moedas,Banca[] Bancas);

internal sealed partial class Inventario
{
    internal const int PremioVisita=12;
    internal PedidoLocal Pedido {get;private set;}

    internal void AceitarVisita()
    {
        if(Pedido==PedidoLocal.Disponivel)Pedido=PedidoLocal.EmAndamento;
    }

    internal bool ConcluirVisita(bool comBrumelo)
    {
        if(!comBrumelo || Pedido!=PedidoLocal.EmAndamento || Moedas>int.MaxValue-PremioVisita)return false;
        Moedas+=PremioVisita;
        Pedido=PedidoLocal.Concluido;
        return true;
    }

    internal const int SaldoInicial=60, Pernoite=8, Infusao=4;
    internal int Moedas {get;private set;}=SaldoInicial;
    private readonly Dictionary<string,List<Exemplar>> bancas=new();

    internal static int Preco(Exemplar item)=>12+item.Nivel*4+(int)item.Raridade*16+
        (ModeloItem.Buscar(item.Modelo).Categoria!=null?8:0);

    internal IReadOnlyList<Exemplar> Estoque(FichaLocal f)
    {
        if(bancas.TryGetValue(f.Id,out var atual))return atual;
        string[] modelos=f.Trabalho switch {
            Oficio.Forja=>["machado.trilha","espada.A","escudo.torre"],
            Oficio.Carpintaria=>["arco.freixo","cajado.prisma"],
            Oficio.Feira=>["anel.trilha","adaga.agulhas","espada.A"],
            _=>throw new ArgumentException("Morador sem banca.")};
        return bancas[f.Id]=modelos.Select(m=>new Exemplar(Guid.NewGuid(),m,1,Raridade.Comum,[],LocalItem.Mochila)).ToList();
    }

    internal string Negociar(FichaLocal f,Guid id,bool comprar)
    {
        if(!bancas.TryGetValue(f.Id,out var lista))return "Loja fechada.";
        if(comprar)
        {
            var item=lista.Find(i=>i.Id==id);
            if(item==null)return "Item indisponível.";
            int custo=Preco(item);
            if(Moedas<custo)return "Saldo insuficiente.";
            if(!GuardarSaque(item))return "Sem espaço na mochila.";
            lista.Remove(item);
            Moedas-=custo;
            return $"Compra concluída   −{custo} moedas";
        }
        var venda=itens.FirstOrDefault(i=>i.Id==id && i.Local==LocalItem.Mochila);
        if(venda==null)return "Só é possível vender peças da mochila.";
        int valor=Preco(venda)/2;
        if(lista.Count>=128 || Moedas>int.MaxValue-valor)return "Limite de negociação atingido.";
        if(!Descartar(id))return "Item indisponível.";
        lista.Add(venda with {Celula=null});
        Moedas+=valor;
        return $"Venda concluída   +{valor} moedas";
    }

    internal string Descansar(bool completo,Vida vida,Recursos recursos,Atributos limites)
    {
        int custo=completo?Pernoite:Infusao;
        if(Moedas<custo)return "Saldo insuficiente.";
        if(recursos.Estado.Mana>=limites.ManaMaxima && (!completo ||
            vida.Atual>=vida.Maxima && recursos.Estado.Stamina>=limites.StaminaMaxima))
            return "Nada a recuperar.";
        if(completo)vida.Curar(vida.Maxima);
        recursos.RecuperarLenda(completo?limites.StaminaMaxima:0,limites.ManaMaxima);
        Moedas-=custo;
        return $"Recuperação concluída   −{custo} moedas";
    }

    internal Economia CapturarEconomia()=>new(Moedas,bancas.Select(b=>new Banca(b.Key,[..b.Value])).ToArray());
    private void RestaurarEconomia(Economia? estado)
    {
        Moedas=estado?.Moedas??SaldoInicial;
        bancas.Clear();
        foreach(var b in estado?.Bancas??[])bancas.Add(b.Id,[..b.Pecas]);
    }

    internal static void ValidarEconomia(Economia e,Exemplar[] posse,int seed)
    {
        if(e.Moedas<0 || e.Bancas==null || e.Bancas.Length>128)throw new InvalidDataException("Economia inválida.");
        var lojas=new HashSet<string>();
        var ids=posse.Select(i=>i.Id).ToHashSet();
        foreach(var b in e.Bancas)
        {
            if(b?.Id==null || !b.Id.StartsWith($"{seed}/",StringComparison.Ordinal) || !lojas.Add(b.Id) ||
                b.Pecas==null || b.Pecas.Length>128)throw new InvalidDataException("Banca inválida.");
            Acervo.Validar(b.Pecas);
            foreach(var i in b.Pecas)
                if(i.Local!=LocalItem.Mochila || i.Celula!=null || !ids.Add(i.Id))
                    throw new InvalidDataException("Mercadoria duplicada ou equipada.");
        }
    }
}
