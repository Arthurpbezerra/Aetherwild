# H.6 · Persistência e balanceamento

**Bloco 6 · Implementado e aprovado pelo autor.** Branch `fase-h.6`. [Roteiro](../../ROTEIRO-IA.md#blocos-da-fase-h) · [Validação](../DESEMPENHO.md#fase-h)

Validar o ciclo completo e preparar a expansão para novos temas.

## Escopo

- **48a** · Consolidar migrações e retomada de mundo, instância, mapa, salas, mecanismos, inimigos e recompensas. Tratar versão incompatível com saída segura.
- **48b** · Na derrota, retornar à entrada sem perda de equipamento. Diferenciar morte, saída voluntária e reinício explícito da instância.
- **48c** · Definir reaparecimento por tentativa. Permitir repetir o chefe após reinício confirmado, sem apagar PINs nem duplicar ou perder saque pendente.
- **48d** · Criar laboratório F6 isolado para seed, planta, conectividade, encontros, chefe e recompensa, sem escrita na partida real.
- **48e** · Comparar as seis classes e níveis regionais, ajustar dificuldade e saque. Usar 10 a 20 minutos como referência de duração e medir transições, memória e picos.
- **48f** · Revisar regressões do F5 e F6, registrar resultados e pendências e aguardar aprovação antes de encerrar a fase.

## Critérios de aceitação

Salvar e retomar em pontos críticos, morrer, sair, reentrar e reiniciar. Verificar que somente uma nova tentativa permite outra vitória premiada. Comparar com o laboratório e conferir que o save real permaneceu intacto.

Compilar o bloco, registrar as verificações técnicas e orientar o autor nos testes visuais. Aguardar aprovação antes de publicar ou avançar.

## Entrega 48a–48f

Save v14 e retomada na entrada, derrota sem reinício, confirmação no portal, resgate de pendências e laboratório isolado. [Roteiro F5 e F6](../../jogo/PROJETO.md#h6--tentativas). [Medições](../DESEMPENHO.md#h6--tentativas). Bloco aprovado. Acompanhar duração real, equilíbrio, pausas de entrada e estabilização da memória no F5.
