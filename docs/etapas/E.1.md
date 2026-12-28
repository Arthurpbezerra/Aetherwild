# E.1 · Fundação do combate

**Bloco 1.1 implementado. Escolha visual pendente.** Validar um corte de espada contra um boneco antes de criar inimigos.

Entrada após [D.4](D.4.md). Consultar [roteiro](../../ROTEIRO-IA.md), [decisões](../DECISOES.md), [arquitetura](../ARQUITETURA.md) e [validação](../DESEMPENHO.md). Seguir os [blocos da fase E](../../ROTEIRO-IA.md#blocos-da-fase-e).

- **Bloco 1 (25a–25f)** · Golpe de espada, mira e boneco de treino. Avaliar o corte no F6 e acertar o boneco em movimento no F5. Parar após 25f.

| Etapa | Trabalho | Aceitação |
|---|---|---|
| **25a** · Ações e locomoção | Separar a evolução da ação em C# da pose de locomoção e da aplicação no avatar. | Simular preparação, janela ativa, recuperação e interrupção com passos de tempo diferentes. Garantir retorno ao repouso e preservar a passada sem ação. Sem golpe jogável. |
| **25b** · Espada no laboratório | Ensaiar um corte simples do Aventureiro no F6. Usar o peito como referência para as mãos flutuantes. | Pausar e avançar quadro a quadro de frente e perfil. Conferir lâmina, punho, ombro e retorno à pose com pernas em movimento. Sem dano. |
| **25c** · Ataque na exploração | Acionar o corte com clique esquerdo no F5, em repouso e em movimento. | Um clique inicia um golpe. Recapturar o cursor, usar menus ou clicar no mapa não ataca. Entrar na água recolhe a arma sem prender a pose. Sem alvo ainda. |
| **25d** · Direção e mobilidade | Separar direção da câmera e deslocamento. Comparar mira livre com assistência leve e redução gradual de velocidade durante o golpe. | Testar avanço, recuo, lateral e diagonal a partir de 4 e 11 blocos/s. Medir avanço durante a ação e conferir retorno ao ritmo do Shift. Calibrar assistência com o alvo da 25e. |
| **25e** · Alvo de treinamento | Colocar um boneco acessível no F5 e comparar a trajetória visível da lâmina com o volume varrido entre quadros. | Testar acerto, erro, limite de alcance, alvo atrás de parede e variação de taxa de quadros. Um registro por alvo por golpe simples. Conferir mira com e sem assistência. Sem vida ou IA. |
| **25f** · Resposta ao impacto | Sinalizar o acerto no boneco e ajustar o instante de contato. | Comparar acerto e erro no F5 e rever o quadro ativo no F6. O sinal só aparece no contato válido. Avaliar o corte antes de ampliar o repertório. Efeitos finais ficam na E.5. |

Usar o mesmo cálculo de pose no laboratório e no mundo. Medir a trajetória desde a empunhadura até a ponta. O raio de interação não cobre o arco da espada. Só ajustar tolerância depois de observar acertos e erros.

Ao encerrar o bloco solicitado, registrar resultado, evidências, limites e pendências no [estado do projeto](../ESTADO-ATUAL.md). Após 25f, os blocos 1.1 e 1.2 são entregas independentes antes da [E.2](E.2.md).

## Entrega 25a–25f

- 25a e 25b. Relógio em C# independente da cena. O laboratório compara caminhada livre e corte do Aventureiro com o mesmo avatar. O tronco guia a mão e a lâmina durante a ação.
- 25c e 25d. Clique com cursor capturado e espada equipada. Direção horizontal da câmera no início, correção opcional de até 0,14 rad em cone de 0,42 rad para cada lado e distância menor que 3 blocos. A velocidade solicitada em terra cai gradualmente até 32% durante a janela ativa. O painel informa deslocamento líquido do golpe, em blocos.
- 25e e 25f. Boneco local em (3, 0) na praça. Teste do fio entre posições sucessivas contra volumes do tronco e cabeça, com verificação de obstáculos. O tecido clareia por 0,19 s e o contador sobe uma vez por corte válido. Sem vida, dano, combos ou IA.
- [Verificações técnicas](../DESEMPENHO.md#bloco-1) passaram. [Validação do autor](../../jogo/PROJETO.md#bloco-1) pendente para a pose, câmera, entradas, água, alcance em jogo e sensação da mira. Parar antes de 26a.

## Bloco 1.1

Comparar as cinco esculturas em escala comum. A medida é do pomo à ponta e usa o Modelo D de 25 voxels como referência. A altura da aparência escolhida pode variar. [Como testar](../../jogo/PROJETO.md#bloco-11).

| Modelo | Mãos | Comprimento | Identidade |
|---|---:|---:|---|
| A · Longa | 1 | 78% | Lâmina fina e guarda reta dourada |
| C · Reforçada | 1 | 90% | Base mais larga e guarda recurvada |
| B · Larga | 2 | 106% | Lâmina larga com sulco e gema azul |
| E · Rúnica | 2 | 116% | Canal turquesa e guarda azul e dourada |
| F · Ferro pesado | 2 | 122% | Ponta assimétrica, rebites e cobre |

Critérios de aceitação pelo autor. Conferir dois modelos simultâneos no F6, girar a comparação e observar o mesmo conjunto na exploração. Verificar escala, ponta, guarda, encaixe dos punhos e ausência de arma ou escudo duplicado. Escolher a espada inicial ou pedir ajustes. D descartada. A seleção visual não altera classe, inventário ou salvamento. [Verificação de geometria](../DESEMPENHO.md#bloco-11) passou. Parar antes da 1.2.

## Bloco 1.2

Somente após escolha e pedido do autor. Integrar a espada inicial escolhida, revisar repouso e compor golpes próprios para uma e duas mãos. Coordenar tronco, ombros e punhos sem alongar membros. Manter os dois punhos no cabo nas armas grandes, sem escudo simultâneo. Preservar a compatibilidade da partida e as poses aquáticas.

Validar preparação, corte, recuperação e volta à movimentação no F6 e F5. Derivar base e ponta do fio de cada modelo, conferir arco, obstáculos e acerto único em movimento. Comparar sensação de peso e mobilidade sem antecipar combos da 28a ou inimigos da 26a. Parar antes do bloco 2.
