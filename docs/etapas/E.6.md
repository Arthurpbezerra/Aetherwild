# E.6 · Integração e validação

**Planejamento aprovado. Implementação não iniciada.** Consolidar o combate no mundo procedural e medir o custo antes da progressão.

Entrada após [E.5](E.5.md). Consultar [roteiro](../../ROTEIRO-IA.md), [decisões](../DECISOES.md), [arquitetura](../ARQUITETURA.md) e [validação](../DESEMPENHO.md). Seguir os [blocos da fase E](../../ROTEIRO-IA.md#blocos-da-fase-e).

- **Bloco 7 (30a–30f)** · Mundo, desempenho e validação final. Enfrentar grupos, reabrir partidas e revisar métricas e pendências antes da F. Parar após 30f.

| Etapa | Trabalho | Aceitação |
|---|---|---|
| **30a** · Inimigos por bioma | Distribuir encontros conforme semente, bioma, relevo e áreas seguras. | Repetir sementes, sair e voltar à região. Conferir pontos válidos, proteção do início e da vila e ausência de duplicação. |
| **30b** · Múltiplos inimigos | Coordenar alvos, perseguições e ataques simultâneos. | Testar grupos, linha de visão, obstáculos e troca de alvo. Cada golpe simples atinge cada alvo elegível no máximo uma vez. |
| **30c** · Compatibilidade de partidas | Consolidar testes de leitura, migração e regravação de partidas anteriores e atuais. | Reabrir cópias da D.4 e da E. Conferir progresso, inventário, posição, pet e vida. Rejeitar dados inválidos sem sobrescrever. Preferências gráficas permanecem separadas. |
| **30d** · Desempenho | Comparar a mesma rota sem combate, com um inimigo e com grupo e efeitos. | Registrar número de atores, tempos de quadro, memória e picos. Investigar a pendência da 24v separadamente. Repetir apenas anomalias e comparar antes e depois. |
| **30e** · Controles e balanceamento | Revisar mira, esquiva, ritmos, alcances, recuperação e ações secundárias por arma. | Comparar as seis classes no mesmo encontro. Conferir atalhos, interfaces e câmera. Registrar parâmetros escolhidos e decisões adiadas. |
| **30f** · Validação final | Revisar o ciclo de exploração, encontro, ataque, defesa, derrota e retorno ao mundo. | Validar F5, laboratório F6, pet, inventário, mapa, água e partida reaberta. Registrar métricas e pendências, solicitar aprovação e parar antes da F. |

Usar cópias isoladas das partidas e manter comparáveis semente, rota, perfil e resolução. A triagem curta não substitui uma investigação direcionada quando um pico se repetir.

Ao encerrar o bloco solicitado, registrar resultado, evidências, limites e pendências no [estado do projeto](../ESTADO-ATUAL.md). Ao concluir 30f, parar antes da fase F.
