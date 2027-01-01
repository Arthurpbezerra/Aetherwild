# I.3.1.1 · Legibilidade dos nomes

51i.1 · Implementado e aprovado na fase-i.3. [Roteiro](../../ROTEIRO-IA.md#blocos-da-fase-i)

## Escopo

Moradores e Nara usam placas escuras com cantos de 3 px, margens de 8 × 4 px, contorno de 2 px e seta inferior. O fundo usa rgba(12, 16, 20, 0.62). Primeiro nome branco e restante em #CBD5E1. Preservar a indicação de missão da Nara, as barras de inimigos e a identificação de pets.

| Distância em blocos | Fonte | Exibição |
|---|---:|---|
| Abaixo de 5 | 24 px | Nome completo |
| De 5 até antes de 10 | 20 px | Nome completo |
| De 10 até antes de 16 | 18 px | Primeiro nome |
| De 16 até antes de 22 | 16 px | Primeiro nome com desaparecimento gradual |
| A partir de 22 | — | Oculto |

## Aceitação

TesteProgressao verificou quatro tamanhos, alinhamento inteiro, distância mínima de 5 px, recusa de terceira placa sobreposta e limite da tela. Compilação sem avisos nem erros. Conferir no F5 a leitura em movimento, o foco e a associação da seta com a pessoa. Avaliação visual com o autor.
