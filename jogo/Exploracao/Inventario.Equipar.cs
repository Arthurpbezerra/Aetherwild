using System;
using System.Collections.Generic;
using System.Linq;
using Cubetuzas.Figuras;

namespace Cubetuzas.Exploracao;

internal sealed partial class Inventario
{
    internal const int Capacidade=56;
    internal Armas PerfilArmas {get;private set;}=Armas.Neutras;
    internal Inventario Prever(Exemplar candidato,LocalItem destino)
    {
        if(candidato.Local!=LocalItem.Mochila)return this;
        return SimularEquipamento(candidato,destino,out _);
    }

    internal Inventario SimularEquipamento(Exemplar candidato,LocalItem destino,out string erro)
    {
        var copia=new Inventario();
        copia.CarregarItens(itens);
        if(!itens.Any(i=>i.Id==candidato.Id) && !copia.GuardarSaque(candidato))
        {
            erro="Sem espaço na mochila.";
            return this;
        }
        erro=copia.Mover(candidato.Id,destino);
        return erro==""?copia:this;
    }

    internal bool MostruarioArmas {get;private set;}
    internal string ReceberArmas()
    {
        if(MostruarioArmas)return "Mostruário já recebido.";
        string[] chaves=["espada.A","espada.A","espada.A","espada.A","escudo.sol","battleaxe.geada",
            "adaga.cristal","adaga.cristal","arco.mare","cajado.boreal"];
        var vagas=Enumerable.Range(0,Capacidade).Except(itens.Select(i=>i.Celula??-1)).ToArray();
        if(vagas.Length<chaves.Length)return $"Libere {chaves.Length-vagas.Length} espaços.";
        var sorteio=new Random(3903);
        var novos=new List<Exemplar>(itens);
        for(int i=0;i<chaves.Length;i++)
            novos.Add(Armas.Criar(chaves[i],5,(Raridade)Math.Min(i+1,4),vagas[i],sorteio));
        CarregarItens(novos.ToArray());
        MostruarioArmas=true;
        return "";
    }

    internal bool KitRecebido {get;private set;}
    internal IReadOnlyList<Exemplar> Pecas=>itens;
    internal Exemplar? Em(LocalItem local)=>itens.FirstOrDefault(p=>p.Local==local);
    internal static ModeloItem Modelo(Exemplar i)=>ModeloItem.Buscar(i.Modelo);
    internal bool ReservaSegunda=>Em(LocalItem.Principal) is {} p && Modelo(p).DuasMaos;

    internal void Vestir(Avatar avatar)
    {
        avatar.TrocarTraje(Aparato);
        if(Equipado is {} kit)
        {
            var principal=Modelo(Em(LocalItem.Principal)!).Visual!;
            var visual=kit.Esquerda==ItemInicial.Escudo?Modelo(Em(LocalItem.Secundaria)!).Visual:principal;
            kit.Vestir(avatar,principal.Lamina,visual);
            return;
        }
        avatar.EspadaAtiva=null;
        avatar.ModeloTeste=null;
        avatar.Guarda=false;
        foreach(bool esquerda in new[]{false,true})
        {
            avatar.Desarmar(esquerda);
            avatar.PosarPunho(esquerda,null);
        }
    }

    internal string ReceberKit()
    {
        if(KitRecebido)return "Kit já recebido nesta partida.";
        string[] modelos=["espada.A","escudo.torre","espada.B","espada.C","adaga.agulhas","adaga.agulhas",
            "machado.trilha","battleaxe.eclipse","arco.freixo","cajado.prisma","anel.teste","anel.teste","anel.teste"];
        var vagas=Enumerable.Range(0,Capacidade).Except(itens.Select(i=>i.Celula??-1)).ToArray();
        if(vagas.Length<modelos.Length)return $"Libere {modelos.Length-vagas.Length} espaços para o kit.";
        var novos=new List<Exemplar>(itens);
        for(int i=0;i<modelos.Length;i++)
        {
            int valor=i-9;
            Modificador[] bonus=valor>0?[new(BonusItem.Forca,valor)]:[];
            novos.Add(new(Guid.NewGuid(),modelos[i],1,valor>0?Raridade.Incomum:Raridade.Comum,
                bonus,LocalItem.Mochila,vagas[i]));
        }
        CarregarItens(novos.ToArray());
        KitRecebido=true;
        return "";
    }

    internal bool Descartar(Guid id)
    {
        if(!itens.Any(i=>i.Id==id && i.Local==LocalItem.Mochila))return false;
        CarregarItens(itens.Where(i=>i.Id!=id).ToArray());
        return true;
    }

    // Planejar em cópia. A peça deslocada usa primeiro a vaga da que entrou.
    internal string Mover(Guid id,LocalItem destino,int? celula=null,bool aplicar=true)
    {
        var p=itens.FirstOrDefault(i=>i.Id==id);
        if(p==null || !Modelo(p).Permite(destino))return "Espaço incompatível.";
        var plano=itens.ToList();
        void Por(Exemplar item,LocalItem local,int? pos=null)
            =>plano[plano.FindIndex(i=>i.Id==item.Id)]=item with {Local=local,Celula=pos};
        var principal=Em(LocalItem.Principal);
        var outra=Em(LocalItem.Secundaria);
        bool par=Equipado?.Direita==ItemInicial.Adaga;
        if(destino==LocalItem.Mochila)
        {
            if(celula is <0 or >=Capacidade)return "Posição inválida.";
            var ocupante=celula.HasValue?itens.FirstOrDefault(i=>i.Celula==celula):null;
            if(ocupante!=null)
            {
                if(p.Local!=LocalItem.Mochila)return "Escolha uma vaga livre.";
                Por(ocupante,LocalItem.Mochila,p.Celula);
            }
            Por(p,destino,celula);
            if(p.Local==LocalItem.Principal && outra!=null)Por(outra,destino);
            if(p.Local==LocalItem.Secundaria && par)Por(principal!,destino);
        }
        else
        {
            if(p.Local!=LocalItem.Mochila)return "Retire a peça antes de mudar de espaço.";
            var modelo=Modelo(p);
            if(modelo.Categoria==null)
            {
                if(Em(destino) is {} anel)Por(anel,LocalItem.Mochila,p.Celula);
            }
            else if(modelo.Categoria==ItemInicial.Escudo)
            {
                if(principal==null || Modelo(principal).Categoria!=ItemInicial.Espada || ReservaSegunda)
                    return "Equipe primeiro uma espada de uma mão.";
                if(outra!=null)Por(outra,LocalItem.Mochila,p.Celula);
            }
            else
            {
                if(principal!=null)Por(principal,LocalItem.Mochila,p.Celula);
                if(outra!=null && (par || modelo.DuasMaos || modelo.Categoria!=ItemInicial.Espada))
                    Por(outra,LocalItem.Mochila);
                if(modelo.Categoria==ItemInicial.Adaga)
                {
                    var dupla=itens.Where(i=>i.Id!=id && i.Modelo==p.Modelo).OrderByDescending(i=>i.Raridade==p.Raridade).FirstOrDefault();
                    if(dupla==null)return "É preciso um par do mesmo modelo.";
                    Por(dupla,destino==LocalItem.Principal?LocalItem.Secundaria:LocalItem.Principal);
                }
            }
            Por(p,destino);
        }
        for(int i=0;i<plano.Count;i++)
        {
            if(plano[i].Local!=LocalItem.Mochila || plano[i].Celula!=null)continue;
            int vaga=Enumerable.Range(0,Capacidade).FirstOrDefault(n=>!plano.Any(x=>x.Celula==n),-1);
            if(vaga<0)return "Mochila cheia. Libere espaço antes da troca.";
            plano[i]=plano[i] with {Celula=vaga};
        }
        if(aplicar)CarregarItens(plano.ToArray());
        return "";
    }
}
