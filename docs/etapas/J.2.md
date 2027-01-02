# J.2 · Mundos e sementes

56a–56f · Implementada na fase-j.2. Avaliação visual com o autor. [Roteiro](../../ROTEIRO-IA.md#blocos-da-fase-j)

## Escopo

- 56a · Listar mundos e permitir entrar com um personagem existente ou voltar à seleção.
- 56b · Sortear uma semente inteira editável e validar a entrada manual, distinguindo zero de campo vazio.
- 56c · Exibir e permitir copiar semente e versão do gerador. Identificar separadamente cada mundo criado.
- 56d · Gerar a geografia reproduzível e validar ponto inicial seguro e acesso à vila, sem substituir silenciosamente uma seed inválida.
- 56e · Guardar posição, exploração, PINs, baús, lojas, missões e ruínas por personagem e mundo. Restaurar o último par ao continuar.
- 56f · Conferir viagens de ida e volta e impedir duplicação do inventário ou do kit inicial durante a troca.

## Aceitação

Recriar a seed 42 com a mesma versão e comparar vilas e ruínas. Viajar para outra seed e voltar com o mesmo personagem. Conferir também dois personagens no mesmo mundo.

Compilar e conferir a lógica do bloco. Deixar testes visuais e medições com o autor conforme o [protocolo](../DESEMPENHO.md). Registrar pendências e aguardar aprovação.

## Verificação

Compilação sem erros ou avisos. TesteProgressao verificou zero e entradas inválidas, repetição da vila e das ruínas da seed 42, retorno com PIN, banca de loja, baú, ruína e equipamento, além de dois perfis no mesmo mundo. Fluxo sem janela em pasta isolada passou por Nova partida, criação na seed 42, Salvar e sair e viagem à seed 0. [Roteiro visual](../../jogo/PROJETO.md#j2--mundos).
