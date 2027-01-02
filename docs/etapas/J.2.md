# J.2 · Mundos e sementes

56a–56f · Planejamento aprovado. Implementação pendente. [Roteiro](../../ROTEIRO-IA.md#blocos-da-fase-j)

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
