# Fase D.4 — Movimentação e preparação para o combate

**24w aprovada após a [D.3](D.3.md).** [24x.1](#24x1) aprovada com caminhada A e corrida D. [24y](#24y) aprovada. [24z](#24z) aprovada. [24z.1](#24z1) aprovada. Usar as contribuições da análise de Claude e das ressalvas sobre cadência, animação, controles e compatibilidade como hipóteses. O escopo termina antes de ataques, dano ou inimigos. Executar uma entrega por pedido.

## Referência de movimento antes da 24y

[Corpo.cs](../../jogo/Exploracao/Corpo.cs) usa 4 blocos/s para caminhada e 8 para corrida. Em [Passada.cs](../../jogo/Figuras/Passada.cs), o ciclo básico da corrida tem 22,8 voxels de figura. Com 11 voxels por bloco, dois passos por ciclo e proporção 1, a frequência estimada é 8 × 11 × 2 / 22,8 ≈ 7,7 passos/s. [Avatar.cs](../../jogo/Figuras/Avatar.cs) ajusta a proporção pelo comprimento das pernas. Medir também as variantes.

A sensação de lentidão pode vir do deslocamento, da frequência dos passos ou da câmera. Aumentar só a velocidade acelera também o ciclo. Aumentar velocidade e comprimento na mesma proporção mantém a cadência. Para isolar causas, mudar uma variável de cada vez.

## Entregas e critérios de aceitação

| Etapa | Trabalho delimitado | Evidência para aceitar |
|---|---|---|
| 24w | Estabelecer a referência sem alterar o controle. Usar F5 e [Laboratorio.tscn](../../jogo/Laboratorio.tscn) pelo F6. | Em piso plano, cronometrar um trecho conhecido em velocidade estabilizada. Registrar passos/s, distância por ciclo, arranque e parada. Inspecionar contato, passagem, deslizamento dos pés e mãos de perfil e por trás. Repetir com e sem equipamento. |
| 24x | Ensaiar primeiro cadências diferentes a 8 blocos/s. Só depois comparar outra velocidade se desejada. Manter câmera e percurso iguais. | Apresentar referência e variantes com métricas e controles de comparação. Registrar a preferência do autor, inclusive se mantiver o original. Deixar decisão sobre Shift, terceiro ritmo ou variação de campo de visão em aberto até a escolha. |
| 24x.1 | Comparar A e D, mantendo caminhada A, com corrida D a 11 blocos/s e tronco a 25°. | Usar o mesmo trecho no F5 e medir no F6 a inclinação, alcance dos pés, cadência e contato. Não integrar uma escolha definitiva. |
| 24y | Integrar apenas o ajuste escolhido. Preservar o Modelo D, as proporções e a independência entre aparência e classe. | Verificar os seis modelos, extremos de perna, mãos livres, armas e escudo no laboratório. No F5 testar curvas, rampas, degraus, salto, câmera, pet, natação, mergulho e recuperação dos itens. Comparar com 24w. |
| 24z | Inventariar teclas e decidir se cabe ensaio de deslocamento evasivo. Rolamento e dash são opcionais e dependem de pedido explícito. | Registrar teclas, prioridade e cancelamento. Se não houver esquiva escolhida, encerrar com o mapeamento e as decisões. Se autorizada, testar a ação escolhida junto a paredes, desníveis e água, sem atravessar sólidos, deslocar a câmera abruptamente ou prender a pose. |
| 24z.1 | Consolidar as regressões e registrar o que está decidido e pendente para E. | Validar exploração, laboratório, retorno à locomoção, troca de câmera, equipamento, pet e partida reaberta. Documentar diferenças de ritmo, custos e controles livres. Parar antes da E. |

## Cuidados de integração

- Preservar por padrão Shift para correr, Espaço para pular ou subir e Ctrl para mergulhar. Mapear também 1–6, R, V, E, F, G, I, P, M, F3, H, K, O, J e B antes de reservar teclas. Avaliar a transferência de atalhos de inspeção para depuração sem remover acessos de teste.
- Na 24y o impulso horizontal de salto ficou limitado a 8 blocos/s, o nado rápido a 5 e o acompanhamento terrestre do Brumelo a 12. Uma corrida mais rápida exige medir separadamente alcance do salto, ritmo aquático e distância do pet. Evitar mudanças indiretas nesses sistemas.
- Se houver deslocamento especial, modelar seu estado e término separadamente do impulso de salto. A divisão do tempo em subpassos usa 32 blocos/s como referência. Isso não garante colisão correta para qualquer curva de velocidade. Medir o pico por subpasso e testar cantos e paredes finas.
- A corrida D a 11 blocos/s foi escolhida. Alteração do campo de visão, stamina, invulnerabilidade, mira assistida ou travada e regras por classe permanecem hipóteses. Nenhuma é pré-requisito para terminar a D.4.

## Proposta para a fase E

Planejamento aprovado e detalhado no [roteiro da E](../../ROTEIRO-IA.md#fase-e--combate-em-tempo-real). Primeiro validar um golpe legível antes de expandir para combos, outras armas e habilidades.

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

## 24x

**Aguardando preferência do autor.** [Como comparar](../../jogo/PROJETO.md#24x--comparação-de-passadas). A é a referência da 24w. Em B os ciclos aumentam 10% andando e 12% correndo. Em C aumentam 18% e 22%. Uma alteração por ritmo determina comprimento e cadência, mantendo velocidade, câmera e proporção de cada modelo. Para isolar o ritmo visual, começar sem equipamentos. Em B e C também se abaixam os punhos da espada e do escudo durante a passada, sobretudo na aproximação das mangas.

| Aventureiro | Andar em passos/s | Blocos/ciclo | Correr em passos/s | Blocos/ciclo |
|---|---:|---:|---:|---:|
| A · Atual | 5,50 | 1,45 | 7,72 | 2,07 |
| B · Moderada | 5,00 | 1,60 | 6,89 | 2,32 |
| C · Longa | 4,66 | 1,72 | 6,33 | 2,53 |

- **F5 passou.** [72 trechos](../../jogo/testes/etapa-24x/mundo.log) na rua da 24w. Seis modelos, com e sem o conjunto do Paladino, dois ritmos, três opções. T alternou as opções. Tempos de 2 s e 1 s para 7,998 blocos. Arranque, parada e distância preservados.
- **F6 passou para B e C.** [Laboratório](../../jogo/testes/etapa-24x/lab.log) com 240 posições por ciclo. Sem perda de apoio ou alerta de folga em B e C. O menor afastamento medido com espada e escudo foi de 0,1681 voxel. A mantém os alertas da 24w como controle. São medidas entre caixas das peças. Inspeção de perfil e costas no Aventureiro, incluindo a passagem e o contato. Em C a abertura das pernas é mais pronunciada. B é a opção intermediária para experimentar primeiro.

Sem escolha salva, novo ritmo físico, alteração de Shift ou mudança de campo de visão. 24y não iniciada.

## 24x.1

A pedido do autor, manter a caminhada A e experimentar uma corrida mais rápida com pernas compactas. C foi rejeitada pela extensão das pernas. B e C saíram do seletor normal. [Como testar](../../jogo/PROJETO.md#24x1--corrida-a-e-d).

| Aventureiro em piso seco | A | D · Ágil |
|---|---:|---:|
| Velocidade nominal em blocos/s | 8 | 11 |
| Tronco em corrida plena | 15° | 25° |
| Passos/s medidos no F5 | 7,717 | 7,717 |
| Distância da raiz por ciclo em blocos | 2,073 | 2,850 |
| Alcance máximo do pé em relação à raiz, em voxels de figura | 4,949 | 4,534 |
| Apoio por pé | 36% | 24% |

- **F5 passou.** [48 percursos](../../jogo/testes/etapa-24x.1/mundo.log) no mesmo piso da 24w com e sem espada e escudo. T alternou a corrida mantendo a caminhada. Em um segundo estabilizado, A percorreu 7,998 blocos e D percorreu 10,997. A rampa continua em 250 ms.
- **F6 passou.** [48 ciclos](../../jogo/testes/etapa-24x.1/lab.log). As transformações dos ossos na caminhada coincidiram nas 240 posições de cada modelo e conjunto. Na corrida D, o tronco atingiu 25° e o alcance máximo frente/trás dos pés diminuiu nos seis modelos. A guarda foi ajustada só na corrida D para afastar os punhos das mangas. Menor folga com espada e escudo de 0,4661 voxel. A caminhada mantém o alerta de caixas da 24w por preservar A.
- **Limites.** A suspensão mais longa diferencia a [pose de perfil](../../jogo/testes/etapa-24x.1/Agil-lab-1-1-90.png). O teste de pernas mede a excursão longitudinal do pé, sem afirmar rigidez de cada segmento. Avaliação subjetiva pendente. O ensaio mantém o ritmo de referência no comando de salto e na água. Integração de salto, câmera, natação e acompanhamento do pet reservada para 24y. O autor aprovou a caminhada A e a corrida D nas etapas 24x e 24x.1.

## 24y

**Escolha integrada.** Caminhada A a 4 blocos/s e corrida D a 11 blocos/s em piso seco com Shift. Inclinação de 25° na corrida plena, apoio de 24% por pé e pernas compactas. A distância por ciclo aumentou na proporção 11/8 para manter a cadência da 24w em cada aparência. No Aventureiro, 7,72 passos/s com abertura máxima de 7,48 voxels entre os pés.

- **F5 passou.** [Locomoção](../../jogo/testes/etapa-24y/movimento.log) com S e Shift, diagonal, degrau de um bloco, parede, salto, pouso e parada. As seis combinações de espécie e corpo cobrem proporções de perna de 0,88 a 1,08. Na rua da vila, curva de 180° com o Brumelo a no máximo 5,357 blocos, sem reposição.
- **Câmera e água passaram.** [Encosta com quatro degraus](../../jogo/testes/etapa-24y/camera.log), órbita, zoom, V e retorno do mapa. [Rio](../../jogo/testes/etapa-24y/nado.log) com flutuação, mergulho, nado rápido, saída e recuperação da espada e do escudo.
- **F6 passou.** [Laboratório](../../jogo/testes/etapa-24y/lab.log) com os seis modelos de mãos livres e as 36 combinações de aparência e classe em corrida. A menor folga entre caixas de manga e punho foi de 0,1082 voxel. Ajustes específicos na corrida com adagas, arco, cajado e machado. Conferidos salto, transições e recolhimento e retorno dos itens de cada classe. A caminhada A preserva a ressalva da 24w sobre a guarda do escudo.
- [Reprodução](../../jogo/PROJETO.md#24y) e [medições](../DESEMPENHO.md#24y). Aprovada em `1c7a39c`.

## 24z

**Decisão.** Manter a corrida D no Shift e adiar a escolha de esquiva até existir um ataque com tempo de reação observável. Q e X estão livres na exploração em teclado QWERTY. Nenhuma tecla reservada. Rolamento, dash, custos, invulnerabilidade e cancelamento de ataques continuam em aberto.

| Contexto | Comandos e prioridade |
|---|---|
| Exploração com cursor capturado | WASD físico relativo à câmera. Direções opostas se anulam. Shift mantido acelera. Espaço solicita um salto ao pressionar, só com apoio fora do nado. Soltar Shift desacelera. |
| Água | Em natação, Shift acelera, Espaço mantido sobe e Ctrl mergulha. Ctrl vence se ambos estiverem pressionados. Soltar permite retornar à flutuação. |
| Câmera | Mouse gira, V alterna perspectiva e roda ajusta a distância em terceira pessoa. Esc ou perda de foco solta o cursor e limpa o salto pendente. Clique esquerdo recaptura. |
| Interação | E prioriza conversa e depois exame. F coleta, G oferece, P salva em exploração ativa ou com inventário aberto. R retorna ao início. |
| Interfaces | F3 abre gráficos e F3 ou Esc fecha. I abre a bolsa e I ou Esc fecha. M abre e fecha o mapa. Os painéis bloqueiam locomoção e limpam o pedido de salto. Teclas físicas ainda mantidas podem retomar o movimento ao recapturar. |
| Mapa | ← volta, → ou Espaço avança. R destaca rios, S alterna saídas de lagos e C troca campo climático nas respectivas vistas. M retorna ao jogo. |
| Inspeção no F5 | 1 oblíqua, 2 superior, 3 lateral, 4 exploração, 5 costa, 6 rio se disponível. Conforme o perfil, H alcance, O contato, K sombras, B brilho e J estilo. |
| Laboratório F6 | Espaço pausa ou retoma. ← e → pausam e deslocam o tempo em 1/60 s. Barra e botões de porcentagem pausam na posição escolhida. T só pertence aos ensaios históricos. |

Fontes da revisão estática em [Terreno](../../jogo/Terreno.cs), [Corpo](../../jogo/Exploracao/Corpo.cs), [mapa](../../jogo/TesteContinentes.cs) e [laboratório](../../jogo/Laboratorio.cs).

**Validação dirigida.** [Registro](../../jogo/testes/etapa-24z/controles.log) com 12 verificações em uma execução. As oito do F5 mediram a captura do cursor ao iniciar, abrir a bolsa, tentar M e fechar com Esc, abrir gráficos, tentar I e fechar com Esc, abrir mapa, avançar com Espaço e voltar com M, soltar com Esc. As quatro do F6 verificaram o texto do botão após Espaço duas vezes e cada seta. A duração do passo foi conferida no código. Sem ensaio evasivo ou alterações de gameplay. Aprovada em `a939548`.

## 24z.1

Regressões validadas e entrega aprovada pelo autor. Sem alterações no jogo ou no formato de salvamento.

- **F5.** [Movimento](../../jogo/testes/etapa-24z.1/movimento.log) com diagonal, salto, pouso, degrau, parede, aceleração, desaceleração e repouso. Na curva de retorno, o Brumelo ficou a até 5,357 blocos sem reposição. [Câmera](../../jogo/testes/etapa-24z.1/camera.log) com V, zoom, órbita, quatro degraus, obstáculos e retorno do mapa.
- **Persistência.** [Gravação](../../jogo/testes/etapa-24z.1/gravar.log) após a missão e [reabertura no F5](../../jogo/testes/etapa-24z.1/carregar.log) em outro processo. Lia da Serra voltou com visual de Mago editado, classe Ladino, duas adagas, inventário, fontes coletadas e pet. Arquivo isolado criado nesta versão.
- **F6.** [Laboratório](../../jogo/testes/etapa-24z.1/lab.log) com 12 ciclos livres e 36 de corrida equipada. Salto, recolhimento na água e volta à locomoção nas seis classes. Folga mínima de 0,1082 voxel entre caixas de manga e punho na corrida equipada. A possível sobreposição com escudo na caminhada A segue como ressalva da 24w.
- **Ritmo.** Caminhada A a 4 blocos/s. Corrida D a 11 em vez de 8 blocos/s (+37,5%). O comprimento do ciclo aumenta na mesma proporção, preservando a cadência estabilizada para a mesma aparência. Suspensão de 66 para 124 amostras em 240 na corrida. [Custos medidos](../DESEMPENHO.md#24z1).
- **Para E.** Preservar [prioridades](#24z), pivôs e retorno à locomoção. Q e X livres, sem reserva. A [proposta de combate](#proposta-para-a-fase-e) originou as [decisões da fase E](../DECISOES.md#fase-e). Tempos e custos por ação seguem em aberto. Nenhum ataque implementado.
