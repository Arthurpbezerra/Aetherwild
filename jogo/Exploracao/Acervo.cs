using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Cubetuzas.Figuras;

namespace Cubetuzas.Exploracao;

internal enum LocalItem { Mochila,Principal,Secundaria,Capacete,Peitoral,Luvas,Calcas,Botas,Anel1,Anel2,Colar }
internal enum Raridade { Comum,Incomum,Raro,Epico,Lendario }
internal enum BonusItem { Vitalidade,Forca,Destreza,Inteligencia,Resistencia,Ritmo,Critico,DanoCritico }
internal readonly record struct Modificador(BonusItem Tipo,float Valor);
internal sealed record Exemplar(Guid Id,string Modelo,int Nivel,Raridade Raridade,Modificador[] Bonus,LocalItem Local,int? Celula=null);

internal sealed record ModeloItem(string Chave,string Nome,ModeloArma? Visual,ItemInicial? Categoria,bool DuasMaos,
    LocalItem? Encaixe=null,EstiloArmadura Estilo=EstiloArmadura.Nenhum,int Defesa=0)
{
    internal bool Anel=>Categoria==null && Encaixe==null;
    internal string Descricao=>Categoria switch {
        null=>Anel?"Acessório para um dos dois dedos.":Encaixe==LocalItem.Colar?"Amuleto de resistência.":$"Proteção +{Defesa}",
        ItemInicial.Adaga=>"Adaga para estocadas alternadas em par.",
        ItemInicial.Escudo=>"Escudo de proteção frontal para a mão secundária.",
        ItemInicial.Arco=>"Arco de disparo carregado.",
        ItemInicial.Cajado=>"Cajado de disparos mágicos.",
        ItemInicial.Machado=>DuasMaos?"Machado pesado de varredura.":"Machado de cortes descendentes.",
        _=>DuasMaos?"Espada longa de varredura.":"Espada de cortes diagonais."
    };
    internal bool Permite(LocalItem local)=>local switch {
        LocalItem.Mochila=>true,
        LocalItem.Anel1 or LocalItem.Anel2=>Anel,
        LocalItem.Principal=>Categoria!=null && Categoria!=ItemInicial.Escudo,
        LocalItem.Secundaria=>Categoria is ItemInicial.Adaga or ItemInicial.Escudo,
        _=>local==Encaixe
    };

    private static ModeloItem Definir(ModeloArma visual)
    {
        var tipo=visual.Classe==Classe.Paladino?ItemInicial.Escudo:Equipamento.Inicial(visual.Classe).Direita;
        return new(visual.Chave,visual.Nome,visual,tipo,visual.Dupla || tipo==ItemInicial.Arco);
    }
    private static readonly Dictionary<string,ModeloItem> Catalogo=
        ModeloArma.Catalogo.Append(ModeloArma.Seiva).Select(Definir).Concat(Armaduras.Catalogo()).Append(new ModeloItem("anel.trilha","Anel da trilha",null,null,false)).Append(new ModeloItem("anel.teste","Anel de treino",null,null,false)).ToDictionary(m=>m.Chave,StringComparer.Ordinal);

    internal static ModeloItem Buscar(string chave)=>chave!=null && Catalogo.TryGetValue(chave,out var m)
        ?m:throw new InvalidDataException("Modelo de equipamento desconhecido.");
    internal static string Inicial(ItemInicial tipo)=>tipo switch {
        ItemInicial.Espada=>"espada.A",ItemInicial.Adaga=>"adaga.agulhas",
        ItemInicial.Escudo=>"escudo.torre",ItemInicial.Machado=>"machado.trilha",
        ItemInicial.Arco=>"arco.freixo",ItemInicial.Cajado=>"cajado.prisma",
        _=>throw new InvalidDataException("Equipamento inicial desconhecido.")
    };
}

// Uma posição por exemplar. A reserva da segunda mão é derivada do modelo.
internal static class Acervo
{
    internal static Exemplar[] Inicial(Equipamento? conjunto,Guid? legado=null)
    {
        if(conjunto is not {} e)return [];
        Exemplar Criar(ItemInicial tipo,LocalItem local)
        {
            Guid id=Guid.NewGuid();
            if(legado is {} partida)
            {
                // Reabrir o mesmo save antigo antes da primeira gravação conserva os IDs.
                var bytes=partida.ToByteArray();
                bytes[0]^=local==LocalItem.Principal?(byte)1:(byte)2;
                id=new Guid(bytes);
                if(id==Guid.Empty)id=partida;
            }
            return new(id,ModeloItem.Inicial(tipo),1,Raridade.Comum,[],local);
        }
        var principal=Criar(e.Direita,LocalItem.Principal);
        return e.Esquerda is {} segunda?[principal,Criar(segunda,LocalItem.Secundaria)]:[principal];
    }

    internal static Equipamento? Validar(Exemplar[] itens,bool exigirCelulas=false)
    {
        var ids=new HashSet<Guid>();
        var ocupados=new HashSet<LocalItem>();
        var grade=new HashSet<int>();
        ModeloItem? principal=null,secundaria=null;
        foreach(var item in itens)
        {
            if(item==null || item.Id==Guid.Empty || !ids.Add(item.Id))
                throw new InvalidDataException("Identidade de equipamento inválida ou repetida.");
            var m=ModeloItem.Buscar(item.Modelo);
            if(item.Nivel is <1 or >Progressao.Limite || !Enum.IsDefined(item.Raridade) ||
               item.Bonus==null || item.Bonus.Length!=(int)item.Raridade ||
               item.Bonus.Any(b=>!Enum.IsDefined(b.Tipo) || !float.IsFinite(b.Valor) || b.Valor<=0))
                throw new InvalidDataException("Nível, raridade ou bônus inválido.");
            if(m.Categoria==null && item.Bonus.Any(b=>b.Tipo>BonusItem.Resistencia ||
                b.Valor>100 || b.Valor!=MathF.Truncate(b.Valor)))
                throw new InvalidDataException("Bônus de traje inválido.");
            if(!m.Permite(item.Local))
                throw new InvalidDataException("Equipamento incompatível com o espaço.");
            if(item.Local==LocalItem.Mochila)
            {
                if(item.Celula is int p ? (uint)p>=Inventario.Capacidade || !grade.Add(p) : exigirCelulas)
                    throw new InvalidDataException("Posição da mochila inválida ou repetida.");
                continue;
            }
            if(item.Celula!=null || !ocupados.Add(item.Local))
                throw new InvalidDataException("Espaço de equipamento repetido.");
            if(m.Categoria==null)continue;
            if(item.Local==LocalItem.Principal && principal==null)principal=m;
            else if(item.Local==LocalItem.Secundaria && secundaria==null)secundaria=m;
            else throw new InvalidDataException("Mão ocupada mais de uma vez.");
        }
        if(principal?.DuasMaos==true && secundaria!=null ||
           (principal?.Categoria==ItemInicial.Adaga)!=(secundaria?.Categoria==ItemInicial.Adaga) ||
           secundaria?.Categoria==ItemInicial.Escudo && principal?.Categoria!=ItemInicial.Espada)
            throw new InvalidDataException("Combinação de mãos inválida.");
        return principal==null?null:new Equipamento(principal.Categoria!.Value,secundaria?.Categoria);
    }
}
