using System.Collections.Generic;
using Cubetuzas.Figuras;
using Cubetuzas.Voxels;

namespace Cubetuzas.Exploracao;

internal enum Recurso { Fruta, Erva }
internal readonly record struct Fonte(int X,int Y,int Z,Recurso Tipo)
{
    internal static Fonte? Localizar(Secoes mundo,Alvo alvo)
    {
        var (x,y,z,id,_)=alvo;
        if(id==71) return new(x,y,z,Recurso.Erva);
        if(id==73) return new(x,y,z,Recurso.Fruta);
        if(id!=72) return null;
        // A copa (73) identifica o arbusto inteiro, inclusive os blocos laterais (72).
        if(mundo.Ler(x,y,z+1)==73) return new(x,y,z+1,Recurso.Fruta);
        foreach(var (dx,dy) in vizinhos)
            if(mundo.Ler(x+dx,y+dy,z+1)==73) return new(x+dx,y+dy,z+1,Recurso.Fruta);
        return null;
    }
    private static readonly (int,int)[] vizinhos=[(-1,0),(1,0),(0,-1),(0,1)];
}

internal sealed partial class Inventario
{
    internal const int Limite=20;
    private readonly HashSet<Fonte> colhidas=new();
    private readonly Dictionary<Recurso,int> recursos=new();
    private Exemplar[] itens=[];
    private bool iniciado;
    internal Equipamento? Equipado {get;private set;}
    internal Exemplar[] CapturarItens()=>System.Array.ConvertAll(itens,i=>i with {Bonus=[..i.Bonus]});

    private void CarregarItens(Exemplar[] origem)
    {
        Equipado=Acervo.Validar(origem,true);
        itens=System.Array.ConvertAll(origem,i=>i with {Bonus=[..i.Bonus]});
        PerfilArmas=Armas.Calcular(Em(LocalItem.Principal),Em(LocalItem.Secundaria));
    }

    internal Fonte[] Fontes=>[..colhidas];

    internal void Restaurar(Partida dados)
    {
        iniciado=true;
        RestaurarEconomia(dados.Comercio);
        Pedido=dados.Pedido;
        CarregarItens(dados.Itens!);
        KitRecebido=dados.KitRecebido;
        MostruarioArmas=dados.MostruarioArmas;
        KitArmaduras=dados.KitArmaduras;
        OcultarElmo=dados.OcultarElmo;
        recursos[Recurso.Fruta]=dados.Frutas;
        recursos[Recurso.Erva]=dados.Ervas;
        colhidas.Clear();
        colhidas.UnionWith(dados.Colhidas);
    }

    internal bool Iniciar(Classe classe)
    {
        if(iniciado || itens.Length!=0 || KitRecebido) return false;
        iniciado=true;
        CarregarItens(Acervo.Inicial(Equipamento.Inicial(classe)));
        return true;
    }

    internal int Quantidade(ItemInicial item)
    {
        int total=0;
        foreach(var i in itens)if(ModeloItem.Buscar(i.Modelo).Categoria==item)total++;
        return total;
    }
    internal IEnumerable<(string Nome,int Quantidade,Recurso? Tipo)> Pilhas()
    {
        foreach(var tipo in System.Enum.GetValues<Recurso>())
            if(Quantidade(tipo)>0)yield return (tipo.ToString(),Quantidade(tipo),tipo);
        foreach(var arma in System.Enum.GetValues<ItemInicial>())
            if(Quantidade(arma)>0)yield return (arma.ToString(),Quantidade(arma),null);
    }

    internal int Quantidade(Recurso tipo)=>recursos.GetValueOrDefault(tipo);
    internal bool Colhida(Fonte fonte)=>colhidas.Contains(fonte);

    internal bool Colher(Fonte fonte)
    {
        int n=Quantidade(fonte.Tipo);
        if(n>=Limite || !colhidas.Add(fonte)) return false;
        recursos[fonte.Tipo]=n+1;
        return true;
    }

    internal bool Consumir(Recurso tipo,int quantidade=1)
    {
        int n=Quantidade(tipo);
        if(quantidade<=0 || quantidade>n) return false;
        recursos[tipo]=n-quantidade;
        return true;
    }
}
