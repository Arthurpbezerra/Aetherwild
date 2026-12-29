# E.3 · Esquiva e mobilidade

**27a–27e aprovadas na fase-e.3.** [Verificações técnicas](../DESEMPENHO.md#bloco-3) passaram. [Comparação pelo F5 e F6](../../jogo/PROJETO.md#teste-de-esquiva) aprovada com os ajustes de movimentação. Rolamento como padrão, dash e proteção opcionais para o ensaio. Sem decisão definitiva sobre a preferência.

Entrada após [E.2](E.2.md). Consultar [roteiro](../../ROTEIRO-IA.md), [decisões](../DECISOES.md), [arquitetura](../ARQUITETURA.md) e [validação](../DESEMPENHO.md). Seguir os [blocos da fase E](../../ROTEIRO-IA.md#blocos-da-fase-e).

- **Bloco 3 (27a–27e)** · Esquiva e mobilidade. Comparar rolamento e dash contra o mesmo ataque e avaliar a recuperação. Parar após 27e.

| Etapa | Trabalho | Aceitação |
|---|---|---|
| **27a** · Laboratório de esquiva | Comparar deslocamento, pose e recuperação no F6 com a preparação do inimigo como referência. | Inspecionar início, deslocamento e saída em câmera lenta. Medir duração, distância e pico de velocidade sem alterar o salto. |
| **27b** · Rolamento direcional | Usar Q em terra para rolar na direção escolhida. Separar deslocamento físico e giro visual. | Testar parado, andando, correndo e em diagonal. Documentar direção sem entrada. Recuperar câmera e passada sem impulso residual. |
| **27c** · Comparação com dash | Comparar rolamento e dash em condições iguais no laboratório e em encontro controlado. | Registrar distância, tempo de reação, legibilidade e controle na saída. Manter rolamento como opção geral. O ensaio não concede dash permanente a uma classe. |
| **27d** · Interrupções e invulnerabilidade | Experimentar quando a esquiva pode interromper um ataque e se precisa de proteção temporária. | Testar antes, dentro e depois da janela, inclusive comandos repetidos. Registrar recarga e prioridades escolhidas. Evitar imunidade contínua e dano duplicado. |
| **27e** · Regressão de esquiva | Integrar o comportamento escolhido ao F5. | Testar quinas, paredes finas, rampas, degraus, queda, margem e água profunda. Sem atravessar sólidos, teletransportar o pet, travar câmera ou manter arma na mão ao nadar. |

Como pontos de partida, comparar 4 blocos em 0,45 s para o rolamento e 3,5 em 0,18 s para o dash. Testar primeiro sem invulnerabilidade. A média de velocidade não garante segurança no pico de um subpasso. Sem stamina nesta fase.

Ao encerrar o bloco solicitado, registrar resultado, evidências, limites e pendências no [estado do projeto](../ESTADO-ATUAL.md). Ao concluir 27e, parar antes da [E.4](E.4.md).
