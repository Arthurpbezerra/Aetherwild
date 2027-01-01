using System;
using System.Linq;
using Cubetuzas.Figuras;

namespace Cubetuzas.Exploracao;

internal enum Lenda { Nenhuma, Gume, Abalo, Folego, Flecha, Prisma, Guarda, Seiva }
internal readonly record struct AcertoArma(float Dano,bool Critico,Lenda Efeito);

// Percentuais de ritmo e crítico são armazenados em pontos percentuais no exemplar.
internal readonly record struct Armas(float Potencia,float Velocidade,float Chance,float Multiplicador,
    Lenda Lenda,bool Guarda)
{
    internal static readonly Armas Neutras=new(1,1,0,1.5f,Lenda.Nenhuma,false);
    internal const float Dispersao=.08f;
    internal static Lenda Efeito(Exemplar? p)=>p?.Raridade!=Raridade.Lendario?Lenda.Nenhuma:
        p.Modelo==ModeloArma.Seiva.Chave?Lenda.Seiva:ModeloItem.Buscar(p.Modelo).Categoria switch {
            ItemInicial.Espada=>Lenda.Gume,ItemInicial.Machado=>Lenda.Abalo,
            ItemInicial.Adaga=>Lenda.Folego,ItemInicial.Arco=>Lenda.Flecha,
            ItemInicial.Cajado=>Lenda.Prisma,ItemInicial.Escudo=>Lenda.Guarda,_=>Lenda.Nenhuma};
    internal static string Descricao(Lenda efeito)=>efeito switch {
        Lenda.Seiva=>"Seiva ancestral · acertos básicos em inimigos curam 2 de vida",
        Lenda.Gume=>"Gume solar · crítico básico causa +25% de dano",
        Lenda.Abalo=>"Abalo · crítico básico gera onda de 35% em 2,5 blocos",
        Lenda.Folego=>"Fôlego · derrota com estocada básica restaura 15 de stamina",
        Lenda.Flecha=>"Flecha gêmea · carga plena dispara outra flecha a 45%",
        Lenda.Prisma=>"Prisma · disparo básico lança dois fragmentos a 25%",
        Lenda.Guarda=>"Guarda arcana · bloqueio frontal restaura 6 de mana",
        _=>""};

    internal static Exemplar Criar(string chave,int nivel,Raridade raridade,int vaga,Random sorteio)
    {
        var m=ModeloItem.Buscar(chave);
        if(m.Categoria==null || !Enum.IsDefined(raridade) || nivel is <1 or >Progressao.Limite)
            throw new ArgumentException("Arma, nível ou raridade inválidos.");
        BonusItem[] candidatos=[m.Categoria==ItemInicial.Cajado?BonusItem.Inteligencia:BonusItem.Forca,
            BonusItem.Destreza,BonusItem.Ritmo,BonusItem.Critico,BonusItem.DanoCritico];
        sorteio.Shuffle(candidatos.AsSpan());
        var bonus=candidatos.Take((int)raridade).Select(tipo=>new Modificador(tipo,
            (sorteio.Next(2,5)+nivel/5)*(tipo==BonusItem.DanoCritico?3:1))).ToArray();
        return new(Guid.NewGuid(),chave,nivel,raridade,bonus,LocalItem.Mochila,vaga);
    }

    internal static Armas Calcular(Exemplar? principal,Exemplar? apoio)
    {
        if(principal==null)return Neutras;
        var modelo=ModeloItem.Buscar(principal.Modelo);
        if(apoio!=null && ModeloItem.Buscar(apoio.Modelo).Categoria!=ItemInicial.Escudo &&
            modelo.Categoria!=ItemInicial.Adaga)apoio=null;
        float Soma(BonusItem tipo)
        {
            float a=0,b=0;
            foreach(var mod in principal.Bonus)if(mod.Tipo==tipo)a+=mod.Valor;
            if(apoio!=null)foreach(var mod in apoio.Bonus)if(mod.Tipo==tipo)b+=mod.Valor;
            // Um bônus único vale integralmente. O menor repetido soma metade, em qualquer mão.
            return Math.Min(Math.Max(a,b)+.5f*Math.Min(a,b),100);
        }
        float nivel=principal.Nivel;
        if(modelo.Categoria==ItemInicial.Adaga && apoio!=null)nivel=(nivel+apoio.Nivel)/2;
        var efeito=Efeito(principal);
        if(Efeito(apoio)==Lenda.Folego)efeito=Lenda.Folego;
        float criticoBase=modelo.Categoria==ItemInicial.Adaga?.15f:.05f;
        float modeloBase=1+.035f*(modelo.Visual?.Estilo??0);
        if(modelo.Visual?.Lamina is {} espada)modeloBase=1+.003f*(espada.Comprimento-(espada.Dupla?106:78));
        float ofensivo=Soma(modelo.Categoria==ItemInicial.Cajado?BonusItem.Inteligencia:BonusItem.Forca);
        float escala=1+.045f*(Math.Min(nivel,10)-1)+.03f*Math.Max(0,nivel-10);
        return new(modeloBase*escala*(1+.02f*ofensivo),
            1+.01f*(Soma(BonusItem.Ritmo)+Soma(BonusItem.Destreza)),
            Math.Min(.65f,criticoBase+.01f*Soma(BonusItem.Critico)),1.5f+.01f*Soma(BonusItem.DanoCritico),
            efeito,Efeito(apoio)==Lenda.Guarda);
    }

    internal float Ritmo(float baseAtual)=>Math.Clamp(baseAtual*Velocidade,.5f,3);
    internal AcertoArma Resolver(float dano,float variacao,float rolagem,bool basico=true)
    {
        bool critico=rolagem<Chance;
        float valor=dano*Potencia*(1+Dispersao*(2*Math.Clamp(variacao,0,1)-1))*(critico?Multiplicador:1);
        var efeito=basico?Lenda:Lenda.Nenhuma;
        if(critico && efeito==Lenda.Gume)valor*=1.25f;
        return new(valor,critico,efeito);
    }

    // Regra provisória de testes. Só o repertório acompanha a arma, nunca a ficha.
    internal const bool AventureiroVersatil=true;
    internal static Classe? ClasseDe(Classe? escolhida,ItemInicial? arma,bool escudo)
    {
        if(escolhida!=null && !(AventureiroVersatil && escolhida==Classe.Aventureiro))return escolhida;
        return arma switch {
        ItemInicial.Espada=>escudo?Classe.Paladino:Classe.Aventureiro,
        ItemInicial.Adaga=>Classe.Ladino,ItemInicial.Machado=>Classe.Guerreiro,
        ItemInicial.Arco=>Classe.Patrulheiro,ItemInicial.Cajado=>Classe.Mago,_=>null};
    }
}
