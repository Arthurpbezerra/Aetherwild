# H.3 · Inimigos e navegação

**Bloco 3 · 45a–45f e ajustes 3.1–3.2 aprovados.** Branch `fase-h.3`. [Roteiro](../../ROTEIRO-IA.md#blocos-da-fase-h) · [Validação](../DESEMPENHO.md#fase-h)

Diversificar os encontros em salas e corredores.

## Escopo

- **45a** · Criar Sentinela de combate próximo e Bastião defensivo, com silhuetas e preparações distintas.
- **45b** · Criar Arqueiro que mantém distância e Conjurador com área de impacto anunciada.
- **45c** · Criar Espreitador com investida legível e janela de recuperação.
- **45d** · Integrar patrulha, percepção, perseguição e retorno ao território com navegação por portas e desníveis.
- **45e** · Coordenar grupos para evitar bloqueio de passagem e ataques simultâneos inevitáveis. Respeitar paredes, portas fechadas e proteção do pet.
- **45f** · Vincular grupos à sala e ao nível regional. Integrar vida, nomes, dano, XP e tabelas de saque sem duplicar recompensas ao reentrar.

## Critérios de aceitação

Atrair o grupo por um corredor e quebrar a linha de visão. Conferir retorno, avisos de ataque, colisão, ataques à distância e sobrevivência do pet. Reentrar e verificar o estado dos derrotados.

Compilar o bloco, registrar as verificações técnicas e orientar o autor nos testes visuais. Aguardar aprovação antes de publicar ou avançar.

## Entrega

Sentinela com lança, Bastião com escudo frontal, Arqueiro com flecha física, Conjurador com círculo marcado e Espreitador com arrancada e recuperação. Cada sala recebe uma dupla, exceto a entrada e a arena. A guarnição do saguão é independente. As alas ficam restritas às próprias salas e corredores. Derrotas, XP e saque acompanham a partida. [Verificações do autor](../../jogo/PROJETO.md#h3--vigias-das-ruínas).

## Bloco 3.1 · Mão livre

Implementado na fase-h.3. A manga aponta para o punho e o apoio parte do ombro transformado pelo tronco. A espada de uma mão tem recuo curto e o machado, recuo maior. O escudo abre espaço para a lâmina e recupera a cobertura. As adagas alternam estocada e prontidão. A mão livre do cajado avança na soltura. Preservar guarda ativa, poses de habilidades, empunhaduras duplas, arco, tempos e colisões.

Build limpo. Verificação de continuidade e sobreposição pelo autor no [guia](../../jogo/PROJETO.md#h31--mão-livre). H.4 pendente.

## Bloco 3.2 · Balanceamento ofensivo

Adagas com 5,4 por estocada, velocidade 1,35×, um alvo e 15% de crítico base quando equipadas. O bônus de 50% se aplica apenas ao ataque básico. As artes continuam usando 3,6 antes de atributos, modificadores e críticos. Golpe Sísmico com multiplicador inicial 1,4×, custo de 35 de mana e raio de 3,5 blocos. Sem recarga adicional ou alteração dos ataques básicos dos machados. [Guia de teste](../../jogo/PROJETO.md#h32--balanceamento-ofensivo).
