using Cubetuzas.Exploracao;

namespace Cubetuzas.Figuras;

// Aparência de ensaio, fora do contrato de salvamento de Equipamento.
internal sealed record ModeloArma(string Nome,Classe Classe,int Estilo=0,bool Grande=false,Espada? Lamina=null)
{
    internal static readonly ModeloArma[] Catalogo=[
        ..System.Array.ConvertAll(Espada.Catalogo,e=>new ModeloArma(e.Titulo,Classe.Aventureiro,Lamina:e)),
        new("Adagas · Agulhas",Classe.Ladino),
        new("Adagas · Espinhos",Classe.Ladino,1),
        new("Adagas · Cristal",Classe.Ladino,2),
        new("Machado · Trilha",Classe.Guerreiro),
        new("Machado · Corvo",Classe.Guerreiro,1),
        new("Machado · Aurora",Classe.Guerreiro,2),
        new("Battleaxe · Eclipse",Classe.Guerreiro,0,true),
        new("Battleaxe · Presas",Classe.Guerreiro,1,true),
        new("Battleaxe · Geada",Classe.Guerreiro,2,true),
        new("Escudo · Torre",Classe.Paladino),
        new("Escudo · Carvalho",Classe.Paladino,1),
        new("Escudo · Sol",Classe.Paladino,2),
        new("Arco · Freixo",Classe.Patrulheiro),
        new("Arco · Brasa",Classe.Patrulheiro,1),
        new("Arco · Maré",Classe.Patrulheiro,2),
        new("Cajado · Prisma",Classe.Mago),
        new("Cajado · Vulcão",Classe.Mago,1),
        new("Cajado · Boreal",Classe.Mago,2)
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
