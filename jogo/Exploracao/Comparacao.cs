using System;
using System.Linq;
using Cubetuzas.Figuras;

namespace Cubetuzas.Exploracao;

// Ciclo básico contínuo contra alvo neutro. Sem habilidades, guarda ou projéteis extras.
internal record Comparacao(Atributos Ficha,Armas Perfil,float Normal,float Critico,float Ciclo,
    float Recebido,int Golpes,float Dps,string Bonus)
{
    internal static Comparacao Medir(Classe classe,int nivel,ModeloArma modelo,int nivelItem,
        Raridade grau,EstiloArmadura estilo,bool colar,int nivelAlvo,int seed)
    {
        var r=new Random(seed);
        var escudo=modelo.Classe==Classe.Paladino;
        var principal=Armas.Criar(escudo?"espada.A":modelo.Chave,nivelItem,grau,0,r);
        var apoio=escudo || modelo.Classe==Classe.Ladino?Armas.Criar(modelo.Chave,nivelItem,grau,1,r):null;
        var perfil=Armas.Calcular(principal,apoio);
        var kit=new Inventario();
        kit.ReceberArmaduras();
        foreach(var item in kit.Pecas.ToArray())
        {
            var m=Inventario.Modelo(item);
            if(m.Encaixe==LocalItem.Colar?colar:m.Estilo==estilo)
                if(kit.Mover(item.Id,m.Encaixe!.Value,null) is {Length:>0} erro)throw new InvalidOperationException(erro);
        }
        var a=kit.ComTraje(Atributos.Calcular(classe,nivel,default));
        var ritmo=perfil.Ritmo(a.Ritmo);
        float ciclo=modelo.Disparo is {} d?d.Ciclo/ritmo:modelo.Perfil.Calcular(AjusteGolpe.Padrao,ritmo,true).Duracao;
        float dano=(modelo.Disparo?.Dano??modelo.Perfil.Dano)*(modelo.Classe==Classe.Mago?a.Magico:a.Fisico);
        float normal=perfil.Resolver(dano,.5f,1).Dano,critico=perfil.Resolver(dano,.5f,0).Dano;
        float recebido=BalanceamentoCombate.DanoRegional(nivelAlvo)*a.DanoRecebido;
        var bonus=principal.Bonus.Concat(apoio?.Bonus??[]).GroupBy(b=>b.Tipo)
            .Select(g=>$"{g.Key} +{g.Sum(b=>b.Valor):0.#}");
        return new(a,perfil,normal,critico,ciclo,recebido,(int)MathF.Ceiling(a.VidaMaxima/recebido),
            (normal+(critico-normal)*perfil.Chance)/ciclo,string.Join(" · ",bonus));
    }
}
