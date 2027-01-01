# H.7.7 · Balanceamento, regressões e desempenho

48y–48aa · Implementada na fase-h.7. Aprovada com ajustes. [Roteiro](../../ROTEIRO-IA.md#blocos-da-fase-h7)

## Escopo

Ajustar pressão por nível e grupo. Revisar LOD, custo das malhas e transições da instância ampliada.

## Aceitação

Comparar seis classes nos níveis 1, 10 e 20 por amostragem. Registrar tempo, acertos sofridos, esquivas, memória e picos frente à H.6. Conferir salvamento, resgate e recompensas sem duplicação.

Aplicar a [direção artística](../DIRECAO-ARTISTICA.md#seres-voxel). Compilar e documentar. Avaliação visual com o autor conforme o [protocolo](../DESEMPENHO.md).

## Entrega

- 48y · Recuperação dos vigias até 12% menor do nível 1 ao 20. Cada outro vigia vivo em até 12 blocos acrescenta 80 ms entre preparos, limitado a 160 ms extras. Preservados os sinais de ataque e os combos do chefe.
- 48z · Até quatro tarefas geram as malhas numéricas das seções da ruína antes da montagem em ordem na thread principal. Vigias além de 72 blocos aguardam para criar o modelo ou ficam ocultos, sem atualizar a pose. IA, saque e colisão continuam ativos.
- 48aa · Build limpo, TesteProgressao, cena principal isolada (--validar-44) e LaboratorioRuinas (--validar-48) aprovados. Conferidos save v14, resgate, vitória, nova tentativa e proteção contra recompensa duplicada. [Medições e limites](../DESEMPENHO.md#h77).
- Ajuste solicitado de teleporte aéreo com proteção do primeiro pouso. [Teste manual](../../jogo/PROJETO.md#h77).
