using Cubetuzas.Exploracao;

namespace Cubetuzas.Figuras;

// A chave persistente independe do nome de exibição e da ordem do arsenal.
internal sealed record ModeloArma(string Chave,string Nome,Classe Classe,int Estilo=0,bool Grande=false,Espada? Lamina=null)
{
    internal static readonly ModeloArma Seiva=new("machado.seiva","Seiva Ancestral",Classe.Guerreiro,2);
    internal static readonly ModeloArma[] Catalogo=[
        ..System.Array.ConvertAll(Espada.Catalogo,e=>new ModeloArma("espada."+e.Id,e.Titulo,Classe.Aventureiro,Lamina:e)),
        new("adaga.agulhas","Adagas · Agulhas",Classe.Ladino),
        new("adaga.espinhos","Adagas · Espinhos",Classe.Ladino,1),
        new("adaga.cristal","Adagas · Cristal",Classe.Ladino,2),
        new("machado.trilha","Machado · Trilha",Classe.Guerreiro),
        new("machado.corvo","Machado · Corvo",Classe.Guerreiro,1),
        new("machado.aurora","Machado · Aurora",Classe.Guerreiro,2),
        new("battleaxe.eclipse","Battleaxe · Eclipse",Classe.Guerreiro,0,true),
        new("battleaxe.presas","Battleaxe · Presas",Classe.Guerreiro,1,true),
        new("battleaxe.geada","Battleaxe · Geada",Classe.Guerreiro,2,true),
        new("escudo.torre","Escudo · Torre",Classe.Paladino),
        new("escudo.carvalho","Escudo · Carvalho",Classe.Paladino,1),
        new("escudo.sol","Escudo · Sol",Classe.Paladino,2),
        new("arco.freixo","Arco · Freixo",Classe.Patrulheiro),
        new("arco.brasa","Arco · Brasa",Classe.Patrulheiro,1),
        new("arco.mare","Arco · Maré",Classe.Patrulheiro,2),
        new("cajado.prisma","Cajado · Prisma",Classe.Mago),
        new("cajado.vulcao","Cajado · Vulcão",Classe.Mago,1),
        new("cajado.boreal","Cajado · Boreal",Classe.Mago,2)
    ];
    internal PerfilDisparo? Disparo=>Classe switch {
        Classe.Patrulheiro=>BalanceamentoCombate.Arco, Classe.Mago=>BalanceamentoCombate.Cajado,_=>null
    };
    internal bool Dupla=>Grande || Lamina?.Dupla==true;
    internal PerfilCombate Perfil=>BalanceamentoCombate.Obter(Equipamento.Inicial(Classe).Direita,Classe==Classe.Paladino,Dupla);
    internal void Vestir(Avatar a)=>Equipamento.Inicial(Classe).Vestir(a,Lamina,this);
    internal int Ponta=>Estilo switch {1=>17,2=>19,_=>18};
    // Pomo em -8. O topo das lâminas fica em Centro + Gume.
    internal const float UnidadeMachado=.43f;
    internal int Raio=>(Grande?14:7)+(Estilo==1?1:0);
    internal int Centro=>Grande?Estilo switch {0=>41,1=>46,_=>53}:15;
    internal int Gume=>(Grande?9:5)+(Estilo==1?1:0);
    internal float SeparacaoMaos=>Grande?(16+Estilo)*UnidadeMachado:0;
}
