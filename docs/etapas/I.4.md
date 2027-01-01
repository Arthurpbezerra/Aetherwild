# I.4 · Economia

52a–52f · Implementado na fase-i.4, aprovado pelo autor. [Roteiro](../../ROTEIRO-IA.md)

## Escopo

Definir moeda, preços, estoque, compra, venda e serviços. Integrar mochila e salvamento.

## Aceitação

Recusar operações sem saldo ou espaço. Conferir saldo, estoque e identidade do item após salvar, sem duplicação.

Aplicar a [direção artística](../DIRECAO-ARTISTICA.md#seres-voxel). Compilar e documentar. Deixar a avaliação visual e as medições com o autor conforme o [protocolo](../DESEMPENHO.md). Aguardar aprovação antes de avançar.

## Entrega

- 52a · Saldo inicial de 60 moedas, visível na mochila e no comércio.
- 52b · Preço de 12 + 4 por nível + 16 por grau de raridade, com adicional de 8 para armas e escudos. Venda pela metade.
- 52c · Estoque individual finito de carpinteiros, feirantes e ferreiros, sem reposição automática.
- 52d · Compra para célula livre e venda de peças desequipadas. Recompra no mesmo vendedor com atributos e ID preservados.
- 52e · Taverna oferece infusão de mana por 4 ou descanso completo por 8. Sem cobrança quando nada falta.
- 52f · Persistência na v16, gerador 7. Build limpo e TesteProgressao aprovado para saldo, lotação, compra e venda repetidas, recompra após gravação, migração e descanso. Teste visual pendente pelo F5.

Valores provisórios centralizados em jogo/Exploracao/Comercio.cs. A economia abrange equipamentos, sem negociação de recursos empilhados.
