# E.4 · Combos e armas das seis classes

**Blocos 4, 4.1 e 4.2 aprovados pelo autor.** [Guia F5 e F6](../../jogo/PROJETO.md#bloco-4) e [verificações técnicas](../DESEMPENHO.md#bloco-4). Bloco 5 e ajustes aprovados pelo autor em `fase-e.4`. Integrada em `a707e97`. Continuação em [E.5](E.5.md).

Entrada após [E.3](E.3.md). Consultar [roteiro](../../ROTEIRO-IA.md), [decisões](../DECISOES.md), [arquitetura](../ARQUITETURA.md) e [validação](../DESEMPENHO.md). Seguir os [blocos da fase E](../../ROTEIRO-IA.md#blocos-da-fase-e).

- **Bloco 4 (28a–28e)** · Combos, armas corpo a corpo e guarda. Comparar espada, adagas, machado e escudo. Parar após 28e.
- **[Bloco 4.1](#bloco-41)** · Arsenal, animações e ajustes por categoria.
- **[Bloco 4.2](#bloco-42)** · Mobilidade ao atacar e remodelagem dos Battleaxes.
- **Bloco 5 (28f–28i)** · Projéteis e integração das seis classes. Testar arco e cajado e conferir as 36 combinações no laboratório. Parar após 28i.

| Etapa | Trabalho | Aceitação |
|---|---|---|
| **28a** · Encadeamento de golpes | Aceitar cliques sucessivos em janelas de combinação e retornar ao início após uma pausa. | Validar entrada antecipada, válida, tardia e interrompida. Um comando aceito não dispara duas ações. Limpar comandos ao abrir interfaces. |
| **28b** · Espada do Aventureiro | Encadear dois cortes e uma estocada. | Conferir alternância, direção, alcance e recuperação de cada golpe. Interromper e reiniciar sem pular etapas. |
| **28c** · Adagas do Ladino | Alternar quatro golpes rápidos entre as duas mãos. | Conferir qual mão está ativa e impedir acerto duplicado da outra. Validar retorno à corrida. |
| **28d** · Machado do Guerreiro | Ensaiar dois golpes pesados com apoio das duas mãos e mobilidade reduzida. | Conferir contato de ambos os punhos no cabo, peso da preparação e recuperação sem alongar braços ou pernas. |
| **28e** · Escudo do Paladino | Combinar cortes com guarda no botão direito. | Testar defesa frontal e lateral, início e fim da guarda e troca para ataque. Rever a possível sobreposição de manga e punho da 24w nos seis modelos. |
| **4.1** · Arsenal | Seleção direta de modelos e perfis por categoria. | Comparar golpes, pegada, alcance e recuperação em [F5 e F6](../../jogo/PROJETO.md#bloco-41). |
| **4.2** · Movimento e armas pesadas | Separar passada e golpe, ampliar cabos e lâminas. | Conferir velocidade, continuidade, distância, pegada e fio no [guia](../../jogo/PROJETO.md#bloco-42). |
| **28f** · Projéteis | Compartilhar trajetória, origem, colisão e encerramento entre arco e magia. | Testar alvo, parede fina, distância máxima, saída da região e disparo perto de obstáculo. Evitar atravessar paredes entre quadros ou atingir o emissor. |
| **28g** · Arco do Patrulheiro | Animar flecha e corda ao puxar, manter e soltar. | Conferir alinhamento da flecha e da mira. Soltar dispara uma vez. Interrupção e natação não deixam flechas presas. |
| **28h** · Cajado do Mago | Originar o disparo mágico na gema seguindo a direção de mira. | Conferir origem na ponta, bloqueio próximo, impacto e retorno. Sem árvore de habilidades. |
| **28i** · Matriz de classes e aparências | Validar as seis armas nas seis aparências no laboratório e casos representativos no F5. | Conferir 36 combinações, proporções extremas, empunhaduras, locomoção, interrupção e retorno da água. Registrar diferenças e corrigir regressões. |

Usar a arma para definir o ataque básico. O equipamento inicial continua associado à classe. As sequências são a referência para o ensaio. Tempos, alcance, dano e tolerância de entrada dependem das medições. Especializações ficam na F.

Ao encerrar o bloco solicitado, registrar resultado, evidências, limites e pendências no [estado do projeto](../ESTADO-ATUAL.md). Ao concluir 28i, parar antes da [E.5](E.5.md).

## Bloco 4.1

O refinamento substitui os cortes das adagas por quatro estocadas e separa espadas e machados leves dos pesados. Guerreiro começa com machado de uma mão. O Battleaxe de duas lâminas é uma opção de treino. A seleção temporária permite testar qualquer conjunto com qualquer aparência.

Validar a prévia, a troca direta, o cancelamento, a restauração e a continuidade entre T e U. Comparar o fio dos machados, a mão ativa das adagas, o apoio das armas pesadas e a guarda do escudo. [Guia do autor](../../jogo/PROJETO.md#bloco-41). Parar antes da 28f.

## Bloco 4.2

Os seis perfis preservam a marcha ao atacar. A comparação no laboratório inclui locomoção com e sem golpes. Eclipse, Presas e Geada usam cabos longos, lâminas maiores e duas mãos mais afastadas. Confirmar visualmente transições, apoio no cabo, contato no alvo e recolhimento ao nadar. Preservar danos e deixar o balanceamento final para a progressão. Parar antes da 28f.

## Entrega 28f–28i

O arsenal tem 23 conjuntos. Três arcos e três cajados compartilham a trajetória por segmento. A animação do Patrulheiro move corda e flecha e a do Mago concentra a carga na gema. O esquerdo mantido carrega o arco até soltar e repete ataques das outras armas. Direito aproxima com o arco. F6 exibe um ciclo representativo com soltura programada. [Roteiro do autor](../../jogo/PROJETO.md#bloco-5) para aceitar a integração. [Ensaios isolados](../DESEMPENHO.md#bloco-5).
