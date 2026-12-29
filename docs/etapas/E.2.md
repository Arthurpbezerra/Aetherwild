# E.2 · Vida, dano e primeiro inimigo

**26a–26f aprovadas na fase-e.2.** [Ensaios técnicos](../DESEMPENHO.md#bloco-2) aprovados. [Testes visuais e integração pelo F5](../../jogo/PROJETO.md#bloco-2) aprovados pelo autor.

O Cascardo patrulha a rua lateral a 13 blocos do centro. Detecta o jogador a até 6 blocos do posto com linha de visão. Prepara por 0,78 s, ataca por 0,18 s com direção fixa e recupera por 1,1 s. Alcance de 2,05 blocos e dano de 5 após o ajuste da E.4. A espada tira 6 por contato válido. O jogador recupera 10 por segundo após 6 s sem dano, a mais de 8 blocos ou após vencer. O boneco rearma em 2 s. [Persistência e repetição](../DECISOES.md#e2--encontro-local-e-compatibilidade).

Entrada após [E.1](E.1.md). Consultar [roteiro](../../ROTEIRO-IA.md), [decisões](../DECISOES.md), [arquitetura](../ARQUITETURA.md) e [validação](../DESEMPENHO.md). Seguir os [blocos da fase E](../../ROTEIRO-IA.md#blocos-da-fase-e).

- **Bloco 2 (26a–26f)** · Primeiro inimigo e ciclo de vida. Enfrentar a criatura, renascer e reabrir a partida com o progresso preservado. Parar após 26f.

| Etapa | Trabalho | Aceitação |
|---|---|---|
| **26a** · Vida e dano | Definir vida, dano e recuperação em C# e usar o alvo de treino para validar os limites. | Testar dano repetido, mínimo zero, cura até o máximo e uma única derrota. Definir compatibilidade antes de gravar novos campos. Sem atributos de nível. |
| **26b** · Criatura hostil original | Criar uma criatura voxel com silhueta própria, colisão e poses básicas em área de teste. | Conferir escala perto do Modelo D, contato com chão e parede e separação de Nara e Brumelo. Sem distribuição global. |
| **26c** · Percepção e perseguição | Alternar patrulha, detecção, perseguição, desistência e retorno. | Testar aproximação, obstáculos, perda de visão, saída da região e retorno à patrulha sem atravessar sólidos. |
| **26d** · Ataque inimigo | Animar preparação legível, ataque e recuperação. Aplicar dano ao jogador apenas no intervalo válido. | Sair do alcance durante a preparação evita o dano. Conferir ataque parado, em movimento e bloqueado por parede. Pet e moradores ficam protegidos. |
| **26e** · Derrota e renascimento | Integrar reação ao dano, derrota do inimigo e renascimento do jogador sem perda de itens. | Conferir posição segura, câmera, controle, inventário, equipamento, missão e pet. Limpar ações pendentes. Não duplicar recursos. |
| **26f** · Mundo e salvamento | Integrar o encontro local à geração por semente e preservar o progresso relevante. | Reabrir partida anterior à E e partida nova em cópias isoladas. Conferir localização, vida conforme a regra definida, equipamento, missão e pet. Falha de leitura preserva o original. |

Manter os encontros locais até a 30a. Separar comportamento hostil do comportamento do Brumelo. Não iniciar distribuição por bioma, experiência ou recompensas.

Ao encerrar o bloco solicitado, registrar resultado, evidências, limites e pendências no [estado do projeto](../ESTADO-ATUAL.md). Ao concluir 26f, parar antes da [E.3](E.3.md).
