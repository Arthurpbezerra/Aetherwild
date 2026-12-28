# Fase D.4 — Movimentação e preparação para o combate

**24w executada após a [D.3](D.3.md).** Aguardando avaliação antes da 24x. Usar as contribuições da análise de Claude e das ressalvas sobre cadência, animação, controles e compatibilidade como hipóteses. O escopo termina antes de ataques, dano ou inimigos. Executar uma entrega por pedido.

## Referência de movimento

[Corpo.cs](../../jogo/Exploracao/Corpo.cs) usa 4 blocos/s para caminhada e 8 para corrida. Em [Passada.cs](../../jogo/Figuras/Passada.cs), o ciclo básico da corrida tem 22,8 voxels de figura. Com 11 voxels por bloco, dois passos por ciclo e proporção 1, a frequência estimada é 8 × 11 × 2 / 22,8 ≈ 7,7 passos/s. [Avatar.cs](../../jogo/Figuras/Avatar.cs) ajusta a proporção pelo comprimento das pernas. Medir também as variantes.

A sensação de lentidão pode vir do deslocamento, da frequência dos passos ou da câmera. Aumentar só a velocidade acelera também o ciclo. Aumentar velocidade e comprimento na mesma proporção mantém a cadência. Para isolar causas, mudar uma variável de cada vez.

## Entregas e critérios de aceitação

| Etapa | Trabalho delimitado | Evidência para aceitar |
|---|---|---|
| 24w | Estabelecer a referência sem alterar o controle. Usar F5 e [Laboratorio.tscn](../../jogo/Laboratorio.tscn) pelo F6. | Em piso plano, cronometrar um trecho conhecido em velocidade estabilizada. Registrar passos/s, distância por ciclo, arranque e parada. Inspecionar contato, passagem, deslizamento dos pés e mãos de perfil e por trás. Repetir com e sem equipamento. |
| 24x | Ensaiar primeiro cadências diferentes a 8 blocos/s. Só depois comparar outra velocidade se desejada. Manter câmera e percurso iguais. | Apresentar referência e variantes com métricas e controles de comparação. Registrar a preferência do autor, inclusive se mantiver o original. Deixar decisão sobre Shift, terceiro ritmo ou variação de campo de visão em aberto até a escolha. |
| 24y | Integrar apenas o ajuste escolhido. Preservar o Modelo D, as proporções e a independência entre aparência e classe. | Verificar os seis modelos, extremos de perna, mãos livres, armas e escudo no laboratório. No F5 testar curvas, rampas, degraus, salto, câmera, pet, natação, mergulho e recuperação dos itens. Comparar com 24w. |
| 24z | Inventariar teclas e decidir se cabe ensaio de deslocamento evasivo. Rolamento e dash são opcionais e dependem de pedido explícito. | Registrar teclas, prioridade e cancelamento. Se não houver esquiva escolhida, encerrar com o mapeamento e as decisões. Se autorizada, testar a ação escolhida junto a paredes, desníveis e água, sem atravessar sólidos, deslocar a câmera abruptamente ou prender a pose. |
| 24z.1 | Consolidar as regressões e registrar o que está decidido e pendente para E. | Validar exploração, laboratório, retorno à locomoção, troca de câmera, equipamento, pet e partida reaberta. Documentar diferenças de ritmo, custos e controles livres. Parar antes da E. |

## Cuidados de integração

- Preservar por padrão Shift para correr, Espaço para pular ou subir e Ctrl para mergulhar. Mapear também 1–6, R, V, E, F, G, I, P, M, F3, H, K, O, J e B antes de reservar teclas. Avaliar a transferência de atalhos de inspeção para depuração sem remover acessos de teste.
- O salto conserva impulso horizontal. O nado rápido depende da velocidade terrestre e o Brumelo acompanha até 8 blocos/s. Uma corrida mais rápida exige medir separadamente alcance do salto, ritmo aquático e distância do pet. Evitar mudanças indiretas nesses sistemas.
- Se houver deslocamento especial, modelar seu estado e término separadamente do impulso de salto. A divisão do tempo em subpassos usa 32 blocos/s como referência. Isso não garante colisão correta para qualquer curva de velocidade. Medir o pico por subpasso e testar cantos e paredes finas.
- Sprint a 11 blocos/s, alteração do campo de visão, stamina, invulnerabilidade, mira assistida ou travada e regras por classe permanecem hipóteses. Nenhuma é pré-requisito para terminar a D.4.

## Proposta para a fase E

A planejar e aprovar separadamente. Primeiro validar um golpe legível antes de expandir para combos, outras armas e habilidades.

1. **Espada no laboratório.** Compor locomoção, ação e aplicação final. Preservar os pivôs existentes, empunhaduras e recolhimento aquático. Testar preparação, janela ativa e recuperação quadro a quadro, com direção de ataque separável do deslocamento.
2. **Alvo de treino no F5.** Comparar arco visível e volume percorrido pela lâmina, incluindo movimento do corpo. Verificar acerto, erro, obstáculo e no máximo um acerto por alvo por golpe simples. Um raio de interação isolado não representa o arco. Definir eventual tolerância após medir a pose.
3. **Um inimigo simples.** Conferir aproximação, reação, leitura do ataque e retorno à exploração. Decidir mira, cancelamento, esquiva e custos antes de ampliá-los. Validar uma segunda arma antes de generalizar um sistema comum.
4. **Compatibilidade.** Antes de persistir vida, habilidades ou recargas, definir valores padrão ou migração, testar um save anterior e impedir perda silenciosa de progresso. Manter as opções gráficas separadas da partida.

Tempos de impacto, alcance por classe, combos e habilidades sugeridos no estudo não são requisitos. O planejamento futuro deve respeitar a [visão do jogo](../VISAO-DO-JOGO.md).

## 24w

Referência em `fase-d.4`, a partir de `7c62ede`. Somente instrumentação de teste e documentação. [Reprodução](../../jogo/PROJETO.md#24w).

**F5 · passou.** [24 percursos](../../jogo/testes/etapa-24w/mundo.log) na rua plana de Vila Cedro, seed 42, origem (397,5 / 715,5), sentido −Y. Seis aparências, mãos livres ou espada e escudo do Paladino, dois ritmos. O teste chama Mover a 60 Hz simulados. Após 24 quadros de estabilização, percorreu 7,998 blocos em 2 s andando ou 1 s correndo. O desvio de 0,002 bloco ficou dentro da tolerância de 0,005. Equipar não mudou o deslocamento nem a cadência medida. Cada ciclo equivale a dois passos.

| Aparência | Passos/s andando | Blocos/ciclo | Passos/s correndo | Blocos/ciclo |
|---|---:|---:|---:|---:|
| Aventureiro | 5,499 | 1,455 | 7,717 | 2,073 |
| Patrulheiro | 5,091 | 1,571 | 7,146 | 2,239 |
| Ladino | 5,499 | 1,455 | 7,717 | 2,073 |
| Mago | 5,287 | 1,513 | 7,421 | 2,156 |
| Guerreiro | 6,248 | 1,280 | 8,770 | 1,824 |
| Paladino | 5,977 | 1,338 | 8,388 | 1,907 |

Caminhada já na velocidade alvo no primeiro quadro. Corrida plena no 15º (250 ms). Ao soltar a direção não houve avanço residual. O peso da passada levou 11 quadros (183 ms) tanto para atingir 1 quanto para retornar a zero. Isso explica por que a pose ainda muda depois da parada física.

**F6 · apoio passou, folga com escudo requer atenção.** [Laboratório](../../jogo/testes/etapa-24w/lab.log), 240 posições por ciclo, 5.760 amostras. Erro máximo registrado de 0,000002 voxel de figura no apoio estabilizado. Na caminhada sempre há um pé apoiado. Na corrida há suspensão em 66 de 240 posições. A passagem mostra o pé livre recuado. Nas vistas de [perfil](../../jogo/testes/etapa-24w/lab-1-1-60.png) e [costas](../../jogo/testes/etapa-24w/lab-1-2-120.png) o escudo reduz o balanço aparente do lado esquerdo. Inspeção visual no Aventureiro, medições nos seis.

Sem equipamento a folga mínima foi positiva. Com escudo, o teste de folga das caixas do punho e da manga esquerda falhou nos seis modelos a 50% do ciclo. Margens de −0,53 a −0,30 voxel andando e −1,18 a −1,13 correndo. O ensaio inicial parou no primeiro alerta. A leitura diagnóstica foi separada para medir todos os casos, mantendo a exigência original de folga nos testes anteriores. As caixas não confirmam interseção dos voxels. Sem correções de pose nesta etapa.

A mesma velocidade produz até 23% mais passos por segundo no Guerreiro que no Patrulheiro. A percepção de conforto depende de avaliação do autor. Nenhuma variante ensaiada.
