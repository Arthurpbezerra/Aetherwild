# Cubetuzas — roteiro de desenvolvimento com IA

O alvo técnico é **Godot 4 .NET com C#**. Este documento organiza o trabalho futuro. Para retomar, consulte o [estado atual](docs/ESTADO-ATUAL.md), as [instruções](AGENTS.md), a [visão](docs/VISAO-DO-JOGO.md), a [arquitetura](docs/ARQUITETURA.md), as [decisões](docs/DECISOES.md) e o [protocolo de validação](docs/DESEMPENHO.md).

## Ordem de execução

Nas fases A a D.4, cada identificador representa uma entrega independente. Nas fases E a J, usar os blocos da [E](#blocos-da-fase-e), da [F](#blocos-da-fase-f), da [G](#blocos-da-fase-g), da [H](#blocos-da-fase-h), da [I](#blocos-da-fase-i) e da [J](#blocos-da-fase-j). Um pedido explícito de etapa isolada continua limitado a ela. As seções temáticas abaixo detalham o resultado acumulado de várias entregas. A ficha delimita o escopo de cada uma.

| Ficha | Sequência |
|---|---|
| [A · Fundação técnica](docs/etapas/A.md) | 0 → 1 → 2 → 3 → 4 → 5 |
| [B · Identidade visual](docs/etapas/B.md) | 6a → 6b → 7 → 8 → 9 → 10 → 11 |
| [B.1 · Refinamento do personagem](docs/etapas/B.1.md) | 11a → 11a.1 → 11a.2 → 11b → 11c → 11d → 11d.1 → 11e → 11e.1 → 11e.2 → 11e.3 |
| [C · Mundo procedural](docs/etapas/C.md) | 12a → 12b → 13a → 13b → 13c → 14 → 15 → 16a → 16b → 16b.1 → 16b.2 → 16b.3 → 16b.4 → 16c → 17 |
| [D · Primeira experiência jogável](docs/etapas/D.md) | 18a → 18b → 18b.1 → 18b.2 → 18b.3 → 18c → 18c.1 → 18c.2 → 19 → 20 → 21 → 22 → 23 → 24 |
| [D.1 · Assets voxel do mundo](docs/etapas/D.1.md) | 24a → 24b → 24c → 24d → 24e → 24f → 24g |
| [D.2 · Identidade gráfica e renderização](docs/etapas/D.2.md) | 24h → 24i → 24j → 24k → 24l → 24l.1 → 24m → 24n → 24o |
| [D.3 · Continuidade da paisagem](docs/etapas/D.3.md) | 24p → 24q → 24r → 24s → 24t → 24u → 24v |
| [D.4 · Movimentação e preparação para o combate](docs/etapas/D.4.md) | 24w → 24x → 24x.1 → 24y → 24z → 24z.1 |
| [E.1 · Fundação do combate](docs/etapas/E.1.md) | 25a → 25b → 25c → 25d → 25e → 25f → 1.1 → 1.2 → 1.3 → 1.4 |
| [E.2 · Vida, dano e primeiro inimigo](docs/etapas/E.2.md) | 26a → 26b → 26c → 26d → 26e → 26f |
| [E.3 · Esquiva e mobilidade](docs/etapas/E.3.md) | 27a → 27b → 27c → 27d → 27e |
| [E.4 · Combos e armas das seis classes](docs/etapas/E.4.md) | 28a → 28b → 28c → 28d → 28e → 4.1 → 4.2 → 28f → 28g → 28h → 28i |
| [E.5 · Sensação de combate e efeitos](docs/etapas/E.5.md) | 29a → 29b → 29c → 29d → 29e → 29f |
| [E.6 · Integração e validação](docs/etapas/E.6.md) | 30a → 30b → 30c → 30d → 30e → 30f |
| [E.7 · Interface e HUD](docs/etapas/E.7.md) | Blocos 8 → 9 → 10 |
| [F.1 · Experiência e níveis](docs/etapas/F.1.md) | Bloco 1 · 31a–31f |
| [F.2 · Atributos e estatísticas](docs/etapas/F.2.md) | Bloco 2 · 32a–32f |
| [F.3 · Stamina, mana e combate](docs/etapas/F.3.md) | Bloco 3 · 33a–33f |
| [F.4 · Sistema de habilidades](docs/etapas/F.4.md) | Bloco 4 · 34a–34f |
| [F.5 · Habilidades das seis classes](docs/etapas/F.5.md) | Bloco 5 · 35a–35f |
| [F.6 · Interface, balanceamento e integração](docs/etapas/F.6.md) | Bloco 6 · 36a–36f |
| [G.1 · Sistema de itens](docs/etapas/G.1.md) | Bloco 1 · 37a–37f |
| [G.2 · Inventário e equipamentos](docs/etapas/G.2.md) | Bloco 2 · 38a–38f |
| [G.3 · Armas, raridades e modificadores](docs/etapas/G.3.md) | Bloco 3 · 39a–39f |
| [G.4 · Armaduras e acessórios](docs/etapas/G.4.md) | Bloco 4 · 40a–40f |
| [G.5 · Loot e recompensas](docs/etapas/G.5.md) | Bloco 5 · 41a–41f |
| [G.6 · Balanceamento e integração](docs/etapas/G.6.md) | Bloco 6 · 42a–42f |
| [H.1 · Mapa e entradas](docs/etapas/H.1.md) | Bloco 1 · 43a–43f |
| [H.2 · Interiores procedurais](docs/etapas/H.2.md) | Bloco 2 · 44a–44f |
| [H.3 · Inimigos e navegação](docs/etapas/H.3.md) | Bloco 3 · 45a–45f |
| [H.4 · Mecanismos e desafios](docs/etapas/H.4.md) | Bloco 4 · 46a–46f |
| [H.5 · Guardião das Raízes](docs/etapas/H.5.md) | Bloco 5 · 47a–47f |
| [H.6 · Persistência e balanceamento](docs/etapas/H.6.md) | Bloco 6 · 48a–48f |
| [H.7.1 · Inimigos do mapa](docs/etapas/H.7.1.md) | 48g–48i |
| [H.7.2 · Vigias e elites](docs/etapas/H.7.2.md) | 48j–48l |
| [H.7.3 · Guardião das Raízes](docs/etapas/H.7.3.md) | 48m–48o |
| [H.7.4 · Salas, corredores e baús](docs/etapas/H.7.4.md) | 48p–48r |
| [H.7.5 · Efeitos e áreas de ataque](docs/etapas/H.7.5.md) | 48s–48u |
| [H.7.6 · Agressividade e combos](docs/etapas/H.7.6.md) | 48v–48x |
| [H.7.7 · Balanceamento, regressões e desempenho](docs/etapas/H.7.7.md) | 48y–48aa |
| [I.1 · Civilizações](docs/etapas/I.1.md) | 49a–49f |
| [I.2 · Arquitetura](docs/etapas/I.2.md) | 50a–50f |
| [I.3 · Habitantes](docs/etapas/I.3.md) | 51a–51f |
| [I.3.1 · Identidade e aparência dos moradores](docs/etapas/I.3.1.md) | 51g–51i |
| [I.3.1.1 · Legibilidade dos nomes](docs/etapas/I.3.1.1.md) | 51i.1 |
| [I.3.2 · Personalização do jogador](docs/etapas/I.3.2.md) | 51j–51l |
| [I.3.2.1 · Silhueta e rosto](docs/etapas/I.3.2.1.md) | 51l.1 |
| [I.3.3 · Galeria no editor e validação](docs/etapas/I.3.3.md) | 51m–51o |
| [I.4 · Economia](docs/etapas/I.4.md) | 52a–52f |
| [I.4.1 · Interface comercial](docs/etapas/I.4.1.md) | 52g |
| [I.5 · Companheiros](docs/etapas/I.5.md) | 53a–53f |
| [I.6 · Integração](docs/etapas/I.6.md) | 54a–54f |
| [J.1 · Perfis e salvamentos](docs/etapas/J.1.md) | 55a–55f |
| [J.2 · Mundos e sementes](docs/etapas/J.2.md) | 56a–56f |
| [J.3 · Início da aventura](docs/etapas/J.3.md) | 57a–57f |
| [J.4 · Progressão regional](docs/etapas/J.4.md) | 58a–58f |
| [J.5 · Contratos e companheiros](docs/etapas/J.5.md) | 59a–59f |
| [J.6 · Integração e desempenho](docs/etapas/J.6.md) | 60a–60f |

O primeiro marco é caminhar por terreno provisório em chunks. O segundo é validar a identidade visual. O terceiro reúne rios, floresta e mirante em um mundo reproduzível. O quarto acrescenta um objetivo jogável e progresso persistente.

## Fase D.1 · Assets voxel do mundo

Entre o primeiro povoado e o combate. A [direção visual da 24a](docs/DIRECAO-ARTISTICA.md#24a--escala-do-ambiente) foi aprovada com a cama de 2 × 3 blocos. A [ficha D.1](docs/etapas/D.1.md) delimita os testes de cada entrega. A cama e o arbusto com frutas são os primeiros exemplos de objetos detalhados em uma grade mais fina que o terreno.

| Etapa | Entrega prevista |
|---|---|
| 24a | Direção artística, escala, pivôs, paleta e referências ao lado do Modelo D |
| 24b | Importação de arquivos `.vox` originais do MagicaVoxel e [laboratório permanente pelo F6](jogo/PROJETO.md#24b--laboratório-voxel) |
| 24c | [Móveis modulares para os interiores](jogo/PROJETO.md#24c--mobília) em dois acabamentos |
| 24d | [Vegetação, frutas e pedras com variações](jogo/PROJETO.md#24d--natureza) |
| 24e | [Componentes arquitetônicos, cercas e iluminação](jogo/PROJETO.md#24e--fachada) |
| 24f | [Integração procedural pelo F5](docs/etapas/D.1.md#validação-da-24f) · aprovada |
| 24g | [Otimização, regressões e validação visual e de desempenho](docs/etapas/D.1.md#validação-da-24g) |

A referência inicial é uma biblioteca de 25 a 40 modelos originais. Ajustar a quantidade à utilidade e ao desempenho. A restrição de uso dos arquivos do clone permanece. O fluxo de criação do personagem continua independente.

## Fase D.2 · Identidade gráfica e renderização

Aprovada até a 24o na branch `fase-d.2`. Usar a vila mobiliada, o bosque e a água para comparar o mesmo mundo em condições controladas. A [ficha D.2](docs/etapas/D.2.md) define os limites de cada entrega.

| Etapa | Entrega prevista |
|---|---|
| 24h | [Comparação de estilos](docs/etapas/D.2.md) · B vibrante escolhida pelo autor |
| 24i | [Iluminação solar e sombras dinâmicas](docs/etapas/D.2.md#24i--validação) · B vibrante no F5 |
| 24j | [Oclusão ambiente e sombras de contato](docs/etapas/D.2.md#24j--validação) |
| 24k | [Shaders de água, vegetação e vento](docs/etapas/D.2.md#24k--validação) |
| 24l | [Céu, nuvens, atmosfera e distância de renderização](docs/etapas/D.2.md#24l--validação) |
| 24l.1 | [LOD e alcance da paisagem](docs/etapas/D.2.md#24l1--lod-e-alcance) |
| 24m | [Cor, brilho seletivo e pós-processamento](docs/etapas/D.2.md#24m--validação) |
| 24n | [Antisserrilhamento e opções gráficas](docs/etapas/D.2.md#24n--validação) |
| 24o | [Otimização, níveis de detalhe e perfis de qualidade](docs/etapas/D.2.md#24o--validação) |

## Fase D.3 · Continuidade da paisagem

Em `fase-d.3`, 24p a [24v](docs/etapas/D.3.md#24v) aprovadas. D.3 concluída com pendência de desempenho no Baixo. Merge na main em `7c62ede`. A [ficha D.3](docs/etapas/D.3.md) parte das falhas observadas no Ultra. Corrigir a representação dos objetos antes de aumentar o alcance detalhado. Manter a simulação independente do perfil gráfico.

| Etapa | Entrega |
|---|---|
| 24p | Restaurar paredes, fachadas e coberturas do povoado distante. |
| 24q | Unificar aparência e transição da água próxima e distante. |
| 24r | Preservar os degraus voxel no relevo, nas margens e nos caminhos. |
| 24s | Refinar árvores, arbustos, pedras e sua ligação com o solo. |
| 24t | Separar alcance da simulação, raio de detalhe e horizonte por perfil. |
| 24u | Suavizar trocas de nível de detalhe e investigar picos durante a travessia. |
| 24v | Validar em conjunto a paisagem, o desempenho e a compatibilidade. |

## Fase D.4 · Movimentação e preparação para o combate

Concluída em `fase-d.4`. [24w](docs/etapas/D.4.md#24w) aprovada em `e9f7896`. 24x e 24x.1 aprovadas em `9e45ae5`. [24y](docs/etapas/D.4.md#24y) integra caminhada A e corrida D. 24y aprovada em `1c7a39c`. [24z](docs/etapas/D.4.md#24z) revisou os controles sem acrescentar esquiva. 24z aprovada em `a939548`. [24z.1](docs/etapas/D.4.md#24z1) validada e aprovada pelo autor. Fase E não iniciada. A [ficha D.4](docs/etapas/D.4.md) separa ensaios, escolhas do autor e integração. Shift mantém a corrida.

| Etapa | Entrega |
|---|---|
| 24w | Medir velocidade, cadência e percepção de movimento no F5 e no laboratório F6. |
| 24x | Comparar variantes de passada e ritmo. Registrar a escolha do autor. |
| 24x.1 | Manter a caminhada A e comparar a corrida atual com 11 blocos/s, inclinação de 25° e pernas compactas no F5 e F6. |
| 24y | Integrar a opção escolhida e verificar salto, câmera, natação, equipamentos e pet. |
| 24z | Revisar controles e decidir se haverá ensaio de rolamento ou dash. Ensaio opcional, mediante pedido. |
| 24z.1 | Validar a locomoção e documentar a passagem para a fase E. |

## Fase E · Combate em tempo real

**Bloco 1.3 aprovado em `4eaf0f8`. Bloco 1.4 aprovado em `fase-e.1`.** [Validação visual do autor](jogo/PROJETO.md#bloco-14) concluída. A D.4 foi integrada à main em `e454c74`. [Testes da espada](jogo/PROJETO.md#bloco-1). **Bloco 2 aprovado em `fase-e.2` após merge da E.1 em `8d4191f`.** [Validação pelo F5](jogo/PROJETO.md#bloco-2) aprovada pelo autor. **Bloco 3 aprovado em `fase-e.3` após merge da E.2 em `c35b6ac`.** [Comparação do autor pelo F5 e F6](jogo/PROJETO.md#teste-de-esquiva) aprovada. **Blocos 4, 4.1 e 4.2 aprovados na fase-e.4.** [Avaliação visual da mobilidade e dos Battleaxes](jogo/PROJETO.md#bloco-42) aprovada. Bloco 5 e ajustes aprovados pelo autor em `fase-e.4`. E.4 integrada à main em `a707e97`. [Bloco 6](jogo/PROJETO.md#bloco-6) aprovado em `fase-e.5`. E.5 integrada em `0abe9c9`. [Bloco 7](jogo/PROJETO.md#bloco-7) aprovado pelo autor em `fase-e.6`. [Métricas e pico da 24v](docs/DESEMPENHO.md#bloco-7) permanecem em aberto. Cada ficha contém os critérios de aceitação. Preservar a [locomoção aprovada](docs/etapas/D.4.md#24z1) e validar o primeiro corte antes de ampliar o combate.

O jogador poderá lutar durante a exploração, com mira livre, assistência leve em teste e mobilidade ajustada à arma. Clique esquerdo para ataque básico, direito para ação secundária e Q para rolamento. Ver [decisões e limites](docs/DECISOES.md#fase-e). O clique esquerdo já controla a espada. A ação secundária e o rolamento continuam planejados.

### Blocos da fase E

A fase E reúne dez blocos principais e os refinamentos intermediários da E.1 e da E.4. Um pedido de bloco autoriza todas as etapas do intervalo em ordem, com uma validação integrada e uma única pausa para avaliação ao final. Não iniciar o bloco seguinte sem pedido. Se surgir um impedimento real, registrar até onde foi possível avançar.

| Bloco | Ficha | Etapas | Entrega | O que avaliar |
|---|---|---|---|---|
| 1 | [E.1](docs/etapas/E.1.md) | 25a–25f | Golpe de espada, mira e boneco de treino | Avaliar o corte no F6 e acertar o boneco em movimento no F5. |
| 1.1 | [E.1](docs/etapas/E.1.md#bloco-11) | Após 25f | Modelagem de cinco espadas | Comparar A e C de uma mão e B, E e F de duas mãos no F6 e F5. Escolher a espada inicial. |
| 1.2 | [E.1](docs/etapas/E.1.md#bloco-12) | Após 1.1 | Animação das espadas aprovadas | Avaliar postura, golpes por empunhadura e alcance real antes do bloco 2. |
| 1.3 | [E.1](docs/etapas/E.1.md#bloco-13) | Após 1.2 | Seis golpes e Attack Speed | Avaliar o fio, a fluidez e os tempos ajustáveis no F5 e F6. |
| 1.4 | [E.1](docs/etapas/E.1.md#bloco-14) | Após 1.3 | Mira e nitidez em movimento | Ocultar o ponto por padrão, comparar assistência e investigar o borrão. |
| 2 | [E.2](docs/etapas/E.2.md) | 26a–26f | Primeiro inimigo e ciclo de vida | Enfrentar a criatura, renascer e reabrir a partida com o progresso preservado. |
| 3 | [E.3](docs/etapas/E.3.md) | 27a–27e | Esquiva e mobilidade | Comparar rolamento e dash contra o mesmo ataque e avaliar a recuperação. |
| 4 | [E.4](docs/etapas/E.4.md) | 28a–28e | Combos, armas corpo a corpo e guarda | Comparar espada, adagas, machado e escudo. |
| 4.1 | [E.4](docs/etapas/E.4.md#bloco-41) | Após 28e | Arsenal e balanceamento | Selecionar modelos e comparar combos de uma e duas mãos. |
| 4.2 | [E.4](docs/etapas/E.4.md#bloco-42) | Após 4.1 | Mobilidade e Battleaxes | Manter a passada ao atacar e conferir empunhadura e alcance dos três machados grandes. |
| 5 | [E.4](docs/etapas/E.4.md) | 28f–28i | Projéteis e integração das seis classes | [Validar disparos, ataque contínuo e 36 combinações](jogo/PROJETO.md#bloco-5). |
| 6 | [E.5](docs/etapas/E.5.md) | 29a–29f | Impacto, efeitos e som | Comparar o mesmo encontro com e sem efeitos e avaliar a legibilidade. |
| 7 | [E.6](docs/etapas/E.6.md) | 30a–30f | Mundo, desempenho e validação final | Enfrentar grupos, reabrir partidas e revisar métricas e pendências antes da F. |
| 8 | [E.7](docs/etapas/E.7.md) | HUD | Cedro Pixel, vida, stamina e limpeza da tela | [Avaliar pelo F5](jogo/PROJETO.md#bloco-8). |
| 9 | [E.7](docs/etapas/E.7.md) | Mundo | Missão compacta e expandida, inimigos, NPCs e interação | Conferir distância, oclusão, grupos e clareza. |
| 10 | [E.7](docs/etapas/E.7.md) | Menus | Inventário, arsenal e padronização visual | Conferir legibilidade, foco e navegação. |

Usar os critérios da ficha como lista de verificação. Testar cada dependência quando ficar pronta e reutilizar resultados válidos dentro do bloco. Consolidar documentação, evidências e relatório no fechamento. Corrigir falhas antes de avançar sobre o sistema afetado. Após a 28e, os blocos 4.1 e 4.2 refinam somente o combate corpo a corpo. A matriz completa da 28i fica no bloco 5.

### [E.1 · Fundação do combate](docs/etapas/E.1.md)

Validar um corte de espada contra um boneco antes de criar inimigos.

| Etapa | Entrega |
|---|---|
| 25a | Ações e locomoção |
| 25b | Espada no laboratório |
| 25c | Ataque na exploração |
| 25d | Direção e mobilidade |
| 25e | Alvo de treinamento |
| 25f | Resposta ao impacto |
| Bloco 1.1 | Modelos, escala, encaixes e comparação visual das espadas |
| Bloco 1.2 | Postura, movimentos de uma e duas mãos, acerto e recuperação |
| Bloco 1.3 | Fio, repertório e ajustes de velocidade e mobilidade |
| Bloco 1.4 | Ponto de interação, assistência e diagnóstico de nitidez |

### [E.2 · Vida, dano e primeiro inimigo](docs/etapas/E.2.md)

Completar um encontro local com risco de derrota e retorno seguro ao mundo.

| Etapa | Entrega |
|---|---|
| 26a | Vida e dano |
| 26b | Criatura hostil original |
| 26c | Percepção e perseguição |
| 26d | Ataque inimigo |
| 26e | Derrota e renascimento |
| 26f | Mundo e salvamento |

### [E.3 · Esquiva e mobilidade](docs/etapas/E.3.md)

Escolher a resposta defensiva diante de um ataque já observável.

| Etapa | Entrega |
|---|---|
| 27a | Laboratório de esquiva |
| 27b | Rolamento direcional |
| 27c | Comparação com dash |
| 27d | Interrupções e invulnerabilidade |
| 27e | Regressão de esquiva |

### [E.4 · Combos e armas das seis classes](docs/etapas/E.4.md)

Dar identidade a cada arma mantendo aparência e classe independentes.

| Etapa | Entrega |
|---|---|
| 28a | Encadeamento de golpes |
| 28b | Espada do Aventureiro |
| 28c | Adagas do Ladino |
| 28d | Machado do Guerreiro |
| 28e | Escudo do Paladino |
| Bloco 4.1 | Arsenal de treino, modelos e animações por arma |
| Bloco 4.2 | Mobilidade durante o ataque e proporções dos Battleaxes |
| 28f | Projéteis |
| 28g | Arco do Patrulheiro |
| 28h | Cajado do Mago |
| 28i | Matriz de classes e aparências |

### [E.5 · Sensação de combate e efeitos](docs/etapas/E.5.md)

Tornar preparação, impacto e recuperação fáceis de distinguir em movimento.

| Etapa | Entrega |
|---|---|
| 29a | Rastros de armas |
| 29b | Partículas de impacto |
| 29c | Reação e recuo |
| 29d | Pausa de impacto e câmera |
| 29e | Vida e números de dano |
| 29f | Sons e resposta audiovisual |

### [E.6 · Integração e validação](docs/etapas/E.6.md)

Consolidar o combate no mundo procedural e medir o custo antes da progressão.

| Etapa | Entrega |
|---|---|
| 30a | Inimigos por bioma |
| 30b | Múltiplos inimigos |
| 30c | Compatibilidade de partidas |
| 30d | Desempenho |
| 30e | Controles e balanceamento |
| 30f | Validação final |

### E.7 · Interface e HUD

[Design aprovado](docs/etapas/E.7.md). Bloco 8 aprovado em `fase-e.7`. Commit local `684ba07`. [Bloco 9](jogo/PROJETO.md#bloco-9) aprovado. Commit local `2b6a116`. [Bloco 10](jogo/PROJETO.md#bloco-10) e ajustes de escala aprovados. E.7 concluída. Reservar XP, mana e habilidades para a fase F.

## Fase F · Progressão e habilidades

[Bloco 1 implementado](jogo/PROJETO.md#f1--experiência-e-níveis) em `fase-f.1`, aprovado pelo autor. [Bloco 2](jogo/PROJETO.md#f2--atributos) implementado em `fase-f.2`, aprovado pelo autor. [Bloco 3](jogo/PROJETO.md#f3--recursos) implementado em `fase-f.3`, aprovado pelo autor. Blocos 3.1 a 3.3 implementados juntos e aprovados. F.3 integrada em f798eec. Bloco 4 implementado em fase-f.4 com Bola de fogo, aprovado pelo autor. F.4 integrada em d628a6b. Bloco 5 e complementos 5.1–5.7 implementados e aprovados na fase-f.5. Bloco 6 implementado e aprovado na fase-f.6. A fase G foi concluída. O combate continua em tempo real, a aparência permanece livre, a arma determina o ataque básico e a classe define as habilidades e seus requisitos de equipamento.

### Blocos da fase F

| Bloco | Ficha | Etapas | Resultado |
|---|---|---|---|
| 1 | [F.1 · Experiência e níveis](docs/etapas/F.1.md) | 31a–31f | Ganhar XP ao vencer um encontro ou concluir uma missão e perceber o avanço ao retornar à região. |
| 2 | [F.2 · Atributos e estatísticas](docs/etapas/F.2.md) | 32a–32f | Combinar identidade da classe e decisões individuais de desenvolvimento. |
| 3 | [F.3 · Stamina, mana e combate](docs/etapas/F.3.md) | 33a–33f | Administrar recursos sem penalizar deslocamentos comuns pelo mundo. |
| 3.1 | [F.3 · Identidade dos menus](docs/etapas/F.3.md) | 33g | Componentes em grafite e bronze, ícones pixelados e navegação. |
| 3.2 | [F.3 · Inventário](docs/etapas/F.3.md) | 33h | Mochila em grade de 7 × 4, pilhas reais, filtros e ações contextuais. |
| 3.3 | [F.3 · Personagem](docs/etapas/F.3.md) | 33i | Ficha separada, prévia 3D, atributos e bônus em caixas. |
| 4 | [F.4 · Sistema de habilidades](docs/etapas/F.4.md) | 34a–34f | Permitir que as seis classes usem o mesmo sistema de ativação e evolução. |
| 5 | [F.5 · Habilidades das seis classes](docs/etapas/F.5.md) | 35a–35f | Entregar duas habilidades e uma especial por classe, com requisitos de arma e evolução por nível. |
| 5.1 | [F.5 · Poses de habilidade](docs/etapas/F.5.md) | 35g | Separar a animação das habilidades do ataque básico e preservar empunhaduras e mobilidade. |
| 5.2 | [F.5 · Gestos das seis classes](docs/etapas/F.5.md) | 35h | Definir movimentos próprios para as 18 habilidades, incluindo benefícios e conjurações. |
| 5.3 | [F.5 · Sincronização](docs/etapas/F.5.md) | 35i | Coordenar poses, sons, soltura, pulsos e impactos. Entregar os três complementos juntos antes da F.6. |
| 5.4 | [F.5 · Continuidade dos combos](docs/etapas/F.5.md) | 35j | Ligar recuperação e preparo sem voltar à guarda entre golpes encadeados. |
| 5.5 | [F.5 · Combos por arma](docs/etapas/F.5.md) | 35k | Refinar as seis categorias corpo a corpo no F5 e laboratório F6. Entregar com 5.4 antes do bloco 6. |
| 5.6 | [F.5 · Ciclos básicos](docs/etapas/F.5.md) | 35l | Dois golpes por categoria, com retorno contínuo e cadência média preservada. |
| 5.7 | [F.5 · Contato](docs/etapas/F.5.md) | 35m | Conferir alcance comum, convergência das adagas e contato próximo dos Battleaxes. Entregue com 5.6. |
| 6 | [F.6 · Interface, balanceamento e integração](docs/etapas/F.6.md) | 36a–36f | Fechar o ciclo de evolução no F5 e permitir comparações rápidas pelo F6. |

A numeração dos blocos recomeça na F. Os blocos principais incluem as seis etapas da ficha. Os complementos 3.1 a 3.3 formam uma entrega conjunta na fase-f.3 antes da F.4. Trabalhar em uma branch por subfase (`fase-f.1` a `fase-f.6`) a partir da última entrega integrada. Compilar uma vez ao concluir o conjunto, registrar verificações essenciais e entregar um roteiro curto ao autor. Aguardar aprovação e instrução para publicar e seguir.

Limite inicial de 20 níveis, configurável. Sem perda de XP por morte. A dificuldade é regional, sem equiparar automaticamente cada inimigo ao jogador. Evolução híbrida, corrida livre fora de combate e 18 habilidades no [catálogo F.5](docs/etapas/F.5.md). Especializações ficam para expansão futura. Progressão de equipamentos começa na G.

## Fase G · Equipamentos e recompensas

**G.1 implementada e aprovada em `fase-g.1`. G.2 implementada e aprovada em `fase-g.2` com kit de teste opcional. G.3 implementada e aprovada em `fase-g.3`. G.4 implementada e aprovada em `fase-g.4`. G.5 implementada e aprovada em `fase-g.5`. G.6 implementada e aprovada em `fase-g.6`. H.1 aprovada.** A F.6 foi integrada à main em `6694bf9` e o planejamento da G publicado em `5f86139`. O objetivo é encontrar peças, comparar combinações e mudar a forma de jogar sem perder a identidade do personagem.

### Blocos da fase G

| Bloco | Ficha | Etapas | Resultado |
|---|---|---|---|
| 1 | [G.1 · Sistema de itens](docs/etapas/G.1.md) | 37a–37f | Distinguir e salvar exemplares de um mesmo modelo. |
| 2 | [G.2 · Inventário e equipamentos](docs/etapas/G.2.md) | 38a–38f | Equipar, comparar e remover equipamentos pela mochila. |
| 3 | [G.3 · Armas, raridades e modificadores](docs/etapas/G.3.md) | 39a–39f | Transformar o arsenal em equipamento de aventura com atributos variáveis. |
| 4 | [G.4 · Armaduras e acessórios](docs/etapas/G.4.md) | 40a–40f | Vestir peças modulares no Modelo D e aplicar bônus defensivos e utilitários. |
| 5 | [G.5 · Loot e recompensas](docs/etapas/G.5.md) | 41a–41f | Distribuir recompensas regionais de inimigos e baús com coleta manual. |
| 6 | [G.6 · Balanceamento e integração](docs/etapas/G.6.md) | 42a–42f | Comparar combinações de equipamentos e concluir o ciclo de recompensa. |

Cada bloco reúne as seis etapas da ficha. Criar uma branch por subfase (`fase-g.1` a `fase-g.6`) a partir da última entrega integrada à main, quando solicitada. Compilar por bloco, registrar verificações técnicas e orientar o autor nos testes visuais. Aguardar aprovação e instrução para commit, push, merge e avanço.

### Equipamento e raridade

Dez espaços por personagem — capacete, peitoral, luvas, calças, botas, mão principal, mão secundária, dois anéis e colar. Uma arma de duas mãos ocupa as duas mãos com uma única instância. O equipamento mantém o nível de origem. A classe escolhida define as habilidades. Na exploração sem classe, o conjunto permanente define temporariamente as habilidades. A arma determina o ataque básico.

| Raridade | Cor | Bônus por peça |
|---|---|---|
| Comum | Branco | 0 |
| Incomum | Verde | 1 |
| Raro | Azul | 2 |
| Épico | Roxo | 3 |
| Lendário | Laranja | 4 e um efeito exclusivo |

As afinidades de armadura orientam escolhas sem bloquear classes. Durabilidade fica fora da G. Fabricação e aprimoramento ficam para uma fase posterior com economia e ferreiros. Ver [decisões](docs/DECISOES.md#fase-g) e [direção artística](docs/DIRECAO-ARTISTICA.md#fase-g).

## Fase H · Masmorras e chefes

**H.1 implementada e aprovada em `fase-h.1`. H.2 integrada em `4df884d`. H.3 e blocos 3.1 e 3.2 implementados em `fase-h.3`, aprovados pelo autor. H.3 integrada em `d573891`. H.4 aprovada em `fase-h.4`. H.4 integrada em `aaa5bd2`. H.5 aprovada em `fase-h.5`. H.5 integrada em b4daf18. H.6 aprovada em fase-h.6. Desempenho pendente de acompanhamento.** A fase G foi integrada em `772d6ab`. A primeira masmorra será Ruínas da Floresta. O jogador descobre a entrada no mundo, explora uma instância de 8 a 12 salas, enfrenta o Guardião das Raízes e retorna com recompensas. A duração de referência é de 10 a 20 minutos.

### Blocos da fase H

| Bloco | Ficha | Etapas | Resultado |
|---|---|---|---|
| 1 | [H.1 · Mapa e entradas](docs/etapas/H.1.md) | 43a–43f | Descobrir as Ruínas da Floresta pelo mundo e orientar-se pelos dois mapas. |
| 2 | [H.2 · Interiores procedurais](docs/etapas/H.2.md) | 44a–44f | Entrar, explorar e sair de uma instância modular das Ruínas. |
| 3 | [H.3 · Inimigos e navegação](docs/etapas/H.3.md) | 45a–45f | Diversificar os encontros em salas e corredores. |
| 3.1 | [H.3 · Mão livre](docs/etapas/H.3.md#bloco-31--mão-livre) | Ajuste visual | Contrapeso nos cortes, guarda móvel, adaga em espera e apoio na conjuração. Preservar golpes, arco e armas de duas mãos. |
| 3.2 | [H.3 · Balanceamento ofensivo](docs/etapas/H.3.md#bloco-32--balanceamento-ofensivo) | Ajuste de combate | Elevar o DPS básico das adagas contra um alvo e reduzir a eficiência do Golpe Sísmico em área. |
| 4 | [H.4 · Mecanismos e desafios](docs/etapas/H.4.md) | 46a–46f | Oferecer rotas alternativas e recompensas opcionais. |
| 5 | [H.5 · Guardião das Raízes](docs/etapas/H.5.md) | 47a–47f | Enfrentar o primeiro chefe e obter uma recompensa exclusiva. |
| 6 | [H.6 · Persistência e balanceamento](docs/etapas/H.6.md) | 48a–48f | Validar o ciclo completo e preparar a expansão para novos temas. |

Uma entrega por bloco, com seis etapas. Criar a branch correspondente de `fase-h.1` a `fase-h.6` a partir da última main integrada somente quando solicitado. Compilar, atualizar o guia e deixar a avaliação visual com o autor. Aguardar aprovação e instrução para publicar, integrar e avançar.

### Mapas da fase H

Em H.1, **M** abre Exploração por padrão. Completo permite consultar o terreno inteiro na mesma partida para testes. Ambos localizam o jogador e compartilham os PINs pessoais. A troca de vista não altera o histórico de visita. Calor, umidade e demais diagnósticos permanecem no atlas técnico pelo F6. Em H.2, o interior ganha um mapa próprio revelado por salas.

## Blocos da fase H.7

H.7.1 implementada em `fase-h.7` com os três Cascardos. Aprovada pelo autor. H.7.2 implementada na mesma branch, aprovada pelo autor. H.7.3 implementada em `fase-h.7`, aprovada pelo autor. H.7.4 aprovada. H.7.5 e H.7.6 implementadas em conjunto, com retomada do ataque básico nas seis classes. H.7.5 e H.7.6 aprovadas com ajustes. Commit 5077278. H.7.7 implementada na fase-h.7 com ajuste de pressão, geração paralela de malhas, visibilidade por distância, métricas e teleporte aéreo. Build e verificações técnicas aprovados. H.7.7 aprovada em fc3f8cb e H.7 integrada à main em 5f1feb1. I.1 e minimapa aprovados na fase-i.1. I.1 publicada em 73ac779 e integrada em d8c956e. I.2 aprovada com ajustes. I.2 publicada em 247bfb9 e integrada em 527898e. I.3 aprovada. [Três conceitos aprovados](docs/DIRECAO-ARTISTICA.md#propostas-femininas). I.3.1 e I.3.1.1 aprovadas. I.3.2 e I.3.2.1 aprovadas. I.3.3 aprovada na fase-i.3. I.3 publicada em 5cee807 e integrada em e73d4d9. I.4 aprovada em 1007508 e integrada em 6525cf2. I.4.1 aprovada em 23c6efd e integrada em 2e5c40f. I.5 aprovada em 64f14b6 e integrada em bf30306. I.6 aprovada na fase-i.6. Medições de praça e exterior pendentes.

| Bloco | Etapas | Entrega |
|---|---|---|
| [H.7.1 · Inimigos do mapa](docs/etapas/H.7.1.md) | 48g–48i | Remodelar o Cascardo com carapaça segmentada e patas articuladas. Ajustar perseguição, aceleração e investida curta com aviso. |
| [H.7.2 · Vigias e elites](docs/etapas/H.7.2.md) | 48j–48l | Diferenciar os cinco vigias. Sentinela encurta distância, Bastião protege a frente, Arqueiro antecipa trajetórias, Conjurador controla espaço e Espreitador flanqueia. |
| [H.7.3 · Guardião das Raízes](docs/etapas/H.7.3.md) | 48m–48o | Reconstruir o chefe por articulação. Alternar aproximação, golpes e controle de zona conforme distância. Reduzir pausas na fúria. |
| [H.7.4 · Salas, corredores e baús](docs/etapas/H.7.4.md) | 48p–48r | Ampliar a planta, reposicionar cantaria e iluminação, atualizar o mapa e distinguir baús comuns e do Guardião. |
| [H.7.5 · Efeitos e áreas de ataque](docs/etapas/H.7.5.md) | 48s–48u | Sincronizar efeitos, som, antecipação e área real dos seis golpes. Testar esmagamento de raio 5,5 com fragmentos, varredura de 7,5 com arco de energia e carga de 16–20 com rastro. |
| [H.7.6 · Agressividade e combos](docs/etapas/H.7.6.md) | 48v–48x | Experimentar aproximação de 8 e 10,5 blocos/s e pausas de 0,75 e 0,45 s em Vigília e Fúria. Combinar investida e varredura, esmagamento e ruptura, raízes e estilhaços. |
| [H.7.7 · Balanceamento, regressões e desempenho](docs/etapas/H.7.7.md) | 48y–48aa | Ajustar pressão por nível e grupo. Revisar LOD, custo das malhas e transições da instância ampliada. |

Aplicar a [direção artística](docs/DIRECAO-ARTISTICA.md#seres-voxel) e o [protocolo de combate](docs/DESEMPENHO.md#pressão-dos-inimigos).

## Blocos da fase I

Concluída e integrada à main. Medições de desempenho pendentes.

| Bloco | Etapas | Entrega |
|---|---|---|
| [I.1 · Civilizações](docs/etapas/I.1.md) | 49a–49f | Distribuir assentamentos por seed, bioma, água, relevo e distância. Ligar por estradas e pontes e revelar no mapa. |
| [I.2 · Arquitetura](docs/etapas/I.2.md) | 50a–50f | Montar bairros, praça, moradias, taverna, ferraria e mercado com módulos voxel, interiores e móveis na escala do jogador. |
| [I.3 · Habitantes](docs/etapas/I.3.md) | 51a–51f | Definir identidade estável, aparência, profissão, trajetos, rotina e diálogo contextual por morador. |
| [I.3.1 · Identidade e aparência dos moradores](docs/etapas/I.3.1.md) | 51g–51i | Vincular nomes e perfis visuais na geração dos NPCs. Preservar Nara e os endereços. |
| [I.3.1.1 · Legibilidade dos nomes](docs/etapas/I.3.1.1.md) | 51i.1 | Placas de NPCs com contraste, hierarquia, distância e prioridade em tela. |
| [I.3.2 · Personalização do jogador](docs/etapas/I.3.2.md) | 51j–51l | Oferecer estilos iniciais feminino e masculino independentes da classe, espécie e equipamento. |
| [I.3.2.1 · Silhueta e rosto](docs/etapas/I.3.2.1.md) | 51l.1 | Refinar a apresentação feminina do jogador e os comprimentos de cabelo. |
| [I.3.3 · Galeria no editor e validação](docs/etapas/I.3.3.md) | 51m–51o | Comparar personagens no editor 3D sem iniciar o jogo e validar animações e equipamentos. |
| [I.4 · Economia](docs/etapas/I.4.md) | 52a–52f | Definir moeda, preços, estoque, compra, venda e serviços. Integrar mochila e salvamento. |
| [I.4.1 · Interface comercial](docs/etapas/I.4.1.md) | 52g | Loja independente com retrato voxel, catálogo e comparação 3D. |
| [I.5 · Companheiros](docs/etapas/I.5.md) | 53a–53f | Domesticar Brumelo e Luneco, escolher o ativo e preservar o vínculo individual na exploração e nas ruínas. |
| [I.6 · Integração](docs/etapas/I.6.md) | 54a–54f | Conectar moradores, missões locais, comércio e companheiros. Revisar migrações, balanceamento e desempenho em cidades. |

I.1 · Rede e mapa implementados com módulos existentes. A seed 42 tem 3 acampamentos, 2 vilarejos e 1 cidade. I.2 · Praça e área comercial nos novos vilarejos e cidades, com alas residenciais e acabamentos regionais. Acampamentos residenciais e vila inicial preservada. Proposta inicial de escala em construções por assentamento — acampamento 2–4, vilarejo 5–10 e cidade 12–25. Validar densidade na I.1. Outros temas de masmorra ficam para revisão posterior.

## Blocos da fase J

J.1 e J.2 aprovadas e integradas à main. J.3 implementada na fase-j.3, em avaliação. J.4 a J.6 pendentes. Cada bloco reúne seis etapas na branch correspondente, de fase-j.1 a fase-j.6. Aguardar autorização para iniciar cada entrega.

O jogador poderá levar seu personagem a outros mundos, descobrir regiões perigosas desde o início e escolher contratos e companheiros conforme a jornada. A expansão de conteúdo fica para revisão posterior.

| Bloco | Etapas | Entrega |
|---|---|---|
| [J.1 · Perfis e salvamentos](docs/etapas/J.1.md) | 55a–55f | Menu principal, personagens e partidas independentes. |
| [J.2 · Mundos e sementes](docs/etapas/J.2.md) | 56a–56f | Criar, selecionar e compartilhar mundos por seed e versão do gerador. |
| [J.3 · Início da aventura](docs/etapas/J.3.md) | 57a–57f | Integrar criação, classe, primeiros objetivos e modo desenvolvedor. |
| [J.4 · Progressão regional](docs/etapas/J.4.md) | 58a–58f | Comunicar o perigo e ajustar encontros e recompensas por território. |
| [J.5 · Contratos e companheiros](docs/etapas/J.5.md) | 59a–59f | Oferecer caça, exploração e vantagens situacionais dos pets. |
| [J.6 · Integração e desempenho](docs/etapas/J.6.md) | 60a–60f | Validar a jornada completa, compatibilidade e custos de execução. |

Consultar [persistência](docs/ARQUITETURA.md#fase-j), [decisões](docs/DECISOES.md#fase-j) e [medições](docs/DESEMPENHO.md#fase-j).

## O projeto

- Trabalhe a partir da raiz. Somente na etapa 0, escolha um nome curto e crie uma pasta inédita ao lado de `veloren/`. Registre o caminho no estado atual. Mantenha a implementação nessa pasta e a documentação de planejamento na raiz e em docs/.
- Crie nessa etapa o `PROJETO.md` dentro da pasta escolhida, com versões exatas, estrutura, constantes, comandos de compilação, execução, testes e captura. Leia-o nas entregas seguintes.
- Salve evidências em `<pasta do jogo>/testes/etapa-<id>/`. Separe testes de dados sem janela da captura automática com renderização ativa. Aguarde o quadro renderizado, grave e abra cada PNG antes de avaliá-lo.
- O clone é referência opcional. Consulte somente os trechos necessários para compreender conceitos. Desenvolva soluções e arte próprias. As notas sobre o Veloren são contexto técnico. As fichas e a arquitetura definem os requisitos do Cubetuzas.

## Regras que não se negociam

1. O chão e a árvore são a mesma grade de blocos. Cada célula é ar ou um bloco com cor. A árvore escreve blocos nessa grade. Um cilindro com uma esfera em cima não é árvore.
2. O personagem não é bloco do mundo. É uma figura: volumes separados (cabeça, olhos, cabelo, tronco, membros), unidos e depois transformados em mesh. A tela de criação troca índices e cores. Ela não constrói caixa.
3. Um mesh por volume visível. Faces encostadas em célula cheia são removidas. Cantos com vizinho ficam mais escuros. Faces coplanares de mesma cor e mesma oclusão podem ser fundidas (greedy mesh). `BoxMesh`, `CylinderMesh`, `SphereMesh`, `PlaneMesh` e CSG estão proibidos como corpo, árvore ou terreno.
4. Derive os campos da semente por identificadores estáveis. Registre a ordem de processamento e versione alterações que mudem o mundo.
5. Use aleatoriedade local determinística por semente, posição global e domínio. Para ramificações, inclua o caminho do galho. Não use RNG global nem dependa da ordem de visita.
6. Nas fases A, B e B.1, use terreno de teste isolado. A partir de 16a, o terreno definitivo depende do mapa 2D aprovado em 15.
7. Tamanho. O Veloren padrão pede um mapa de `2^10` células de lado (`GenOpts::default`, `x_lg: 10`, `y_lg: 10`) e cada célula vale um chunk de 32×32 blocos (`TERRAIN_CHUNK_BLOCKS_LG = 5` em `common/src/terrain/mod.rs`). Isso é um continente. Não copie o tamanho. Use as escalas da seção abaixo.
8. Preserve a independência do projeto. Não transcreva nem traduza funções do clone. Não importe seus modelos, texturas, áudio, nomes ou textos. Calibre valores próprios e documente a origem e licença dos recursos externos.
9. Nunca crie um nó, objeto individual ou malha por bloco. Use arrays compactos, seções descartáveis e buffers separados da cena. Teste fronteiras desde a etapa 2.
10. Valide função, aparência, desempenho e regressões em cada entrega. Registre falhas e verificações pendentes.

## Escalas **(escolha nossa)**

Estes números fazem o mapa, a árvore e o personagem conversarem. Pode ajustar, mas declare os valores finais num único arquivo de constantes do jogo e no `PROJETO.md`, e use os mesmos em todo o pipeline.

| Grandeza | Valor |
| --- | --- |
| Mapa 2D | 256×256 células |
| Uma célula do mapa | 4×4 blocos (o mundo inteiro tem 1024×1024 blocos, mas nunca é gerado todo em 3D) |
| Janela 3D alinhada | 128×128 blocos, ou seja, 32×32 células |
| Altura do mundo | 160 níveis, de Z = 0 a 159 |
| Nível do mar | Z = 48 |
| Voxel de figura | 1/11 de bloco |
| Personagem | cerca de 25 voxels de altura, ou seja, uns 2,2 blocos |
| Carvalho | tronco de uns 11 blocos, árvore inteira de 15 a 22 blocos |

Referência: o Veloren escala a figura humanoide por `BASE_HEIGHT * scaler / 25`, com `BASE_HEIGHT = 20/9`, em `voxygen/anim/src/character/mod.rs`. A figura é cartunesca: cabeça de 14 voxels de largura num corpo de 25 de altura. Isso é intencional. Uma cabeça de 16 **blocos** ao lado de um carvalho de 11 é falha de escala.

## O que abrir no clone, e o que deixar fechado

Vários arquivos têm centenas de KB (`load.rs` tem uns 216 KB, `sim/mod.rs` uns 112 KB). Não leia o arquivo inteiro. Busque a função nomeada e leia só aquele trecho. As linhas abaixo são aproximadas: se não baterem, busque pelo nome.

| Tema | Arquivo | Função ou tipo |
| --- | --- | --- |
| Grade e mesh | `voxygen/src/mesh/greedy.rs` | fusão de faces e oclusão de canto (`get_ao`, por volta da linha 820) |
| Grade e mesh | `voxygen/src/mesh/terrain.rs` | `generate_mesh` (mesh do terreno) |
| Grade e mesh | `voxygen/src/mesh/segment.rs` | `generate_mesh_base_vol_figure` (mesh da figura) |
| Cabeça | `common/src/comp/body/humanoid.rs` | `Body`, `Species`, `BodyType`, `scaler`, `BASE_HEIGHT` |
| Cabeça | `common/src/figure/mod.rs`, `cell.rs`, `mat_cell.rs` | `DynaUnionizer`, flags de oco, enum `Material` |
| Cabeça | `voxygen/src/scene/figure/load.rs` | `recolor_grey` (~117), `HumColorSpec` (~258), `HumHeadSubSpec` e `mesh_head` (~307 a 421), o array de 16 ossos em `HumSpec` (~483 a 603) |
| Árvore | `world/src/layer/tree.rs` | `tree_valid_at` (~38), `apply_trees_to` (~63), `TreeConfig::oak` (~383), `dead` (~408), `pine` (~633), `ProceduralTree::generate` (~747), `add_branch` (~819), `Branch::is_branch_or_leaves_at` |
| Árvore | `world/src/block.rs`, `world/src/all.rs` | `block_from_structure` (cor da folha, ~220), `leaf_color`, `ForestKind::leaf_block` |
| Mapa | `world/src/config.rs` | `CONFIG` |
| Mapa | `world/src/sim/mod.rs` | `GenCtx` (~114), criação dos ruídos em `WorldSim::generate` (~786), `SimChunk::generate` (temperatura e umidade, ~2560), `make_forest_lottery` (~2436), `get_biome` (~2793) |
| Mapa | `world/src/lib.rs` | `World::generate` |
| Chunk | `world/src/column.rs` | `ColumnSample` (~1274) |
| Chunk | `world/src/lib.rs` | `generate_chunk` e a ordem das layers (~478 a 512) |
| Chunk | `world/src/layer/mod.rs` | o que cada layer pinta |

Deixe fechado, até uma etapa futura pedir:

- `voxygen/src/scene/figure/mod.rs` (animação, centenas de KB)
- `voxygen/src/scene/figure/cache.rs`
- `assets/` inteira, em especial qualquer `.vox`
- `network/`, `server/`, `rtsim/`, `plugin/`, `nix/`
- `world/src/civ/` e `world/src/site/` antes da etapa de povoado
- `world/src/sim/erosion.rs` inteiro na primeira versão do mapa. O comportamento obrigatório está descrito abaixo. O arquivo real é um modelo de erosão fluvial longo. Copiá-lo é o caminho que estoura o contexto e não melhora a primeira imagem.

## Como o Veloren está partido

- `common`: dados compartilhados. O corpo humanoide é um punhado de índices, não um modelo.
- `world`: gera o mapa (`sim`), a coluna de blocos (`column`), as layers (árvore, caverna, pedra, caminho) e o chunk.
- `voxygen`: cliente. Carrega os volumes da figura, pinta com a paleta e faz o mesh. Também faz o mesh do terreno.
- `server`: confere o personagem criado (nome, corpo humanoide, arma inicial) e grava inventário e atributos. Não desenha o rosto.
- `assets`: manifestos `.ron` apontam para modelos `.vox`. Isso é arte. Não entra no jogo.

Há dois pipelines. Confundi-los produz o poste e o bloco sem rosto.

```text
semente
  -> ruídos
  -> mapa de células (SimChunk: altura, fluxo, rio, temperatura, umidade, bioma)
  -> para cada bloco do chunk, uma coluna (ColumnSample: cor da superfície, subsolo, neve, penhasco)
  -> layers escrevem blocos (caverna, pedra, arbusto, árvore, caminho)
  -> mesh do terreno

índices do corpo (espécie, cabelo, barba, olhos, três cores)
  -> volumes daquela combinação (crânio, olhos, cabelo, barba, tronco, membros)
  -> união, com regra de apagar e de pintar
  -> mesh da figura
```

A árvore nasce no primeiro pipeline. O rosto nasce no segundo.

## Grade e malha — 1 e 2

### O que o código faz

Antes de cabeça e de terreno, existe um volume: mapa de células inteiras `(x, y, z) -> vazio ou cor`. O mesh percorre as seis faces. Face com vizinho cheio não vira triângulo.

No Veloren, `greedy.rs` funde faces coplanares **sem olhar a cor**, porque cor, luz e oclusão vão para um atlas de textura, um texel por voxel. A oclusão de canto é calculada por texel e é binária (`ao > 0.7`). A iluminação é real, não um tom fixo por face.

### O que entregar

O mesh da primeira versão é diferente do Veloren, de propósito **(escolha nossa)**:

- cor por vértice, sem atlas;
- oclusão por vértice: as quatro quinas de uma face escurecem conforme as células na lateral e na diagonal, em degradê de três ou quatro níveis;
- tom fixo por face: a de cima mais clara, a de baixo mais escura, as laterais no meio;
- greedy opcional nesta etapa. Se fizer, só funda faces com a mesma cor **e** a mesma oclusão nas quatro quinas, senão a sombra borra.

A oclusão de canto não é opcional.

Teste. Um volume de 12×12×12 com um buraco e uma quina. Dá para ver profundidade. Não é uma caixa do motor com uma cor chapada.

## Personagem — 6a, 6b, 7, 11a a 11e.3 e 18a a 18c

A primeira figura serve para testar a escala e o movimento. Reserve as variações completas e a interface para a fase D.

### O que o código faz

`common/src/comp/body/humanoid.rs` guarda um `Body` com índices pequenos: `species`, `body_type`, `hair_style`, `beard`, `eyes`, `accessory`, `hair_color`, `skin`, `eye_color`. Há seis espécies e dois tipos de corpo. Cada par espécie + tipo tem a própria entrada de cabeça. O índice não deforma uma caixa. Ele escolhe outro volume. Além do volume, cada par tem um `scaler()` que muda a altura total (de 0,73 a 1,18).

`HumHeadSubSpec` em `load.rs` tem, para cada par: um offset, um volume de crânio, e listas de olhos, cabelo, barba e acessório. `mesh_head` carrega esses volumes e une nesta ordem: crânio, olhos, cabelo, barba, acessório, elmo. Na união (`DynaUnionizer`, regra em `unify_with`), testado nesta ordem:

- se a célula de baixo está marcada para não ser apagada, ela fica;
- se a célula nova está marcada como oca, ela apaga a de baixo;
- se a célula nova está cheia, ela substitui a de baixo;
- senão, fica a de baixo.

É assim que um penteado cava o crânio em vez de flutuar por cima.

A cor não é um tint no mesh inteiro. `HumColorSpec` tem paletas por espécie: cabelo (uma lista, o índice escolhe), pele lisa, pele clara, pele escura, olho claro, olho escuro, branco do olho. O voxel do modelo guarda um material (`Skin`, `SkinDark`, `SkinLight`, `Hair`, `EyeLight`, `EyeDark`, `EyeWhite`), resolvido na hora de meshar (`color_segment`). `recolor_grey` é o outro caminho, usado em peças que vêm cinzas: só pinta o voxel em que `r == g == b`, multiplicando pelo cinza de referência 178. Voxel que já tem cor própria permanece.

Detalhe que vale copiar a ideia: o volume dos **olhos** também passa por `recolor_grey` com a cor do cabelo. Os voxels cinzas desse volume são a sobrancelha, que assim herda a cor do cabelo sem volume extra.

O corpo completo é um array de 16 ossos, nesta ordem, em `HumSpec`: cabeça, peito, cinto, costas, calça, mão esquerda, mão direita, pé esquerdo, pé direito, ombro esquerdo, ombro direito, planador, arma principal, arma secundária, lanterna, e um osso de segurar. Cada osso é um volume com offset. Armadura é outro volume unido por cima do corpo nu (`mesh_chest` une `armor.empty` com a peça). Planador, arma e lanterna ficam para depois.

Não há osso de braço nem de coxa. O volume do ombro faz o papel do braço de cima, e a mão fica pendurada abaixo dele. A calça cobre quadril e pernas, e o vão entre as pernas é modelado dentro desse volume.

### Formato dos volumes **(escolha nossa)**

Sem `.vox`, os volumes são escritos à mão num formato de texto legível, um arquivo por volume. Cada camada Z é uma grade ASCII, de baixo para cima, com legenda:

| Caractere | Significado |
| --- | --- |
| `.` | vazio |
| `S` | `Skin` |
| `L` | `SkinLight` |
| `D` | `SkinDark` |
| `W` | `EyeWhite` |
| `e` | `EyeLight` |
| `E` | `EyeDark` |
| `h` | `Hair` |
| `g` | cinza que recebe `recolor_grey` (sobrancelha, roupa) |
| `o` | oco: apaga a célula de baixo na união |
| `!` | protegido: não pode ser apagado |
| `c` | cor fixa da peça (túnica, por exemplo), definida no cabeçalho do arquivo |

O cabeçalho do arquivo diz o tamanho e o offset. Um carregador lê esse texto e gera o volume. Isso deixa o volume revisável sem renderizar.

### 6a. Uma cabeça

Uma espécie, um tipo de corpo, um cabelo, sem barba. Volumes separados, unidos com as regras acima. Paleta com o índice já apontando para ela.

A cabeça tem de 14 a 18 voxels de largura. Menor que isso o rosto some.

- crânio de pele, com material `Skin`, `SkinLight` na testa e `SkinDark` debaixo do nariz e da boca;
- olhos num volume próprio, uma célula à frente da pele. Cada olho tem 4 de largura e 3 de altura: branco, íris (`EyeLight` / `EyeDark`) e uma célula de brilho branco. Os dois olhos não se encostam. O nariz ocupa o vão e sai duas células para a frente. Sobrancelha em cinza no mesmo volume dos olhos, pintada com a cor do cabelo;
- boca: uma linha escura, uma célula à frente, com canto levemente abaixo do centro;
- orelha nas laterais;
- um cabelo que usa célula oca para cortar o crânio.

Teste, com a câmera de frente e de lado, a cabeça ocupando boa parte da imagem.

- Dá para apontar dois olhos, a sobrancelha, o nariz, a boca e a orelha.
- O cabelo corta o crânio. Não flutua por cima.
- Trocar a pele não pinta o olho nem o cabelo. Trocar o cabelo repinta a sobrancelha.
- Um bloco liso com dois pontos desenhados por cima é falha. Pare e refaça o volume.

### 11a a 11e.3. Refinamento do personagem

O estudo de 11a.1 compara A, B e C. Em **11a.2**, redesenhe os volumes do Modelo D numa prévia 3D isolada no Godot. Compare a figura atual e D de frente, perfil, costas e na câmera de exploração. Registre a escolha visual e as medidas antes de 11b. Consulte a [direção artística](docs/DIRECAO-ARTISTICA.md).

A [ficha B.1](docs/etapas/B.1.md) detalha a anatomia compacta com mãos flutuantes em 11b, o rosto minimalista e o cabelo em camadas em 11c, a animação independente das mãos em 11d, a revisão visual em 11d.1 e os pontos de encaixe para equipamentos futuros em 11e. Os critérios de 6a e 6b descrevem a figura inicial. Para o Modelo D, a separação entre mãos e mangas é intencional.

### 11d.1 — Recuperar o visual da 11b

Restaurar o rosto, os olhos compactos e a franja assimétrica da [régua de 11b](jogo/testes/etapa-11b/regua.png). Manter a nuca, a gola e as orelhas de 11c e a animação independente dos punhos de 11d. Investigar o alongamento percebido no F5 conforme a [direção artística](docs/DIRECAO-ARTISTICA.md). Registrar a comparação e parar antes de 11e.

### 11e.1 — Refinamento da silhueta facial

Usar a 11e como controle. Recuar as mechas laterais para revelar orelhas e bochechas, acentuar a diagonal da franja, elevar uma mecha no topo e testar uma boca curta. Preservar crânio, posição e tamanho dos olhos, corpo e câmera. Comparar as vistas da [ficha B.1](docs/etapas/B.1.md) antes de considerar mudanças adicionais.

### 11e.2 — Reestruturação artística do cabelo

Substituir as curvas da 11e.1 por camadas voxel desenhadas à mão. Arredondar o topo em degraus, separar as mechas da franja, recuar as laterais e esculpir a nuca em níveis. Preservar o rosto, o corpo, os movimentos e a câmera. Comparar com a 11e.1 e parar.

### 11e.3 — Equilíbrio final da silhueta

Avaliar a relação entre cabeça e ombros, o destaque das orelhas e os chanfros dos punhos. Testar proporções isoladamente conforme a [direção artística](docs/DIRECAO-ARTISTICA.md). Só então avaliar o enquadramento. O autor aprovou a [figura da 11e.3](jogo/testes/etapa-11e.3/regua.png) como referência para as próximas etapas.

Preserve a exploração pelo F5 e compare o personagem na floresta e na margem do lago. A fase B.1 termina em 11e.3. A expansão das opções de aparência continua em 18a, com a interface de criação em 18b e a escolha independente de classe em 18c.

### 18a. Variações

Três espécies com nomes seus. Não use os nomes do Veloren. Cada espécie tem dois tipos de corpo. O que muda entre elas é o volume: largura do queixo, altura, orelha, comprimento do pescoço e da perna. Numa espécie a orelha passa do topo do crânio e afina. Em outra o crânio é mais largo e mais baixo. Um fator de altura por espécie, como o `scaler()`, pode existir por cima, mas esticar o mesmo bloco com uma escala não conta como espécie.

- quatro cabelos que mudam o contorno visto de lado: raspado, franja que não cobre o olho, longo descendo atrás do pescoço, coque. Pelo menos um deles usa célula oca;
- três barbas: nenhuma, curta no queixo, cheia descendo ao peito.

Paletas, não um seletor solto de RGB como única opção. No mínimo quatro peles, seis cabelos e quatro olhos, guardados por espécie.

Teste: uma grade de imagens com as três espécies, os dois tipos de corpo, os quatro cabelos e as três barbas, de frente e de lado.

- Trocar o cabelo muda a silhueta, não só a cor.
- Trocar a espécie muda a proporção.

### Seis modelos predefinidos de aparência (18a)

Cada modelo reúne opções editáveis da figura modular. Usar o Modelo D como referência de proporções e criar desenhos originais. As roupas abaixo descrevem o visual inicial. Cada modelo aceita todas as classes de 18c.

| Modelo visual | Cabelo | Vestuário |
|---|---|---|
| Aventureiro | Roxo | Túnica turquesa, cinto e botas de couro |
| Patrulheiro | Loiro | Túnica verde e faixa de couro |
| Ladino | Preto | Roupa escura com detalhes de couro |
| Mago | Branco | Manto roxo com acabamento dourado |
| Guerreiro | Ruivo | Armadura vermelha |
| Paladino | Castanho | Armadura azul com detalhes dourados |

### Corpo (6b) e tela de criação (18b)

Ossos da primeira versão: cabeça, peito, calça, duas mãos, dois pés, dois ombros. Mãos e pés são volumes pequenos de pele, não o mesmo cubo do braço. As pernas têm um vão entre si, dentro do volume da calça. O ombro desce como braço e não fica colado no tronco. A túnica usa outra cor e cobre o peito, unida por cima do corpo como a armadura faz. Altura total de uns 25 voxels (seção "Escalas").

Em 18b, permitir começar por um dos seis modelos ou montar a figura manualmente. O jogador pode aceitar o visual sugerido ou editar espécie, corpo, cabelo, barba, olhos, cores de pele, cabelo e olhos e vestuário visual. Preservar o nome ao trocar de modelo. Atualizar a prévia a cada alteração.

Teste, com a câmera a uns três metros, de frente e de lado.

- Em 6b, distinguir cabeça, tronco, braços, mãos, pernas e pés. Em 18b, verificar a correspondência com a anatomia validada em 11e, inclusive o espaço entre mãos e mangas.
- Trocar a espécie na tela muda a figura inteira.
- Personagem feito de cinco caixas é falha.

### 18b.1. Encaixe da cabeça da Silvane

Reduzir o pescoço de duas para uma célula de desenho e ampliar a largura de oito para dez. Elevar as laterais da gola, sombrear o contato sob o queixo e recolher as mechas que aparecem na frente. Preservar rosto, orelhas, pernas, mãos e animações. Comparar frente, perfil e costas nos dois corpos em Criacao.tscn pelo F6. Conferir Vareli e Brumor como controles e testar a entrada no mundo.

### 18b.2. Caminhada e laboratório de animação

Reformular a caminhada das três espécies. Interpolar contato direito, passagem, contato esquerdo e passagem oposta, incluindo absorção de impacto e elevação. Articular pernas a partir do quadril, inclinar as botas durante o contato e a saída, levantar o pé livre e coordenar ombros e mãos flutuantes em oposição às pernas. Manter cabeça estável, tronco com balanço discreto e pé apoiado sem deslizar. Preservar velocidade e colisões.

Criar cena permanente de laboratório pelo F6. Alternar os seis personagens, comparar animação anterior e nova de frente, perfil e costas, pausar, avançar quadro a quadro e ajustar velocidade. Exibir caminhada e corrida existente. Conferir apoio, folga das mãos, transição ao repouso e degraus na exploração. Os ângulos sugeridos de 25° a 35° nas pernas, 10° a 20° nas botas e 20° a 30° nos ombros são hipóteses para ensaio.

### 18b.3. Corrida e transições

Ajustar a passada às pernas das três espécies nos dois corpos. Dar à corrida maior amplitude, inclinação do tronco, elevação dos pés, ação das mãos e breve suspensão. Suavizar aceleração e desaceleração com Shift. Conferir no laboratório e no mundo a passagem entre repouso, caminhada e corrida, mantendo 4 e 8 blocos/s, salto, pouso, degraus, câmera e natação. Repetir testes de apoio e desempenho antes da escolha de classe.

### 18c. Classe e equipamento inicial

Validada na fase-d. [Como testar no F6](jogo/PROJETO.md#18c--classe-e-equipamento).

Apresentar a escolha de classe em um passo próprio. Embora os nomes coincidam com os modelos visuais, a seleção de classe é independente. Um jogador pode começar com o visual de Mago, escolher Patrulheiro e entrar no mundo de manto roxo com um arco.

| Classe | Equipamento inicial |
|---|---|
| Aventureiro | Espada |
| Patrulheiro | Arco |
| Ladino | Duas adagas |
| Mago | Cajado |
| Guerreiro | Machado |
| Paladino | Espada e escudo |

Ao alternar classes, atualizar o equipamento na prévia e preservar todas as edições de aparência. Ao voltar à aparência, preservar a classe. Aplicar o conjunto escolhido uma única vez ao confirmar a criação. Conferir os encaixes de 11e, inclusive nas duas mãos do Ladino e do Paladino.

A ficha da [fase D](docs/etapas/D.md) define os testes e a integração posterior com inventário e salvamento. Habilidades, ataques, animações de combate e progressão por classe dependem das decisões de gameplay registradas na [visão do jogo](docs/VISAO-DO-JOGO.md).

### 18c.1. Armas, empunhaduras e repouso

Modelar gumes, espessura, relevos e cabos em voxel. Alinhar cada punho flutuante ao cabo em três dimensões. Em repouso, apontar a espada para frente e para baixo, inclinar o arco ao lado do corpo e diferenciar as alturas e inclinações das duas adagas. Manter o cajado próximo da vertical, o machado baixo e o escudo adiantado. Validar frente e perfil em Criacao.tscn pelo F6, os 36 pares, a distância ao chão e a troca de classe sem deslocamento acumulado.

### 18c.2. Equipamentos em movimento

Integrar o equipamento à respiração, caminhada, corrida e salto. Recolher os itens nas costas na natação e restaurar cada empunhadura ao sair da água. Incluir as seis classes no Laboratorio.tscn pelo F6. Conferir transições em câmera lenta e na exploração, inclusive duas mãos, mochila, retorno ao repouso e ausência de duplicação. Manter ataques, guarda, combos e bloqueios para combate futuro.

## Interação — 19

Na exploração, mirar e pressionar E examina um elemento próximo da paisagem. O protótipo informa o tipo, as coordenadas e a altitude do bloco, sem modificar o mundo. A câmera e o personagem precisam ver o alvo, com alcance de quatro blocos a partir do personagem. [Teste da etapa 19](jogo/PROJETO.md#19--examinar).

## Inventário e coleta — 20

Na exploração, F coleta uma fruta por arbusto ou uma erva por tufo visível ao alcance da etapa 19. I abre a bolsa e mostra o conjunto inicial e as pilhas de recursos. Consumir reduz a pilha em uma unidade. O limite provisório é de 20 por recurso, separado dos equipamentos. Coleta e consumo duram uma sessão. [Controles e validação](jogo/PROJETO.md#20--inventário-e-coleta).

## Criatura — 21

O [Brumelo](jogo/PROJETO.md#21--brumelo) é um quadrúpede original que passeia em solo firme, observa a aproximação do jogador e tenta se afastar. O teste cobre colisão e comportamento simples perto do início da exploração. A etapa 22 amplia esse comportamento.

## 22 — Um amigo na floresta

Encontrar o Brumelo, descobrir seu alimento preferido, colher uma fruta em um arbusto com F e oferecê-la com G. O primeiro vínculo consome uma fruta e transforma o mesmo animal em companheiro. Mostrar instruções, conclusão e mudança visual. Permitir coleta anterior ao encontro. Verificar a jornada na cena principal sem teleporte nem criação artificial de itens. [Controles e teste](jogo/PROJETO.md#22--um-amigo-na-floresta).

A etapa 23 mantém o vínculo e o progresso ao salvar. Na 24, a estrada liga o início à praça de um povoado gerado pela semente. Quatro moradias e a casa de Nara têm interiores acessíveis. Nara orienta a missão do Brumelo e reconhece o vínculo. A missão da 22 continua jogável sem depender do povoado.

## 23 — Persistência local

Salvar com P ou pelo inventário. F5 retoma a última gravação válida. A semente e a versão do gerador permitem reconstruir o mapa. O arquivo registra posição, câmera, nome, aparência, classe, equipamento, recursos, plantas colhidas, encontro e vínculo com o pet. Rejeitar incompatibilidades sem sobrescrever. [Controles e testes](jogo/PROJETO.md#23--salvar-e-continuar).

## Árvores — 8 a 10 e 16c

### O que o código faz

`apply_trees_to` não instancia um modelo da engine. Para cada coluna do chunk, decide se ali passa uma árvore e escreve blocos de madeira ou folha no canvas do terreno.

Há dois jeitos de obter o bloco. `TreeModel::Structure` lê um modelo pronto. Esses modelos estão em `assets` e não podem ser copiados. `TreeModel::Procedural` usa `ProceduralTree`. É esse o caminho.

`ProceduralTree::generate` faz o seguinte.

- O tronco começa um pouco acima da origem (`trunk_radius * 0.25 + 3` no eixo Z) para a raiz aparecer.
- A direção inicial é quase para cima: o componente Z vale 10 e X/Y são um aleatório entre -1 e 1, depois normaliza.
- `add_branch` cria um segmento de reta. Madeira é a distância até o segmento menor que o raio. Se `branch_child_radius_lerp` está ligado, o raio interpola do pai para o filho ao longo do segmento.
- Folha só existe no último nível (`depth == max_depth`). O raio é um sorteio em `leaf_radius` mais `leaf_radius_scaled` ponderado pela posição do galho no pai. O teste é uma bola ao redor do segmento, com o eixo Z dividido por `leaf_vertical_scale`. Raio zero nos níveis de cima. Por isso a copa não é um cubo espetado no poste: ela nasce na ponta dos galhos.
- Enquanto `depth < max_depth`, nascem filhos. A quantidade vem de `splits`. O ângulo em volta do pai usa o passo áureo (`TAU * 0.618`) para não empilhar galho do mesmo lado. A posição ao longo do pai vem de `split_range`; `proportionality` decide se essa posição é sorteada (0) ou distribuída por igual (1). A direção do filho interpola entre “sair para o lado” e “seguir o pai”, com peso `straightness`. Valor negativo faz o galho pender para longe do pai. Comprimento do filho = comprimento do pai × `branch_child_len`, corrigido por `branch_len_bias`: com bias positivo, galho que nasce mais embaixo no pai sai mais longo. Raio do filho = raio do pai × `branch_child_radius`.
- Quatro raízes saem da base, com componente Z negativo, comprimento `trunk_len * 0.75` na caixa e um segmento visível mais curto.

As três configs que importam, na ordem de grandeza do fonte (escala 1):

| Config | Tronco | Filhos | `straightness` | `max_depth` | Folha | Forma |
| --- | --- | --- | --- | --- | --- | --- |
| `oak` | comprimento 11, raio 1,5 | 4 a 6 por nível; 0,75 do comprimento e do raio | 0,3, até 0,6 com árvores apertadas | 4 | raio 2 a 2,5, `leaf_vertical_scale` 1 | copa redonda feita de várias bolas nas pontas |
| `pine` | comprimento ~32, raio 1,25 | ~34 galhos num nível só, curtos (`0.3 / scale`), raio de filho 0 | -0,25 | 1 | raio ~2 mais `leaf_radius_scaled` 1,5, `leaf_vertical_scale` 0,3, `branch_len_bias` 0,75 | cone: galhos de baixo mais longos e com mais folha, pendendo |
| `dead` | comprimento 9, raio 2 | 2 a 3 por nível; 0,9 do comprimento, 0,7 do raio | 0,35 | 3 | raio quase 0 | só galho |

O pinheiro não é um carvalho mais reto. É outra topologia: tronco alto, um nível, muitos galhos curtos. Madeira do carvalho em torno do marrom `(90, 45, 15)`, do pinheiro `(90, 35, 15)`, da morta `(55, 34, 32)`. Entregue as três como configs com nomes seus e números calibrados por você.

Escala por árvore: o carvalho multiplica a escala por `0.8 + aleatório² * 0.5`, então árvores vizinhas saem de tamanhos diferentes.

A espécie da floresta (`ForestKind`) escolhe a config. No Veloren a lista inclui carvalho, pinheiro, cedro, baobá, acácia, mangue e outras. `make_forest_lottery` monta, por posição, um sorteio ponderado: cada espécie tem uma afinidade com o ambiente da célula (temperatura, umidade, perto da água), multiplicada por um ruído largo por espécie, para formar manchas. A semente da posição escolhe no sorteio. A primeira versão precisa de três espécies. O tipo sai do ambiente e de um ruído, não de um sorteio único para o mapa inteiro.

A posição não é uma grade de postes. O Veloren usa um gerador de pontos com célula e semente local (`structure_gen`). `tree_valid_at` recusa o ponto debaixo d'água, perto demais da água (menos de 8 blocos), perto de caminho (menos de 12) ou em cima de túnel. Depois, um hash da semente local é comparado com `tree_density`: só passa se for menor. **(escolha nossa)** Recuse também encosta muito íngreme.

Cor da folha: cada `ForestKind` tem um tipo de folha com uma lista de faixas de cor (início e fim). A semente da árvore escolhe a faixa. A cor de cada bloco é a interpolação nessa faixa por `0.8 * aleatório da árvore + 0.2 * aleatório do bloco`: cada árvore tem seu tom, com leve variação por bloco. No procedural do Veloren a bola de folha é sólida. **(escolha nossa)** Abra buracos na copa com um teste de hash por célula, para a bola não ficar maciça.

Maçã ou equivalente é um bloco raro pendurado no galho, não um requisito da primeira imagem.

### O que entregar

Uma função `arvore(semente, config) -> blocos` e a escrita desses blocos na grade do terreno, no chão, com a base enterrada o suficiente para a raiz aparecer. Uma configuração em 8, três ao concluir 9. Aplicar os testes conforme cada espécie entrar. Duas sementes lado a lado não podem sair iguais.

Teste.

- Dá para separar tronco, galho e copa.
- O tronco é mais grosso na base do que na ponta.
- No carvalho, há galhos em pelo menos três níveis, saindo para lados diferentes.
- A copa tem buraco e não é um cubo.
- O pinheiro tem silhueta de cone, mais alta que larga.
- A árvore morta é galho sem copa.
- Duas árvores da mesma config, com sementes diferentes, têm tom de folha e tamanho diferentes.
- Um poste marrom com um bloco verde em cima é falha.

## Mapa — 12a a 15 e 17

### O que o código faz

`World::generate` em `world/src/lib.rs` faz, nesta ordem: cria um `Index` com a semente, gera `WorldSim`, gera civilizações em cima do sim, roda `sim2::simulate` (economia dos sítios) e gera spots. Civilização e economia ficam fora desta etapa. O mapa jogável começa no `WorldSim`.

`WorldSim::generate` cria um `GenCtx` de ruídos a partir de um RNG derivado da semente. O fonte comenta que a ordem de criação não deve mudar, porque muda o mundo. A lista abaixo mostra os papéis, **não** a ordem real; o `GenCtx` também cria ruídos que hoje não são usados, só para manter a ordem:

- `alt_nz`: altitude do continente, muitas oitavas;
- `chaos_nz`: quanto o relevo é agitado;
- `hill_nz`: morro médio;
- `temp_nz`: temperatura de base;
- `humid_nz`: umidade de base;
- `small_nz`: aspereza fina;
- `rock_nz` e `tree_nz`: rocha e árvore;
- `turb_x_nz` e `turb_y_nz`: empeno, duna, chão de floresta;
- `structure_gen`: pontos candidatos a árvore;
- `uplift_nz` e `rock_strength_nz`: soerguimento e dureza da rocha, usados pela erosão;
- `river_seed`: campo aleatório dos rios.

No Cubetuzas, use os domínios de semente da arquitetura e documente a ordem das dependências.


A altitude de trabalho é esse ruído, com o caos aumentando morro. O mar está em `CONFIG.sea_level` (140 no jogo deles). Use o nível da seção "Escalas" em todo o pipeline.

A erosão completa fica para depois. Para a primeira versão, identifique oceano e costa, resolva bacias e extravasores, direcione a drenagem sem ciclos e só então acumule fluxo. A ficha C detalha os testes. Lagos admitem superfície plana. Rios devem descer ou manter o nível até a saída.

Uniformização. Converta altitude terrestre, fluxo, temperatura e umidade de base em postos normalizados antes de combinar. Para N > 1, divida a média dos índices empatados por N − 1. Para um único valor use 0,5. O Veloren usa também `cdf_irwin_hall` na combinação. A correlação entre campos e a ordem das regras ainda afetam a distribuição. Verifique as proporções por semente.

Temperatura, em `SimChunk::generate`: combina a temperatura uniformizada, o inverso da altitude uniformizada e um ruído largo de rocha, e remapeia para perto de -1..1. Lugar alto fica frio. Os pesos no fonte são `[1, 2, 1]` para essas três entradas.

Umidade: combina a umidade uniformizada, o fluxo uniformizado e uma constante, pesos `[1, 1, 0.75]`. Em seguida evapora onde a temperatura passa de `tropical_temp` (0,4): quanto mais quente, menos umidade.

Depois da erosão o Veloren ainda empena a altura com duna (só no calor) e com solo (mais forte onde há árvore e umidade). Rio e lago não recebem esse empeno, para a água não correr morro acima.

A tabela de `get_biome` descreve a referência. Recalibre os limites para os intervalos locais. Em particular, altitude acima de 500 é inalcançável em 160 níveis.

| Condição | Bioma |
| --- | --- |
| rio oceano | oceano |
| rio lago | lago |
| `temp < snow_temp` (`-0.8`) | neve |
| altitude > 500, caos > 0.3, densidade de árvore < 0.6 | montanha |
| `temp > desert_temp` (`0.8`) e `humidity < desert_hum` (`0.15`) | deserto |
| densidade de árvore > 0.65, umidade > 0.65, temp > 0.45 | selva |
| umidade 0.05..0.55 e temp 0.3..1.6 | savana |
| umidade 0.2..1.4 e temp -0.7..-0.3 | taiga |
| densidade de árvore > 0.4 | floresta |
| resto | grama |

Os números são a referência de quais grandezas se separam. Pode calibrar os seus. A altitude 500 é na escala deles: converta para a sua. Não pode colapsar tudo num verde só.

Densidade de árvore: zero debaixo d'água; no seco, um ruído de árvore cresce com a umidade acima de um mínimo (`MIN_TREE_HUM = 0.15` no fonte) e é limitada por temperatura muito baixa. Deserto fica sem árvore porque a umidade não chega no mínimo.

`SimChunk` também guarda `basement` (fundo de rocha), `water_alt`, `downhill`, `rockiness`, `forest_kind`, `river`, `cliff_height`. O chunk 3D lê isso. Não jogue fora na hora de desenhar o mapa.

### O que entregar

Uma imagem de 256×256 células (seção "Escalas"). Cada célula mostra o bioma. Rios e lagos aparecem como água ligada, descendo, não como mancha de ruído azul. Neve nos altos. Deserto onde é quente e seco. Floresta onde é úmido. Costa onde a terra encontra o mar.

Ao lado, os mesmos dados em três mapas crus: altura, temperatura, umidade. Serve para ver se o bioma saiu das regras ou de um `if` único.

Junto, uma contagem de células por bioma, em texto.

Teste.

- Dá para apontar costa, morro, neve, deserto, floresta e um rio que chega no mar ou num lago.
- Nas sementes de referência, nenhum bioma de terra passa de metade das células de terra.
- Duas sementes geram dois mapas diferentes.
- A mesma semente gera o mesmo mapa. Verifique por código: gere duas vezes, calcule um hash dos dados e compare. Escreva o resultado.
- Um tapete verde, ou água em pó no meio do morro sem ligação, é falha. Não comece o chunk.

## Integração — 16a a 16c

### O que o código faz

O `SimChunk` é grosso: uma amostra por célula do mapa. O detalhe por bloco está em `ColumnSample` (`world/src/column.rs`): altura já com empeno, cor da superfície, cor do subsolo, cor da pedra, densidade de árvore, tipo de floresta, gradiente, neve, penhasco, distância da água. A coluna interpola os valores das células vizinhas, então não há degrau na borda de uma célula. Por isso um chunk de grama não é um plano de uma cor. Encosta vira rocha. Perto da água vira areia. Alto e frio ganha neve. O subsolo é outra cor, visível na barranca.

`generate_chunk` faz isto:

1. Acha a base Z do chunk. Fora do mapa, devolve um chunk vazio de borda.
2. Preenche o miolo de pedra e o resto de ar.
3. Para cada coluna `(x, y)` do chunk, pergunta o sampler com cache Z e escreve os blocos entre o mínimo e o máximo.
4. Abre um `Canvas` e aplica layers, nesta ordem, cada uma atrás de um interruptor em `Features`: trilhos, cavernas, cavernas menores, pedras, arbustos, árvores, scatter (detalhe solto), caminhos, spots.
5. Sítios (povoado, masmorra) renderizam por último, por cima do terreno.
6. O suplemento do chunk lista entidades para nascer (bicho, waypoint), separado dos blocos.

A primeira versão liga só o sampler de coluna, pedra solta e árvore. Caminho, caverna e povoado entram em etapas posteriores, na mesma ordem: nunca árvore antes da coluna, nunca povoado antes do terreno.

Pedra solta (`layer/rock.rs`) é um volume pequeno e irregular de rocha na superfície, com variação de tamanho. Arbusto é menor que árvore e não tem o tronco de comprimento 11. Scatter é flor, graveto, tufo. São blocos ou sprites no chão, poucos, regidos pela umidade. Sem eles o chão parece pintado.

Cores. A superfície varia com um ruído curto em volta da cor do bioma. Areia, terra, grama, grama escura, rocha, rocha musgosa e neve são materiais diferentes. Encosta íngreme (`gradient` alto ou `cliff_height` > 0) usa rocha mesmo no bioma de grama. Dois ou três blocos abaixo da superfície usam a cor de subsolo. Abaixo disso, pedra, com `stone_col` variando devagar para o fundo não ser um cinza único.

Água é bloco translúcido no nível `water_alt`, não um plano infinito desligado do mapa. Rio cava e abaixa esse nível ao longo do fluxo. Lago enche a bacia.

### O que entregar

Um pedaço jogável de 128×128 blocos (32×32 células), lido do mapa da etapa 15, com a mesma semente. **(escolha nossa)** Interpole bilinearmente os campos contínuos. Preserve categorias e canais conforme a arquitetura.

Escolha a janela olhando o mapa 2D: ela precisa conter costa e um rio. Se uma janela só não mostrar os contrastes do teste, gere duas ou três janelas. Desenhe o retângulo de cada janela sobre a imagem do mapa e salve junto.

O personagem de 6b e 7 em pé numa clareira, na escala da seção "Escalas", para comparar com as árvores. Árvores de 8 a 10 só onde a densidade e o bioma permitem, com sementes locais diferentes. Algumas pedras e tufos.

Teste.

- Andar mostra subida, descida, barranca e costa.
- A grama não é um único RGB.
- Deserto não tem carvalho. Neve não tem selva.
- Árvores são indivíduos, não uma grade.
- O rio do mapa 2D continua visível no 3D.
- O personagem tem uns 2 blocos de altura e fica bem menor que o carvalho.
- Plano de uma cor, ou árvore de cilindro, é falha.

### 16b.1 — Refinamento da locomoção

Encurtar a passada do Modelo D, integrar corrida com Shift e suavizar as transições. Usar 4 e 8 blocos por segundo e ciclos de 16 e 22 voxels como referência. Diferenciar braços, inclinação e contato dos pés sem alterar a anatomia aprovada. Conservar o impulso horizontal ao saltar. Validar no F5, inclusive em degraus e emendas, e repetir as medições de exploração. Stamina fica fora da etapa.

### 16b.2 — Câmera de exploração

Preservar a orientação escolhida pelo mouse, permitir órbita baixa e superior, oferecer zoom pela roda e amortecer degraus e saltos. Encurtar a distância diante de obstáculos e recuperá-la suavemente. Preservar V, mapa e locomoção. Medir variação vertical e tempo de quadro separadamente.

### 16b.3 — Física aquática

Distinguir terra, água rasa e natação pela imersão. Reduzir velocidade no raso, amortecer a queda e flutuar com a cabeça fora da água em repouso. Usar WASD para nadar, Espaço para subir e sair pela margem, Ctrl para mergulhar e Shift para acelerar. Verificar colisão e saídas de rios profundos sem depender de salto no fundo.

### 16b.4 — Animação e visão aquática

Inclinar o corpo e alternar mãos e pernas ao nadar. Fazer transições suaves entre caminhada, flutuação e mergulho. Adaptar câmera e visibilidade ao cruzar a superfície. Preservar a aparência e o controle em terra. Oxigênio, afogamento, correnteza e stamina ficam para decisões futuras.

## Conteúdo da fase D e expansões opcionais

A ficha D define as entregas 18a a 24. Os itens abaixo são referências temáticas. Cavernas e erosão avançada são expansões opcionais. Caminho e povoado cabem em 24 e a criatura em 21.

- Caverna. `layer/cave.rs` cava vazio dentro da pedra, com boca na superfície onde `surface_entrances` marca. A boca aparece no mapa como marcador. Não é um buraco quadrado sem ligação.
- Caminho. `apply_paths_to` achata e troca o bloco ao longo de uma curva já guardada no sim. O caminho liga dois pontos. Não é uma faixa reta de textura.
- Povoado. `world/src/civ` escolhe sítios em cima do sim (cidade de tamanho médio vira bom começo de jogo; sítio que não é assentamento recebe nota zero em `World::get_map_data`). `world/src/site` desenha os lotes no canvas no fim de `generate_chunk`. Cada casa é volume de bloco, com chão, parede e telhado de materiais diferentes. Um cubo oco com um retângulo de porta já é casa. Uma caixa sem vão não é.
- Criatura. O mesmo esquema da figura: índices em `common/src/comp/body/`, volumes por osso. Não é um bloco único com patas de cilindro.
- Erosão no nível do `erosion.rs`, se o rio da etapa 13c ainda parecer vala. Até lá, o fluxo encosta-abaixo fica.

Rede, contas e economia simulada ficam fora da demonstração. O salvamento local entra em 23.

## Falhas que encerram a entrega

Corrija o item afetado e repita os testes pertinentes antes de aprovar.

- Terreno feito com `PlaneMesh` ou com uma caixa esticada.
- Árvore feita de cilindro e esfera, ou de um cubo verde sobre um cubo marrom.
- Pinheiro que é o mesmo carvalho com outra cor.
- Personagem feito de cinco caixas, olho pintado na textura da cabeça, ou olho que não sai da superfície.
- Uma cor de tinte aplicada no corpo inteiro, de modo que o olho muda quando a pele muda.
- Personagem do tamanho de uma árvore, ou cabeça medida em blocos do terreno.
- Bioma escolhido por altura só, sem umidade e sem temperatura.
- Limiares de bioma aplicados em ruído cru, sem uniformização.
- Rio que sobe, forma ciclo ou perde conexão com o destino.
- RNG global do motor em qualquer parte da geração.
- Mapa de milhares de células de lado na primeira execução.
- Arquivo do clone `veloren/` copiado para a pasta do jogo.
- Teste declarado como aprovado sem a imagem ter sido gerada e aberta.
- A etapa seguinte começou sem a imagem do teste.

## Relatório no fim de cada entrega

Seguir a [divisão dos testes](docs/DESEMPENHO.md#divisão-dos-testes). Na E, registrar uma vez por bloco as verificações técnicas realizadas. Para os testes do autor, entregar apenas o roteiro curto e registrar a validação pendente. Os itens abaixo se aplicam às verificações efetivamente realizadas.

- Identificador, resultado geral e arquivos alterados.
- Ambiente, comandos, parâmetros e sementes usados.
- Resultado por critério funcional e evidências visuais com caminhos dos PNGs abertos.
- Medições, comparação com a referência e regressões executadas.
- Itens não verificados, falhas e trabalho que permanece fora do escopo.

Use “passou”, “falhou” ou “não verificado” por critério. Atualize o estado e pare. Não declare aprovação com evidências obrigatórias pendentes.

## Exemplos para conversas futuras

> Leia AGENTS.md e ROTEIRO-IA.md. Execute apenas 0 da fase A. Mostre o diagnóstico renderizado e os comandos reproduzíveis. Pare antes da grade voxel.

> Leia o estado atual, o PROJETO.md e a ficha C. Execute apenas 13b se 13a estiver aprovada. Mostre o mapa de fluxo, a verificação de ciclos e as regressões.
