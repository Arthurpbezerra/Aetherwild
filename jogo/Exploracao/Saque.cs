using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using Cubetuzas.Voxels;
using Cubetuzas.WorldGen;

namespace Cubetuzas.Exploracao;

internal record Achado(Vector3 Ponto,Exemplar Item,bool Resgate=false);
internal record EstadoSaque(int Derrotas,int[] Abertos,Achado[] Pendentes);
internal record Bau(int Setor,Vector3 Ponto,int Regiao,int Nivel,bool Especial=false);

// Pesos em porcentagem. A coluna vazia também avança a sequência de derrotas.
internal record TabelaSaque(int Vazio,int Comum,int Incomum,int Raro,int Epico,int Lendario)
{
    internal int[] Pesos=>[Vazio,Comum,Incomum,Raro,Epico,Lendario];
    internal int[] Simular(int seed,int amostra)
    {
        if(amostra is <1 or >1000000)throw new ArgumentOutOfRangeException(nameof(amostra));
        var r=new Random(seed);
        var contagem=new int[6];
        for(int i=0;i<amostra;i++)contagem[Faixa(r)]++;
        return contagem;
    }

    private int Faixa(Random r)
    {
        int n=r.Next(Vazio+Comum+Incomum+Raro+Epico+Lendario)-Vazio;
        if(n<0)return 0;
        if((n-=Comum)<0)return 1;
        if((n-=Incomum)<0)return 2;
        if((n-=Raro)<0)return 3;
        return n<Epico?4:5;
    }

    internal Exemplar? Sortear(Random r,int nivel,int regiao)
    {
        int faixa=Faixa(r);
        if(faixa==0)return null;
        var grau=(Raridade)(faixa-1);
        if(r.Next(2)==0)
        {
            var armas=Figuras.ModeloArma.Catalogo.ToArray();
            return Armas.Criar(armas[r.Next(armas.Length)].Chave,nivel,grau,0,r);
        }
        // Acessórios precisam de pelo menos um bônus. A proteção comum já tem defesa.
        var modelos=Armaduras.Catalogo().Where(m=>m.Defesa>0).ToArray();
        if(r.Next(2)==0)modelos=modelos.Where(m=>(int)m.Estilo==regiao).ToArray();
        var chave=grau!=Raridade.Comum && r.Next(3)==0?
            (r.Next(2)==0?"anel.trilha":"colar.aurora"):modelos[r.Next(modelos.Length)].Chave;
        BonusItem[] tipos=[BonusItem.Forca,BonusItem.Destreza,BonusItem.Inteligencia,BonusItem.Resistencia,BonusItem.Vitalidade];
        r.Shuffle(tipos.AsSpan());
        return new(Guid.NewGuid(),chave,nivel,grau,tipos.Take((int)grau).Select(t=>
            new Modificador(t,1+nivel/5)).ToArray(),LocalItem.Mochila);
    }
}

internal sealed class Saque
{
    private static readonly TabelaSaque[] Cascardos=[new(55,25,17,3,0,0),new(45,28,18,7,2,0),new(35,25,22,13,4,1)];
    private static readonly TabelaSaque[] Baus=[new(0,44,35,17,4,0),new(0,25,40,25,9,1),new(0,12,32,35,18,3)];
    internal static TabelaSaque Tabela(bool bau,int regiao)=>(bau?Baus:Cascardos)[Math.Clamp(regiao,1,3)-1];
    private readonly HashSet<int> abertos=[];
    private readonly List<Achado> pendentes=[];
    internal IReadOnlyList<Achado> Pendentes=>pendentes;
    private int derrotas;
    internal bool Aberto(int setor)=>abertos.Contains(setor);
    internal EstadoSaque Capturar()=>new(derrotas,abertos.Order().ToArray(),[..pendentes]);
    internal void Restaurar(EstadoSaque? e)
    {
        if(e==null)return;
        derrotas=e.Derrotas;
        abertos.UnionWith(e.Abertos);
        pendentes.AddRange(e.Pendentes);
    }
    internal static void Validar(EstadoSaque e,Exemplar[] itens)
    {
        const int total=Bandos.Setores*Bandos.Setores;
        if(e.Derrotas<0 || e.Abertos==null || e.Pendentes==null || e.Abertos.Any(i=>(uint)i>=total) ||
            e.Abertos.Distinct().Count()!=e.Abertos.Length)throw new InvalidDataException("Registro de saque inválido.");
        var ids=itens.Select(i=>i.Id).ToHashSet();
        foreach(var a in e.Pendentes)
        {
            if(a==null || a.Item is not {Local:LocalItem.Mochila,Celula:null} || !ids.Add(a.Item.Id) ||
                !(a.Ponto.X>=0 && a.Ponto.X<Bandos.Lado && a.Ponto.Y>=0 && a.Ponto.Y<Bandos.Lado &&
                a.Ponto.Z>=0 && a.Ponto.Z<Escalas.Altura+16))throw new InvalidDataException("Saque inválido.");
            Acervo.Validar([a.Item]);
        }
    }
    internal void Derrota(int seed,Cascardo h,int regiao)
    {
        var r=new Random(unchecked(seed*7919+h.Id*19349663+(++derrotas)*73856093));
        var p=h.Chefe?Armas.Criar(Figuras.ModeloArma.Seiva.Chave,h.Nivel,Raridade.Lendario,0,r):
            Tabela(false,regiao).Sortear(r,h.Nivel,regiao);
        if(p!=null)pendentes.Add(new(h.Posicao,p with {Celula=null}));
    }
    internal bool Abrir(int seed,Bau b)
    {
        if(!abertos.Add(b.Setor))return false;
        var r=new Random(unchecked(seed*19349663+b.Setor*73856093));
        int extra=Math.Clamp((b.Nivel-1)/2,0,9);
        var tabela=b.Especial?new TabelaSaque(0,0,0,80-extra,19+extra,1):Tabela(true,b.Regiao);
        var p=tabela.Sortear(r,b.Nivel,b.Regiao)!;
        pendentes.Add(new(b.Ponto,p with {Celula=null}));
        return true;
    }
    internal bool Recolher(Achado a,Inventario bolsa)
    {
        if(!pendentes.Contains(a) || !bolsa.GuardarSaque(a.Item))return false;
        return pendentes.Remove(a);
    }

    internal static Bau? Planejar(int seed,int setor,IFonteColunas terreno,Secoes mundo,Vector2 inicio)
    {
        int sx=setor%Bandos.Setores,sy=setor/Bandos.Setores;
        var r=new Random(unchecked(seed*104729+setor*7919));
        bool inicial=sx==(int)inicio.X/Escalas.Secao && sy==(int)inicio.Y/Escalas.Secao;
        if(!inicial && r.Next(100)>=30)return null;
        for(int i=0;i<48;i++)
        {
            int x=sx*Escalas.Secao+r.Next(2,Escalas.Secao-2),y=sy*Escalas.Secao+r.Next(2,Escalas.Secao-2);
            var c=terreno.Amostrar(x,y);
            int regiao=Bandos.Dificuldade(c.Superficie);
            if(regiao==0 || c.Agua>c.Topo || c.Topo<0)continue;
            var p=new Vector3(x+.5f,y+.5f,c.Topo+1);
            if(Brumelo.Livre(mundo,p) && Brumelo.Livre(mundo,p+Vector3.UnitX) &&
                Brumelo.Livre(mundo,p-Vector3.UnitX) && Brumelo.Livre(mundo,p+Vector3.UnitY) &&
                Brumelo.Livre(mundo,p-Vector3.UnitY))
                return new(setor,p,regiao,Progressao.NivelRegional(setor,inicio,regiao));
        }
        return null;
    }
}

internal sealed partial class Inventario
{
    internal bool GuardarSaque(Exemplar item)
    {
        int vaga=Enumerable.Range(0,Capacidade).Except(itens.Select(i=>i.Celula??-1)).FirstOrDefault(-1);
        if(vaga<0 || itens.Any(i=>i.Id==item.Id))return false;
        itens=[..itens,item with {Celula=vaga}];
        return true;
    }
}
