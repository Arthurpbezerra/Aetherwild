# E.4 · Combos e armas das seis classes

**Planejamento aprovado. Implementação não iniciada.** Dar identidade a cada arma mantendo aparência e classe independentes.

Entrada após [E.3](E.3.md). Consultar [roteiro](../../ROTEIRO-IA.md), [decisões](../DECISOES.md), [arquitetura](../ARQUITETURA.md) e [validação](../DESEMPENHO.md). Seguir os [blocos da fase E](../../ROTEIRO-IA.md#blocos-da-fase-e).

- **Bloco 4 (28a–28e)** · Combos, armas corpo a corpo e guarda. Comparar espada, adagas, machado e escudo. Parar após 28e.
- **Bloco 5 (28f–28i)** · Projéteis e integração das seis classes. Testar arco e cajado e conferir as 36 combinações no laboratório. Parar após 28i.

| Etapa | Trabalho | Aceitação |
|---|---|---|
| **28a** · Encadeamento de golpes | Aceitar cliques sucessivos em janelas de combinação e retornar ao início após uma pausa. | Validar entrada antecipada, válida, tardia e interrompida. Um comando aceito não dispara duas ações. Limpar comandos ao abrir interfaces. |
| **28b** · Espada do Aventureiro | Encadear dois cortes e uma estocada. | Conferir alternância, direção, alcance e recuperação de cada golpe. Interromper e reiniciar sem pular etapas. |
| **28c** · Adagas do Ladino | Alternar quatro golpes rápidos entre as duas mãos. | Conferir qual mão está ativa e impedir acerto duplicado da outra. Validar retorno à corrida. |
| **28d** · Machado do Guerreiro | Ensaiar dois golpes pesados com apoio das duas mãos e mobilidade reduzida. | Conferir contato de ambos os punhos no cabo, peso da preparação e recuperação sem alongar braços ou pernas. |
| **28e** · Escudo do Paladino | Combinar cortes com guarda no botão direito. | Testar defesa frontal e lateral, início e fim da guarda e troca para ataque. Rever a possível sobreposição de manga e punho da 24w nos seis modelos. |
| **28f** · Projéteis | Compartilhar trajetória, origem, colisão e encerramento entre arco e magia. | Testar alvo, parede fina, distância máxima, saída da região e disparo perto de obstáculo. Evitar atravessar paredes entre quadros ou atingir o emissor. |
| **28g** · Arco do Patrulheiro | Animar flecha e corda ao puxar, manter e soltar. | Conferir alinhamento da flecha e da mira. Soltar dispara uma vez. Interrupção e natação não deixam flechas presas. |
| **28h** · Cajado do Mago | Originar o disparo mágico na gema seguindo a direção de mira. | Conferir origem na ponta, bloqueio próximo, impacto e retorno. Sem árvore de habilidades. |
| **28i** · Matriz de classes e aparências | Validar as seis armas nas seis aparências no laboratório e casos representativos no F5. | Conferir 36 combinações, proporções extremas, empunhaduras, locomoção, interrupção e retorno da água. Registrar diferenças e corrigir regressões. |

Usar a arma para definir o ataque básico. O equipamento inicial continua associado à classe. As sequências são a referência para o ensaio. Tempos, alcance, dano e tolerância de entrada dependem das medições. Especializações ficam na F.

Ao encerrar o bloco solicitado, registrar resultado, evidências, limites e pendências no [estado do projeto](../ESTADO-ATUAL.md). Ao concluir 28i, parar antes da [E.5](E.5.md).
