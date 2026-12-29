# E.6 · Integração e validação

**Bloco 7 aprovado pelo autor. Métricas F7 e investigação da 24v em aberto.** Consolidar o combate no mundo procedural e medir o custo antes da progressão.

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

## Entrega em fase-e.6

- **30a** · Até três Cascardos por setor, derivados da semente e da superfície do bioma. A posição exige solo contínuo, espaço livre e afastamento do início e da praça. U e F7 criam encontros explícitos na vila.
- **30b** · Preparações separadas por pelo menos 0,36 s, perseguição com visibilidade, separação física e acerto por alvo. Uma flecha ou magia termina no primeiro contato. A mira assistida de curto alcance procura o alvo vivo visível mais próximo. O HUD identifica o vivo mais próximo.
- **30c** · Formatos 1 e 2 migram para 3 ao salvar, com backup. Persistem as vidas dos grupos alterados. O gerador permanece na versão 3.
- **30d** · [Ensaios e limites](../DESEMPENHO.md#bloco-7). F7 mede o mesmo ponto com zero, um e três adversários. A rota de streaming da 24v permanece separada.
- **30e** · Mantidos os perfis de dano, recuperação, alcance, controle e esquiva. Ataque contínuo para corpo a corpo e cajado, carga manual e zoom para arco, guarda para escudo. Nenhum ajuste definitivo de dificuldade.
- **30f** · [Guia de aceitação](../../jogo/PROJETO.md#bloco-7). Aprovado pelo autor. F não iniciada.
