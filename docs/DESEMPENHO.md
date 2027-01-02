# Protocolo de validação

## Divisão dos testes

Por padrão, o autor realiza os testes que consegue executar e medir diretamente, incluindo F5, F6, avaliação visual e desempenho observável. Esta divisão vale também para as fichas que pedem testes ou capturas. Não gerar capturas, repetir esses ensaios nem exigir relatórios extensos por padrão.

Entregar um roteiro por bloco com cena ou tecla, ação, resultado esperado e, quando aplicável, onde ler a métrica, unidade e duração. Pedir apenas valores relevantes ou uma descrição de falha. Marcar como “pendente de validação pelo autor” até receber o resultado. Identificar medições relatadas pelo autor. Preservar os critérios de aceitação.

O agente verifica a compilação e os pontos técnicos essenciais sem observação direta, como colisões entre quadros e integridade de salvamentos em cópias isoladas. Se o autor solicitar um teste específico, executar somente o escopo pedido e registrar as medições reais.

## Metas experimentais para desktop

| Medida | Alvo inicial | A partir de |
|---|---|---|
| Exploração | 60 FPS, média de até 16,67 ms por quadro | 5 |
| Geração do mapa 256² | Até 5 s | 15 |
| Primeira janela 128² com colisões prontas | Até 10 s, após o mapa | 16c |
| Memória residente do processo | Até 1 GiB no protótipo | 5 |
| Determinismo no mesmo ambiente | Dados idênticos em todas as repetições | 1 |

Os limites de tempo e memória são hipóteses. Se excedidos, registrar desvio e investigar antes de ampliar o escopo. Resultados funcionais divergentes impedem aprovação. Não alterar metas para encobrir regressões.

## Método reproduzível

1. Registrar CPU, GPU, RAM, sistema, versão do Godot .NET e SDK, modo de compilação, resolução, renderizador e sincronização vertical. Comparar execuções equivalentes, preferindo exportação Release para desempenho.
2. Medir separadamente mapa, preenchimento, árvores, malha, envio ao motor e colisão. Registrar primeira execução fria e mediana de cinco repetições aquecidas. Coletar pico de memória, seções residentes, faces, triângulos e filas pendentes.
3. Na rotina, executar os testes funcionais afetados e uma triagem curta da exploração quando relevante. Usar 60 FPS como limite de teste e evitar repetir capturas já verificadas. Para investigar regressão reproduzível, decidir entre configurações de desempenho, atender pedido explícito ou fechar uma fase, usar a série completa apenas nas opções necessárias. Fixar câmera, semente e percurso de 60 s cruzando ao menos quatro fronteiras e retornando à origem. Repetir três vezes na série completa. Relatar média, percentis 95 e 99 e pior quadro em ms. Observar memória após retorno e pausas ao carregar.
4. Para 15, usar sementes 0, 1 e 2 como referência. Em 17, usar 0 a 29 inclusive, duas vezes em processos separados. Comparar hashes de dados em ordem canônica, também invertendo a ordem dos chunks de teste. Excluir metadados temporais e capturas da comparação.
5. Por semente, registrar frações de água e terra, proporções de biomas terrestres, altitudes média e máxima, rios, comprimentos, lagos, áreas, ciclos e tempo. Investigar dominância acima de 50% e ausência de biomas. Distinguir falhas de drenagem de desvios de composição. Exigir variedade visual nas referências e relatar exceções no lote.
6. Em toda etapa, executar testes funcionais, abrir PNGs renderizados e repetir testes anteriores afetados. Em etapas sem cenário, gerar uma prancha de diagnóstico a partir dos resultados reais. Registrar a métrica relevante mesmo antes de existir uma meta.

## Histórico

### Etapa 0 · 19/12/2026

Windows x64 build 26300, Intel Core i7-12700H, 23,7 GiB de RAM física disponível ao sistema, GeForce RTX 3060 Laptop GPU, driver 621.47. Godot 4.6.1 .NET, SDK .NET 8.0.206, Debug, OpenGL 3.3 Compatibility, 480×270, VSync desligado na configuração. [Comandos](../jogo/PROJETO.md). Sem semente ou referência anterior.

- Compilação inicial em 4,82 s, zero erros e avisos. [Teste C#](../jogo/testes/etapa-0/teste.log) aprovado.
- Tempo externo entre iniciar o Godot e sua saída após renderizar, gravar e verificar o PNG. Primeira execução em 2.939 ms. [Cinco repetições aquecidas](../jogo/testes/etapa-0/tempos.log) com mediana de 1.245 ms. Descartada uma série intermediária por erro na leitura do log pelo PowerShell. Esses tempos incluem a inicialização do processo.
- [Captura](../jogo/testes/etapa-0/captura.log) com 129.600 pixels corretos. SHA-256 do PNG idêntico nas cinco repetições e na captura inicial, `92864E9F3DAF159786C932BB4E705089AD4BBEFA3754BED36255902BACAB401F`. Inspeção visual confirmou duas metades uniformes. Sem metas de FPS ou memória de exploração nesta etapa.

### Etapa 1 · 19/12/2026

Mesmo hardware, sistema, SDK, motor e renderizador da etapa 0. Debug, VSync desligado, 800×600. [Comandos](../jogo/PROJETO.md) e [registro bruto](../jogo/testes/etapa-1/captura.log). Volume sólido fixo de 32³ sem semente. Primeira medição desta carga, sem referência anterior de malha.

| Operação | Primeira chamada | Mediana das cinco seguintes |
|---|---:|---:|
| Alocação e preenchimento | 1,0131 ms | 0,0096 ms |
| Construção dos buffers C# | 11,2991 ms | 9,8026 ms |
| Conversão e envio ao Godot | 13,0799 ms | 2,2165 ms |

Envio medido na CPU sem aguardar a GPU. Grade de 32 KiB de dados, 6.144 faces, 24.576 vértices e 12.288 triângulos. Pico parcial do processo até o fim da série de 233.078.784 bytes, incluindo o motor. Sem filas ou seções residentes nesta etapa.

[Casos funcionais](../jogo/testes/etapa-1/teste.log) com 0, 6, 10, 24 e 864 faces conforme previsto. A amostra recortada de 12³ gerou 1.104 faces e buffers idênticos em duas construções. As duas vistas foram abertas e exibem oclusão e profundidade. Regressões de [escalas](../jogo/testes/etapa-1/escalas.log) e [captura](../jogo/testes/etapa-1/regressao.log) aprovadas.

### Etapa 2 · 19/12/2026

Mesmo hardware, sistema, motor, SDK e renderizador da etapa 0. Debug, 960×640, VSync desligado. [Comandos](../jogo/PROJETO.md) e [registro bruto](../jogo/testes/etapa-2/captura.log). Duas seções sólidas de 32³, 64 KiB de células, sem semente. Construção síncrona sem fila de trabalho. Pico parcial do processo de 264.548.352 bytes.

| Operação para o par | Primeira chamada | Mediana de cinco repetições |
|---|---:|---:|
| Criação e preenchimento | 2,5270 ms | 0,0279 ms |
| Construção das duas malhas | 31,1654 ms | 25,8535 ms |
| Conversão e atribuição no Godot | 14,2796 ms | 5,4853 ms |

Tempo de CPU sem esperar a GPU. A etapa 1 mediu uma seção isolada em 9,8026 ms de mediana para a malha. A carga atual inclui duas seções e consultas de fronteira. A série mede a construção do par sólido, sem cronometrar a edição separadamente.

[Validação](../jogo/testes/etapa-2/TesteSecoes.log) em ambas as ordens com 10.240 faces antes e 10.244 depois, incluindo cores por vértice e diagonais iguais às do volume único. A edição remove uma face e revela cinco. As imagens abertas confirmam união sem fresta e parede vizinha visível. Regressões sem janela de [escalas](../jogo/testes/etapa-2/Diagnostico.log) e [grade](../jogo/testes/etapa-2/TesteGrade.log) aprovadas.

### Etapa 3 · 19/12/2026

Mesmo ambiente da etapa 0, Debug, OpenGL Compatibility, 1152×768, VSync desligado. [Comandos](../jogo/PROJETO.md), [série bruta](../jogo/testes/etapa-3/captura.log) e [inicialização principal](../jogo/testes/etapa-3/principal.log). Semente 42, 16 chunks, 29 seções, 59.154 faces e 118.308 triângulos por execução. Pico parcial do processo de teste de 352.837.632 bytes. Sem filas. A etapa 2 usava só duas seções sólidas, portanto não há referência equivalente.

| Operação | Primeira execução | Mediana das cinco seguintes |
|---|---:|---:|
| Amostragem e preenchimento | 14,904 ms | 11,497 ms |
| Malhas em C# | 175,137 ms | 168,538 ms |
| Conversão e criação dos nós na CPU | 36,901 ms | 28,113 ms |

[Dados](../jogo/testes/etapa-3/TesteTerreno.log) idênticos em ordem direta e inversa nas 2.621.440 posições de cada semente. Topos de 14 a 46 para 0, 12 a 51 para 1 e 9 a 50 para 42. As três vistas abertas mostram vales, encostas e camadas sem frestas visíveis. A cena principal foi chamada pelo executável com limite externo de 150 quadros. As verificações de dados 0 a 2 e o diagnóstico de cores passaram.

### Etapa 4 · 19/12/2026

Mesmo hardware, Godot .NET e SDK da etapa 0, Debug, semente 42, janela fixa com 29 seções e 59.154 faces. [Comandos](../jogo/PROJETO.md), [teste sem janela](../jogo/testes/etapa-4/TesteExploracao.log), [capturas OpenGL 720×480](../jogo/testes/etapa-4/captura.log) e [cena principal](../jogo/testes/etapa-4/principal.log). VSync desligado. A cena principal foi executada pelo Godot com limite externo de 90 quadros a 30 FPS.

O teste de 190 passos a 60 Hz com colisões e verificações levou 4,8963 ms na primeira execução sem janela e mediana de 0,7628 ms nas cinco seguintes. Primeira referência de movimento, sem medir FPS. Travessia de X=32 no passo 96, sem perder apoio. Três subidas unitárias e posição final (41,49971 / 11,5 / 26), dentro da tolerância de 0,002 bloco. Queda de 8 blocos em 52 passos sobre a emenda e repouso em (32 / 11,5 / 25) por 120 passos com velocidade vertical zero. Salto, pouso, bloqueio de parede de dois blocos e retorno da câmera aprovados. Três imagens abertas e conferidas. Comandos simulados em código, sem teste manual de periféricos no editor.

### Etapa 5 · 19/12/2026

[Comandos e percurso](../jogo/PROJETO.md) · [Série renderizada](../jogo/testes/etapa-5/serie.log) · [Teste funcional acelerado](../jogo/testes/etapa-5/rapido.log) · [Carga inicial](../jogo/testes/etapa-5/inicio.log)

Windows x64 26300, i7-12700H, 23,7 GiB de RAM, RTX 3060 Laptop 621.47, Godot 4.6.1 .NET e SDK 8.0.206. Debug, OpenGL Compatibility, 1152×768, VSync desligado. Limitador de 120 FPS apenas na série. Sem referência anterior para a janela móvel. Os intervalos de quadro foram medidos pelo relógio monotônico entre sinais ProcessFrame. A série usa a cena do F5 com direção injetada e câmera fixa, sem entrada física. Três voltas de 60 s na semente 42, com 2 s adicionais para estabilização antes de medir o conjunto residente do processo.

| Volta | FPS | Média ms | P95 ms | P99 ms | Pior ms | Acima de 16,67 ms | Residente MiB |
|---|---:|---:|---:|---:|---:|---:|---:|
| 1 | 119,92 | 8,339 | 8,703 | 9,060 | 13,322 | 0 | 256,4 |
| 2 | 120,03 | 8,331 | 8,619 | 8,779 | 9,747 | 0 | 259,7 |
| 3 | 120,03 | 8,331 | 8,625 | 8,773 | 9,435 | 0 | 259,9 |

As três voltas passaram nas metas de 60 FPS, 16,67 ms médios e 1 GiB. Pico de 269,0 MiB. O sinal FramePostDraw confirmou 7.196, 7.203 e 7.203 quadros, sem precisar forçar desenho no percurso. A primeira tentativa sem contador foi descartada por não concluir a captura. A [vista de retorno](../jogo/testes/etapa-5/retorno.png) da série válida foi aberta e conferida.

Cada volta cruzou 10 fronteiras, instalou 48 chunks e voltou a 16 chunks, 29 seções e 50.769 faces (101.538 triângulos), com fila vazia. Máximos observados de 32 seções, 4 pedidos incluindo até 2 trabalhos ativos. Hash SHA-256 inicial e final de todas as voltas igual a `2E6CB48E28FC61D663C552568E67C1B81E1228927AB3D0E742671A8D09A88673`. A margem global oculta faces antes expostas no recorte fixo. A memória subiu 3,6 MiB entre a primeira e a terceira leitura, insuficiente para concluir sobre sessões longas.

| Custo em ms | Primeira carga | Mediana das cinco seguintes |
|---|---:|---:|
| Preenchimento com margem | 12,815 | 11,815 |
| Malhas | 153,073 | 143,818 |
| Envio e instalação | 46,364 | 26,869 |

Durante as voltas, as malhas consumiram de 484 a 633 ms somados por percurso nas tarefas paralelas. O movimento com colisão e câmera consumiu de 152 a 187 ms acumulados. O maior envio individual levou 7,88 ms na thread principal. A geração de malhas continua sendo o maior custo de carga. Abertura e reinício distante com R podem causar uma pausa por carregarem de forma síncrona. O percurso não inclui reinício. Não extrapolar estes resultados para outros equipamentos ou resoluções.

### Etapa 6a · 19/12/2026

Mesmo ambiente da etapa 0. Godot 4.6.1 .NET, SDK 8.0.206, Debug, OpenGL Compatibility, 420×420 e VSync desligado. Modelo fixo sem semente. [Comandos](../jogo/PROJETO.md), [dados](../jogo/testes/etapa-6a/dados.log) e [tempos brutos](../jogo/testes/etapa-6a/captura.log). Primeira referência da figura, 3.063 voxels conectados, 1.626 faces e 3.252 triângulos.

| Operação em ms | Primeira execução | Mediana das cinco seguintes |
|---|---:|---:|
| União após leitura das peças | 0,8087 | 0,2716 |
| Paleta e malha | 3,2897 | 1,6536 |
| Envio pela CPU | 6,3312 | 1,0864 |

Inspeção de frente e perfil nas três configurações. Olhos separados com brilho e íris, sobrancelhas, orelhas, boca e nariz em relevo. O penteado remove oito células do crânio e a figura permanece conectada. A pele preserva olhos e cabelo. As sobrancelhas acompanham a mudança do cabelo. A cena principal e a prévia foram executadas pelo Godot com limite externo de 90 quadros. Regressões de dados até 4 e [fluxo rápido](../jogo/testes/etapa-6a/rapido.log) aprovados. A série longa da etapa 5 não foi repetida.

### Etapa 6b · 19/12/2026

Mesmo hardware e sistema da etapa 0. Godot 4.6.1 .NET, SDK 8.0.206, Debug, OpenGL Compatibility, 960×640, VSync desligado. Sem semente. [Comandos](../jogo/PROJETO.md), [dados](../jogo/testes/etapa-6b/dados.log) e [série bruta](../jogo/testes/etapa-6b/captura.log). Primeira referência da figura completa, com franja, sem barba e paleta 1. O custo da leitura das peças e da régua fica fora da série.

| Operação em ms | Primeira execução | Mediana das cinco seguintes |
|---|---:|---:|
| União, volumes e paleta | 4,5014 | 0,4387 |
| Nove malhas | 3,5755 | 2,3709 |
| Nós e envio pela CPU | 11,6311 | 1,5582 |

De 2.168 a 2.490 faces por figura. Todas as variantes têm nove peças conectadas sem sobreposição de voxels, vão na calça, 25 voxels de altura e quatro perfis distintos por paleta. Inspeção das três pranchas com câmera ortográfica a três unidades confirmou silhuetas, túnica, membros, barba e proporção na régua. A [cena principal](../jogo/testes/etapa-6b/principal.log) e a [prévia](../jogo/testes/etapa-6b/previa.log) foram abertas pelo executável por 90 quadros. Regressões de dados 0–4, 6a e fluxo rápido passaram. Sem repetição do benchmark longo de exploração.

### Etapa 7 · 19/12/2026

Mesmo hardware e sistema da etapa 0. Godot 4.6.1 .NET, SDK 8.0.206, Debug, OpenGL Compatibility, VSync desligado, 800×500, semente 42. [Comandos e pranchas](../jogo/PROJETO.md), [dados](../jogo/testes/etapa-7/dados.log), [série renderizada](../jogo/testes/etapa-7/captura.log) e [abertura da cena principal](../jogo/testes/etapa-7/principal.log).

Atualização de 600 poses após os testes funcionais. Primeiro lote de 3,626 ms e mediana dos cinco seguintes de 3,473 ms, aproximadamente 0,0058 ms por pose na CPU. Inclui transformação dos pivôs e envio de parâmetros do shader. Não mede renderização, colisão da câmera nem FPS do jogo. Primeira referência para poses, sem repetição da série longa de 5.

O ensaio a 60 Hz verificou 120 passos de simulação com alternância de apoio, compensação horizontal de meio voxel por passo no trecho de velocidade constante e checagem dos encaixes de mãos, tornozelos e pescoço. O peso de caminhada chegou a zero em até 12 passos após parar. O teste de integração percorreu 40 passos no terreno, voltou ao repouso e verificou a saída do solo. A inspeção das duas sequências e das duas vistas da exploração motivou uma correção de enquadramento em encostas. As imagens finais foram reabertas. Abertura pelo executável e comandos simulados, sem teste manual de teclado e mouse no editor. O apoio não foi validado individualmente sobre degraus de alturas diferentes.

### Etapa 8 · 19/12/2026

Mesmo hardware e sistema da etapa 0, Godot .NET 4.6.1, SDK 8.0.206, Debug, OpenGL Compatibility, VSync desligado, capturas de 900×540. [Comandos e evidências](../jogo/PROJETO.md), [dados brutos](../jogo/testes/etapa-8/dados.log) e [fluxo rápido](../jogo/testes/etapa-8/rapido.log).

| Semente | Altura | Segmentos | Células visitadas nas caixas, com repetições | Madeira | Folhas |
|---|---:|---:|---:|---:|---:|
| 42 | 21 | 293 | 30.992 | 670 | 2.155 |
| 73 | 18 | 293 | 21.595 | 537 | 1.370 |

Contagens antes do recorte pelo solo. Cada árvore tem 7, 28, 84 e 168 ramos nos quatro níveis, quatro raízes e dois segmentos centrais. Geração isolada de 42, incluindo o filtro de conectividade, em 16,7844 ms na primeira chamada e mediana de 6,5944 ms em cinco repetições. Primeira referência por árvore, sem malha e envio. Não extrapolar para uma floresta.

Nas ordens direta e inversa, 262.144 células por comparação bateram com o controle de cada semente. Foram validados 27.074 e 23.420 triângulos internos respectivamente, incluindo cores e oclusão. A inspeção confirmou raízes visíveis, afilamento, ramificações, variação de tom e aberturas na copa. A prévia em corte remove folhas da frente apenas para inspeção.

A primeira regressão detectou uma seção de copa ausente na grade de referência. Após corrigir a escrita em seções acima de colunas residentes, a ida e volta acelerada confirmou o mesmo hash, 30 seções, 16 chunks e fila vazia. O benchmark longo de FPS não foi repetido.

## Etapa 9 · 19/12/2026

Windows x64 26300, i7-12700H, RTX 3060 Laptop, Godot 4.6.1 .NET Debug, SDK 8.0.206. [Geração isolada](../jogo/testes/etapa-9/dados.log) sem renderização, raiz (64, 32), solo 4. Tempos em ms para 42, primeira execução e mediana das cinco seguintes. Pares na ordem 42 e 73.

| Espécie | Altura | Folhas | Segmentos | Primeira | Mediana |
|---|---|---|---|---|---|
| Carvalho | 21 / 18 | 2147 / 1379 | 293 / 293 | 22,879 | 9,896 |
| Pinheiro | 33 / 29 | 1337 / 1152 | 42 / 37 | 4,356 | 3,765 |
| Morta | 18 / 16 | 0 / 0 | 61 / 57 | 1,004 | 0,578 |

Repetições determinísticas. Larguras da copa por terço da base ao topo de 22/17/9 e 20/17/9 no pinheiro. A morta ramificou em três níveis. Inspeção das [vistas](../jogo/PROJETO.md) em Compatibility 800×520 confirmou cone, galhos nus e variação nas duas perspectivas. [Integração](../jogo/testes/etapa-9/captura.log) aprovada. A [cena principal](../jogo/testes/etapa-9/principal.log) abriu pelo executável com 31 seções e 58.139 faces. Teclas do editor não testadas manualmente.

O pinheiro em (41, 38) invadia o início do teste de parede. Em (36, 41), o [percurso original](../jogo/testes/etapa-9/TesteExploracao.log) passou. Regressões 0–4 e 6a–8 aprovadas. [Fluxo rápido](../jogo/testes/etapa-9/rapido.log) com dez travessias, hash restaurado, fila vazia e pico de 161.329.152 bytes. Sem nova medição prolongada de FPS renderizado.

## Etapa 10 · 19/12/2026

Windows x64 26300, i7-12700H, 23,7 GiB de RAM, RTX 3060 Laptop 621.47, Godot 4.6.1 .NET, SDK 8.0.206, Debug, OpenGL Compatibility com VSync desligado. [Comandos e vistas](../jogo/PROJETO.md#etapa-10--floresta-de-teste). Comparação visual em 960×640 e percurso em 1152×768 limitado a 120 FPS.

### Construção de árvores

[Dados sem janela](../jogo/testes/etapa-10/dados.log) na semente 42. Prefixos do mesmo conjunto de 100 raízes aceitas em 256², em ordem de célula X/Y. Cada repetição constrói novas árvores sem cache. Os blocos são posições únicas escritas por árvore após o recorte da copa, antes de sobrepor indivíduos e solo. Visitas contam testes dentro das caixas dos segmentos. Cada lote tem uma primeira execução e cinco repetições. Apenas o primeiro lote inicia o processo frio.

| Árvores | Segmentos | Visitas | Blocos | Primeira ms | Mediana ms |
|---:|---:|---:|---:|---:|---:|
| 1 | 67 | 2.346 | 398 | 25,816 | 4,842 |
| 10 | 759 | 58.490 | 9.249 | 88,576 | 50,679 |
| 100 | 12.715 | 1.339.982 | 163.313 | 251,230 | 232,293 |

O primeiro exemplar é uma árvore morta. A composição dos lotes muda e a execução aquece ao longo do ensaio. O custo por árvore não é constante. O lote de 100 produz 17,7 vezes mais blocos que o de dez. Esses tempos excluem terreno, malha e envio.

### Distribuição e continuidade

| Semente | Pinheiros | Carvalhos | Mortas | Blocos acrescentados à janela com detalhes |
|---|---:|---:|---:|---:|
| 42 | 17 | 10 | 7 | 50.955 |
| 73 | 20 | 7 | 4 | 46.447 |

Passaram os filtros sintéticos e a variação dos deslocamentos nos dois eixos. As contagens incluem raízes internas a 128². Os blocos incluem contribuições das raízes externas. As duas gerações integrais coincidiram byte a byte por hash com os 16 chunks em ordem inversa e cache novo. A primeira inspeção mostrou cortes no limite físico. Após reservar 14 blocos na borda, as raízes das duas amostras não projetaram blocos além dos limites físicos testados. O [panorama](../jogo/testes/etapa-10/panorama.png) ainda mostra parte de uma copa no limite móvel da janela. O [topo](../jogo/testes/etapa-10/topo.png) mostra manchas e clareiras sem alinhamento regular. A [exploração](../jogo/testes/etapa-10/exploracao.png) preserva o personagem e mostra a vegetação e as pedras próximas. As três imagens foram abertas.

### Exploração com floresta

[Seis cargas](../jogo/testes/etapa-10/inicio.log) com o mesmo hash. Primeira e mediana das cinco seguintes em ms por componente, respectivamente. Preenchimento com floresta 242,781 e 166,231. Malha 287,606 e 308,131. Envio 99,142 e 86,639. A [cena principal](../jogo/testes/etapa-10/principal.log) foi iniciada pelo executável. F5 físico não verificado.

| Volta | FPS | Média ms | P95 ms | P99 ms | Pior ms | Acima de 16,67 ms | Residente MiB |
|---|---:|---:|---:|---:|---:|---:|---:|
| 1 | 119,90 | 8,340 | 8,849 | 9,303 | 15,294 | 0 | 361,5 |
| 2 | 120,01 | 8,332 | 8,788 | 9,009 | 12,703 | 0 | 345,7 |
| 3 | 119,97 | 8,336 | 8,676 | 8,954 | 17,193 | 1 | 344,7 |

[Série](../jogo/testes/etapa-10/serie.log) de três voltas de 60 s, semente 42. Passaram as metas médias de 60 FPS e 16,67 ms e a de memória de 1 GiB. Em relação à etapa 5, o pico passou de 269,0 para 367,1 MiB e as faces iniciais de 50.769 para 131.195 (262.390 triângulos). A média permaneceu perto do limitador. Um quadro excedeu o orçamento. Movimento e colisão somaram 855,60, 875,06 e 667,10 ms por volta.

Cada volta cruzou dez divisas, instalou 48 chunks e retornou ao hash integral de 42 com 16 chunks, 40 seções e fila vazia. Máximos de 43 seções, quatro pedidos e dois ativos. O [retorno](../jogo/testes/etapa-10/retorno.png) foi aberto e conferido, sem cortes persistentes. [Fluxo rápido](../jogo/testes/etapa-10/rapido.log) e regressões de dados de 0–4 e 6a–9 passaram. Nenhuma simulação climática ou água renderizada nesta entrega.

## Etapa 11 · 19/12/2026

Windows x64 26300, i7-12700H, 23,7 GiB, RTX 3060 Laptop 621.47. Godot 4.6.1 .NET, SDK 8.0.206, Debug, OpenGL Compatibility, VSync desligado. [Comandos](../jogo/PROJETO.md#etapa-11--água-e-atmosfera). Compilação limpa após corrigir a referência 4.6.0 do projeto para o SDK instalado 4.6.1.

[Dados](../jogo/testes/etapa-11/dados.log) passaram em 42 e 73. Cada bacia contém 408 voxels de água, 249 faces superiores únicas e uma face opaca do leito para cada coluna molhada. Nenhuma face líquida interna, lateral ou inferior. Continuidade em X=96, Y=96 e Z=32, com quatro chunks gerados em ordens opostas e hashes iguais por semente. O corpo repousou no leito dentro da água.

[Margem](../jogo/testes/etapa-11/margem.png) e [diagonal](../jogo/testes/etapa-11/diagonal.png) abertas em 900×600, semente 42. Passaram a leitura dos degraus sob a superfície em comparação com o [controle de opacidade zero](../jogo/testes/etapa-11/fundo.png), a continuidade dos brilhos e a iluminação da margem arborizada. A câmera inicial atrás de folhas foi transferida para o norte. [Retorno](../jogo/testes/etapa-11/retorno.png) aberto e conferido. A [cena principal](../jogo/testes/etapa-11/principal.log) foi executada pelo Godot. Atalhos físicos do editor não verificados.

### Impacto na exploração

[Série](../jogo/testes/etapa-11/serie.log) na rota de 10 com três voltas de 60 s a 1152×768, limite de 120 FPS e semente 42.

| Volta | FPS | Média ms | P95 ms | P99 ms | Pior ms | Acima de 16,67 ms | Desenhos forçados |
|---|---:|---:|---:|---:|---:|---:|---:|
| 1 | 118,34 | 8,450 | 9,603 | 12,717 | 128,467 | 23 | 4.336 |
| 2 | 119,84 | 8,344 | 9,449 | 10,392 | 27,081 | 9 | 7.191 |
| 3 | 120,03 | 8,331 | 9,278 | 9,977 | 16,306 | 0 | 7.202 |

Metas de 60 FPS, média até 16,67 ms e pico inferior a 1 GiB passaram. Pico de 357,2 MiB contra 367,1 na etapa 10. A média das voltas caiu de 119,96 para 119,40 FPS. Houve 32 quadros acima do orçamento contra um em 10. O maior envio da primeira volta levou 63,99 ms. O teste forçou desenhos quando faltaram sinais do renderizador, o que impede atribuir os picos à água isoladamente. Em cada volta, dez travessias, 48 chunks instalados e retorno ao hash de origem com 16 chunks, 40 seções, 130.984 faces, 261.968 triângulos e fila vazia. Picos de 43 seções, quatro pedidos e dois ativos. Movimento e colisão somaram 1.279,59, 1.029,72 e 747,46 ms por volta.

Após a série, o ensaio de cargas acusou texturas retidas ao recriar o céu. Compartilhar o céu entre câmeras eliminou os avisos em [seis cargas](../jogo/testes/etapa-11/inicio.log). Primeira e mediana das cinco seguintes em ms por componente. Preenchimento 254,559 e 142,303. Malha 289,488 e 273,398. Envio 104,272 e 73,734. A série longa antecede esse ajuste de ciclo de vida. Com o ajuste, [margem parada](../jogo/testes/etapa-11/margem.log) em 1152×768, 60 quadros de aquecimento e 600 medidos, sem desenho forçado. Média 120 FPS, 8,333 ms, P95 8,845, P99 9,059 e pior 9,322 ms. [Fluxo rápido](../jogo/testes/etapa-11/rapido.log) e regressões de dados 0–4 e 6a–10 passaram.

## Etapa 11b — Anatomia compacta

Godot 4.6.1 .NET, Debug, SDK 8.0.206, Windows x64, i7-12700H, 23,7 GiB, RTX 3060 Laptop, Compatibility, VSync desligado. Semente 42, captura 900×600. [Comandos](../jogo/PROJETO.md). [Dados](../jogo/testes/etapa-11b/dados.log) e [cena principal](../jogo/testes/etapa-11b/principal.log) aprovados pelo executável.

[Régua](../jogo/testes/etapa-11b/regua.png) conferida de frente, perfil e costas. Passaram altura 25, cabeça 14×12×12 sobre a gola, tronco de 6, pernas de 4, botas de 3 com solas em Z=0, vão de 1 entre botas e 1,082 entre os limites verticais das mangas e dos punhos em repouso. Fivela, cinto e mãos à cintura distinguíveis. Comparação com [11a.2](../jogo/testes/etapa-11a.2/comparacao.png) na [floresta](../jogo/testes/etapa-11b/exploracao.png) e [margem](../jogo/testes/etapa-11b/lago.png). A perspectiva traseira reduz o vão aparente.

[Ciclo](../jogo/testes/etapa-11b/ciclo.png), [parada](../jogo/testes/etapa-11b/parada.png) e [caminhada](../jogo/testes/etapa-11b/caminhada.png) abertos. A câmera se eleva na encosta. Apoio, retorno ao repouso, salto e troca de câmera passaram. Para 600 poses sem janela, primeira execução de 4,517 ms e mediana de cinco de 3,788 ms, contra 3,773 ms na etapa 7. Regressões de dados de 0–11 e [fluxo rápido](../jogo/testes/etapa-11b/rapido.log) passaram com dez travessias e hash restaurado. Sem nova série longa de FPS.

## 11c — Rosto e cabelo

Mesmo ambiente de 11b, Debug, Godot 4.6.1 .NET, Compatibility, RTX 3060 Laptop, 900 × 600, semente 42. [Dados](../jogo/testes/etapa-11c/dados.log) e [regressão de 6a](../jogo/testes/etapa-11c/TesteCabeca.log). Franja e crista passaram nos testes de recorte, brilho e independência das paletas. A inspeção visual usou a franja. [Régua](../jogo/testes/etapa-11c/regua.png) com olhos livres e perfil compacto de 12 voxels de profundidade. Comparação nas mesmas câmeras de 11b na [floresta](../jogo/testes/etapa-11c/exploracao.png) e na [margem](../jogo/testes/etapa-11c/lago.png). A gola aparece entre a nuca e a mochila.

Ciclo, parada e caminhada conferidos. [Cena principal](../jogo/testes/etapa-11c/principal.log), alternância de câmera e integração passaram. Para 600 poses sem janela, primeira medição de 3,442 ms e mediana de cinco de 3,598 ms. Regressões de 0 a 11 e [fluxo rápido](../jogo/testes/etapa-11c/rapido.log) antes do ajuste final da franja e da gola, com 10 travessias e fila final vazia. Teste de animação e cena principal repetidos após o ajuste. Sem nova série longa de FPS.

## 11d — Mãos independentes

Ambiente de 11b, Godot 4.6.1 .NET Debug, Compatibility, RTX 3060 Laptop, semente 42, 900 × 600. [Comandos](../jogo/PROJETO.md) e [dados](../jogo/testes/etapa-11d/dados.log). Em 320 passos a 60 Hz, três degraus, 16 inversões do balanço e um salto. Folga lateral mínima das caixas dos punhos à túnica de 0,407 voxel. Maior deslocamento local por passo de 0,732 voxel. Vão após pouso de 1,057 voxel nos dois lados. Solas conferidas em relação à raiz e colisão pelo [teste de exploração](../jogo/testes/etapa-11d/TesteExploracao.log). O painel isola as poses, sem desenhar o terreno.

Inspeção de régua, ciclo, parada, degraus, salto e caminhada. Em comparação com 11c, a pose inicial permanece na [floresta](../jogo/testes/etapa-11d/exploracao.png) e na [margem](../jogo/testes/etapa-11d/lago.png). A câmera alta ainda encobre os punhos na encosta. Cena principal, câmeras e regressões de 0 a 11 aprovadas.

600 poses sem janela em 5,491 ms na primeira execução e mediana de 4,158 ms nas cinco seguintes, ante 3,598 ms em 11c. [Fluxo rápido sem renderização](../jogo/testes/etapa-11d/rapido.log) com 10 travessias, fila vazia e hash restaurado. Média 6,906 ms, p95 6,976, p99 8,422 e pior 21,301 ms, um quadro acima de 16,67 ms em 600. Pico de 257.556.480 bytes. Sem nova série longa de FPS renderizados.

## 11d.1 — Proporções na exploração

Godot 4.6.1 .NET Debug, mesmo ambiente de 11b, RTX 3060 Laptop, Compatibility, semente 42, 900 × 600 (3∶2). [Controle](../jogo/testes/etapa-11d.1/antes/captura.log) e [correção](../jogo/testes/etapa-11d.1/captura.log) com pose inicial frontal fixa, sem avanço da respiração. As razões largura/altura dos vértices projetados coincidiram antes e depois. Escala uniforme de 1/22 de bloco por célula. Figura de 25 voxels, cabeça de 14 × 12 × 12.

| Vista | Distância ao alvo em blocos | Cabeça | Figura inteira |
|---|---:|---:|---:|
| Ortográfica | 4,60 | 1,167 | 0,715 |
| Perspectiva nivelada | 4,60 | 1,224 | 0,722 |
| Floresta | 4,60 | 1,087 | 0,704 |
| Margem | 3,60 | 1,121 | 0,705 |

Perspectivas com campo vertical de 75°. A inclinação e a distância mudam a silhueta projetada. A figura na floresta ficou cerca de 1,5% mais estreita em relação à altura que na ortográfica. Sem indício de escala deformada nas vistas testadas. Inspeção da régua de 11b, frente, perfil, costas, floresta, margem, ciclo, parada, caminhada e salto.

[Cena principal](../jogo/testes/etapa-11d.1/principal.log) iniciada pelo executável sem selecionar cena. [Animação](../jogo/testes/etapa-11d.1/dados.log) com 16 alternâncias, 3 degraus, folga mínima de 0,407 e vão após pouso de 1,057 voxel. Passaram cabeça, figura, exploração, câmeras, colisões e água. Para 600 poses sem janela, primeira medição 6,361 ms e mediana de cinco 7,240 ms. Houve grande variação no teste com janela. [Fluxo rápido sem renderização](../jogo/testes/etapa-11d.1/rapido.log) com 10 travessias, hash restaurado, pico de 242.176.000 bytes, média 6,946 ms, p95 8,546, p99 12,364 e máximo 23,392 ms. Três quadros de 600 acima de 16,67 ms. Sem série longa de FPS renderizados.

## 11e — Modularidade e encaixes

Godot 4.6.1 .NET Debug, SDK 8.0.206, ambiente de 11b, Compatibility, RTX 3060 Laptop, 900 × 600, semente 42. [TesteFigura](../jogo/testes/etapa-11e/TesteFigura.log) repetiu as 12 combinações da 6b. [TesteAnimacao](../jogo/testes/etapa-11e/dados.log) conferiu 12 variantes do Modelo D, três paletas × dois penteados × duas opções de barba. Nos 320 passos do percurso, os três marcadores mantiveram posição e orientação relativas aos pivôs. Três degraus, 16 alternâncias, salto e pouso com vão final de 1,057 voxel. [Painel dos marcadores](../jogo/testes/etapa-11e/encaixes.png) inspecionado. [Cena principal](../jogo/testes/etapa-11e/principal.log) iniciada diretamente pelo executável. Câmeras, colisão e regressões de 0 a 11 passaram.

Comparação com 11d.1 na mesma pose e câmera. Régua, perspectiva nivelada, caminhada e ambas as vistas da floresta idênticas em arquivo. Na margem há variação na água. Os painéis de ciclo, parada e degraus têm diferenças localizadas na segunda figura da primeira linha, entre 366 e 434 pixels na região do tronco. A causa não foi isolada. As proporções projetadas permanecem iguais conforme o [registro da captura](../jogo/testes/etapa-11e/captura.log).

600 poses sem janela em 7,094 ms na primeira execução e mediana de cinco de 8,982 ms. [Fluxo rápido](../jogo/testes/etapa-11e/rapido.log) sem renderização com 10 travessias, fila vazia, hash restaurado e pico de 252.694.528 bytes. Média 7,014 ms, p95 8,304, p99 12,815, pior 59,059 ms. Três quadros acima de 16,67 ms em 600. A execução coincidiu com testes gráficos. Sem série longa de FPS renderizados.

## 11e.1 — Silhueta facial

Mesmo ambiente da 11e, Godot 4.6.1 .NET Debug, RTX 3060 Laptop, Compatibility, 900 × 600, semente 42. [Captura](../jogo/testes/etapa-11e.1/captura.log) e [cena principal](../jogo/testes/etapa-11e.1/principal.log). Comparação frontal com a câmera da 11e. Largura projetada da cabeça na floresta de 125,1 para 121,4 px e na margem de 167,2 para 161,9 px. A régua ortográfica confirma 14 × 12 × 12 e altura total de 25 voxels. Orelhas expostas, mecha elevada, boca curta e gola visível de costas.

[Dados](../jogo/testes/etapa-11e.1/dados.log) com recorte das orelhas, brilhos, duas opções de cabelo, 12 combinações e três encaixes. Passaram cabeça, figura, exploração, salto, colisões e água. Para 600 poses sem janela, primeira medição de 7,323 ms e mediana de cinco de 5,869 ms. [Fluxo rápido sem renderização](../jogo/testes/etapa-11e.1/rapido.log) com dez travessias e hash restaurado. Média 6,898 ms, p95 7,085, p99 8,716 e máximo 11,926 ms. Pico de 243.761.152 bytes. Sem série longa de FPS renderizados.

## 11e.2 — Cabelo em camadas

Godot 4.6.1 .NET Debug, ambiente de 11e, Compatibility, RTX 3060 Laptop, 900 × 600, semente 42. [Cena principal](../jogo/testes/etapa-11e.2/principal.log) executada diretamente pelo Godot. Conferidos [régua](../jogo/testes/etapa-11e.2/regua.png), [topo](../jogo/testes/etapa-11e.2/topo.png), floresta, margem e painéis de movimento. Na [captura](../jogo/testes/etapa-11e.2/captura.log), a largura projetada da cabeça passou de 121,4 a 115,6 px na floresta e de 161,9 a 154,2 px na margem em relação à 11e.1. A régua mantém 14 × 12 × 12 e altura total de 25. Câmera e crânio intactos.

[Dados](../jogo/testes/etapa-11e.2/dados.log) com 12 combinações, olhos, orelhas, três encaixes, salto e movimento aprovados. Passaram cabeça, figura, exploração e água. Para 600 poses sem janela, primeira medição 7,240 ms, mediana de cinco 5,425 ms. [Fluxo rápido](../jogo/testes/etapa-11e.2/rapido.log) sem renderização com dez travessias, hash restaurado, pico de 258.686.976 bytes, média 6,907 ms, p95 7,137, p99 10,333 e pior 14,059 ms. Sem série longa de FPS renderizados.

## 11e.3 — Equilíbrio da silhueta

Mesmo ambiente da 11e, Godot 4.6.1 .NET Debug, RTX 3060 Laptop, Compatibility, 900 × 600, semente 42. [Cena principal](../jogo/testes/etapa-11e.3/principal.log) executada pelo Godot. [Medições e imagens](../jogo/testes/etapa-11e.3/captura.log) conferidas na floresta e na margem. Largura dos ombros de 15,741 para 16,654 voxels (+5,8%). Cabeça com orelhas de 14 × 12 × 12. Na vista nivelada a 75°, recuar de 4,6 para 5,2 blocos reduziu a altura projetada de 202,3 para 178 px. Com 68°, voltou a 202,5 px. A razão largura/altura da cabeça variou de 1,198 a 1,194. Câmera original mantida.

[Animação](../jogo/testes/etapa-11e.3/dados.log) com 12 combinações, 3 encaixes, 3 degraus e 16 alternâncias. Folga lateral mínima de 0,407 voxel e vão após pouso de 1,057 voxel. Apoio, salto, colisões, perspectivas, cabeça, figura, água e floresta passaram. Para 600 poses sem janela, primeira execução de 3,522 ms e mediana de cinco de 3,254 ms.

Fluxo rápido sem renderização, 600 quadros por execução, dez travessias, fila vazia e hash restaurado em ambas. [Primeira](../jogo/testes/etapa-11e.3/rapido.log) com média 7,100 ms, p95 10,601, p99 17,509, pior 34,457, nove quadros acima de 16,67 ms e pico de 262.811.648 bytes. [Repetição](../jogo/testes/etapa-11e.3/repeticao.log) com média 6,905 ms, p95 7,221, p99 10,319, pior 13,252, nenhum acima do limite e pico de 246.820.864 bytes. Sem série longa de FPS renderizados.

## 12a — Continentes v1

Windows x64, i7-12700H, 23,7 GiB, Godot 4.6.1 .NET Debug, SDK 8.0.206. [Prancha conferida](../jogo/testes/etapa-12a/altitude-42.png) em Compatibility, RTX 3060 Laptop, 1080 × 768, VSync desativado. Escala de altitude 0–159 e barra de 256 blocos. [Comandos](../jogo/PROJETO.md).

| Semente | Mínimo | Média | Máximo |
|---|---:|---:|---:|
| 0 | 0 | 52,524 | 107,504 |
| 1 | 0 | 46,894 | 108,441 |
| 2 | 0 | 48,395 | 96,953 |
| 42 | 0 | 49,958 | 94,068 |

Passaram as 65.536 células por semente, os intervalos, cinco repetições, a travessia inversa e a diferenciação entre sementes. A semente 42 produziu o mesmo SHA-256 em [dados](../jogo/testes/etapa-12a/dados.log), [captura](../jogo/testes/etapa-12a/captura.log) e [novo processo](../jogo/testes/etapa-12a/seed-42.log). Sem janela, primeira geração em 29,026 ms, mediana de cinco em 27,680 ms, pico do processo de 137.551.872 bytes. O tempo cobre apenas os campos da 12a. Diagnostico, TesteTerreno e TesteExploracao passaram. Sem classificação de oceano ou costa.

## 12b — Oceano e costa

Ambiente da 12a, Godot 4.6.1 .NET Debug, RTX 3060 Laptop, Compatibility, 1080 × 768. [Litoral](../jogo/testes/etapa-12b/litoral-42.png) e [altitude](../jogo/testes/etapa-12b/altitude-42.png) inspecionados. A captura exercitou o tratamento de Espaço e o retorno ao litoral. [Cena principal](../jogo/testes/etapa-12b/principal.log) executada pelo Godot. Passaram escalas, terreno e exploração.

| Semente | Interior | Costa | Oceano | Depressão |
|---|---:|---:|---:|---:|
| 0 | 39609 | 1265 | 24396 | 266 |
| 1 | 31325 | 1007 | 33174 | 30 |
| 2 | 30319 | 1359 | 33527 | 331 |
| 42 | 34942 | 1410 | 28596 | 588 |

A ilha sintética de 7 × 7 manteve o centro isolado mesmo com contato diagonal e o conectou após a abertura de um canal abaixo de 48. As 49 células do caso inicial coincidiram com o esperado. Na [semente 42](../jogo/testes/etapa-12b/seed-42.log), classificação em 1,315 ms na primeira execução sem janela e mediana de 1,380 ms em cinco repetições. A [captura](../jogo/testes/etapa-12b/captura.log) repetiu o hash do litoral e preservou o hash de altitude da 12a.

## 13a — Lagos e extravasores

Godot 4.6.1 .NET Debug no ambiente da 12a, RTX 3060 Laptop, Compatibility, 1080 × 768. [Captura](../jogo/testes/etapa-13a/captura.log) com alternância de vistas e marcadores. Inspecionados lagos com e sem saídas, litoral e altitude. [Cena principal](../jogo/testes/etapa-13a/principal.log) iniciada pelo executável. Passaram diagnóstico, terreno, exploração e água.

| Semente | Lagos | Células inundadas | Maior área em células |
|---|---:|---:|---:|
| 0 | 612 | 6582 | 1453 |
| 1 | 558 | 4614 | 666 |
| 2 | 466 | 3320 | 378 |
| 42 | 539 | 4962 | 894 |

[Testes](../jogo/testes/etapa-13a/dados.log) em grades de 9 × 9. Planalto seco, bacia fechada com nível 80 e empate estável, duas bacias encadeadas nos níveis 55 e 68, soleira rebaixada e duas bacias com saída comum. Conferidos profundidade positiva, área, nível constante, margem e saída adjacente em todos os mapas. IDs e registros iguais em cinco repetições. Na semente 42, hashes idênticos entre processos e hashes anteriores preservados. Sem janela, resolução dos lagos em 39,455 ms na primeira execução e 35,682 ms de mediana em cinco repetições. Pico do processo de 138.428.416 bytes.

## 13b — Drenagem e fluxo acumulado

Godot 4.6.1 .NET Debug, ambiente da 12a, RTX 3060 Laptop, Compatibility, 1080 × 768. [Fluxo](../jogo/testes/etapa-13b/fluxo-42.png) e [direções](../jogo/testes/etapa-13b/direcoes-42.png) inspecionados junto às vistas de lagos, litoral e altitude. A [cena principal](../jogo/testes/etapa-13b/principal.log) abriu pelo executável. Passaram diagnóstico, terreno, exploração, água e regressões de 12a a 13a.

| Semente | Contribuição | Oceano | Borda seca | Caminho máximo em passos |
|---|---:|---:|---:|---:|
| 0 | 41140 | 40212 | 928 | 295 |
| 1 | 32362 | 29472 | 2890 | 197 |
| 2 | 32009 | 30948 | 1061 | 130 |
| 42 | 36940 | 34728 | 2212 | 178 |

[Testes](../jogo/testes/etapa-13b/dados.log) em planalto, bacia fechada, bacias encadeadas, superfície na cota do mar e oceano integral. Nas quatro sementes, o percurso direto a partir de cada uma das 65.536 células terminou no oceano ou na borda sem ciclos nem subidas. A contagem direta coincidiu com a acumulação topológica em cada célula. Todos os extravasores foram respeitados e a soma nas saídas coincidiu com a entrada.

Na semente 42, os três vetores repetiram-se em cinco execuções e o hash coincidiu com o da [captura](../jogo/testes/etapa-13b/captura.log) e de [outro processo](../jogo/testes/etapa-13b/seed-42.log). Drenagem sem janela em 7,891 ms na primeira geração e 5,985 ms na mediana de cinco. Pico do processo de 140.963.840 bytes. Vetores persistentes de drenagem ocupam 768 KiB.

## 13c — Rios

Godot 4.6.1 .NET, Debug, 256 × 256. Na [semente 42](../jogo/testes/etapa-13c/seed-42.log), a extração levou 3,320 ms na primeira execução e 2,693 ms na mediana de cinco. Pico do processo inteiro de 142.716.928 bytes. SHA-256 dos canais igual na captura e em modo headless, 24B7585E2AB397BEB8B3B2DECFD1374F0DFECE7B37EA5C1D032A0087ACB06665.

| Semente | Células de canal | Nascentes | Confluências | Percurso destacado |
|---|---:|---:|---:|---|
| 0 | 1933 | 116 | 28 | 24 trechos até o oceano |
| 1 | 1601 | 97 | 21 | 22 até o oceano |
| 2 | 1584 | 98 | 23 | 35 até o lago |
| 42 | 1629 | 104 | 25 | 27 até o lago |

Continuidade, profundidade positiva, nível e fundo não crescentes passaram nas quatro sementes. A confluência sintética confirmou a soma do fluxo e o trecho comum até o mar. No [mapa](../jogo/testes/etapa-13c/rios-42.png), a rota de (164, 91) até (185, 87) mede 108 blocos. Nove trechos saem pelo limite seco do mapa 42. Sete capturas conferidas. Cena principal iniciada pelo executável e regressões Diagnostico, TesteTerreno, TesteExploracao e TesteAgua aprovadas.

## 14 — Clima

Godot 4.6.1 .NET, Debug, 256². Geração isolada do clima sem janela, mediana de cinco repetições por semente. Intervalos observados fora do oceano.

| Semente | Temperatura | Umidade final | Células com evaporação | Mediana (ms) |
|---|---|---|---:|---:|
| 0 | −0,646 a 0,750 | 0,159 a 0,856 | 3080 | 76,141 |
| 1 | −0,800 a 0,790 | 0,149 a 0,852 | 4786 | 60,716 |
| 2 | −0,674 a 0,904 | 0,138 a 0,850 | 5485 | 58,392 |
| 42 | −0,736 a 0,951 | 0,123 a 0,850 | 6545 | 69,192 |

Na [semente 42](../jogo/testes/etapa-14/seed-42.log), primeira geração em 71,041 ms e pico do processo de 158.162.944 bytes. SHA-256 do clima igual em dados.log, seed-42.log e [captura.log](../jogo/testes/etapa-14/captura.log), 61F68802530C4B1596BCD4C2511962C1FD4771662F0541CF0228267A9E51B1CD. Hashes anteriores iguais aos da 13c nessa semente.

Passaram empates, amostra única, 65.536 valores constantes com posto 0,5 em todas as posições, resfriamento por altitude e evaporação somente acima de 0,4. As 17 capturas foram conferidas, incluindo a alternância por C e Espaço. Cena principal iniciada pelo executável. Diagnostico, TesteTerreno, TesteExploracao e TesteAgua passaram.

## 15 — Biomas

Mesmo equipamento da etapa 0, Godot 4.6.1 .NET Debug. Tempos em ms sem janela para o mapa inteiro de 256². A primeira medida inclui os resumos iniciais da cena. A mediana cobre cinco gerações completas sem desenho, validação ou hash. Pico residente do processo durante os testes. Painéis em OpenGL Compatibility, 1080×768.

| Painel | Histograma e hashes | Terra | Maior bioma em terra | Frio | Mediana | Pico MiB |
|---|---|---:|---:|---:|---:|---:|
| [0](../jogo/testes/etapa-15/vista-painel-0.png) | [0](../jogo/testes/etapa-15/seed-0.log) | 49,78% | Floresta 32,90% | 242,837 | 164,486 | 192,1 |
| [1](../jogo/testes/etapa-15/vista-painel-1.png) | [1](../jogo/testes/etapa-15/seed-1.log) | 39,90% | Floresta 22,30% | 253,782 | 175,212 | 182,0 |
| [2](../jogo/testes/etapa-15/vista-painel-2.png) | [2](../jogo/testes/etapa-15/seed-2.log) | 41,36% | Floresta 29,54% | 280,193 | 164,733 | 174,4 |
| [42](../jogo/testes/etapa-15/vista-painel-42.png) | [42](../jogo/testes/etapa-15/seed-42.log) | 46,31% | Floresta 25,70% | 267,353 | 174,853 | 191,5 |

As referências 0, 1 e 2 e a semente adicional 42 exibiram todas as classes. Os 11 casos sintéticos passaram. Os hashes diferem entre sementes e se repetem nas cinco gerações e na execução gráfica de cada uma. Drenagem sem ciclos, canais contínuos e sem árvores em água ou deserto. Os registros incluem áreas de lagos, relevo e comprimentos da rede e do percurso destacado.

Conferidos quatro painéis e dezesseis mapas de 256². Na semente 42, neve no alto ao norte, deserto no sudoeste, floresta a leste e percurso de 108 blocos até um lago. A cena principal abriu pelo executável. Diagnostico, TesteTerreno, TesteExploracao e TesteAgua passaram.

## 16a — Exploração continental

Mesmo hardware da etapa 0. Godot 4.6.1 .NET Debug, OpenGL Compatibility, 1152×768, VSync desligado, semente 42. [Percurso da fase A](../jogo/testes/etapa-16a/percurso.log) deslocado para o continente, 168 blocos a leste e retorno. Três voltas de 3.600 passos a 60 Hz. Cada uma cruzou 10 fronteiras e instalou 48 chunks, com até 46 seções, 4 pedidos pendentes e 2 tarefas ativas. Todas retornaram a 16 chunks, 36 seções, 40.717 faces, fila vazia e hash C919374C4645647E04CE9567FD6B772F683E07A8916C4F17D4B884E6BD4573B7.

| Volta | FPS | Média ms | p95 ms | p99 ms | Pior ms | Acima de 16,67 ms | RSS final MiB |
|---|---:|---:|---:|---:|---:|---:|---:|
| 1 | 241,01 | 4,149 | 4,225 | 4,341 | 9,867 | 0 | 289,5 |
| 2 | 241,03 | 4,149 | 4,220 | 4,344 | 6,184 | 0 | 293,1 |
| 3 | 240,34 | 4,161 | 4,250 | 4,520 | 28,691 | 4 | 293,2 |

Pico residente de 299 MiB. A média atende à meta. Quatro quadros excederam o orçamento na terceira volta. O registro agregado não isola a causa. A primeira janela do percurso levou 34,215 ms para preencher, 251,007 ms para malhas e 35,651 ms para envio, sem incluir geração global.

[Validação da cena principal](../jogo/testes/etapa-16a/principal.log) e [mapa](../jogo/testes/etapa-16a/mapa.png). A começou no chunk (10,21), com topo de 33 a 74 e 800 colunas costeiras. B começou em (12,17), com topo de 29 a 69 e 944 colunas costeiras. Ambas incluem canais no mapa 2D. Cada janela apresentou 12 tons, 16.384 colunas verificadas, 1.572 posições de margem comparadas com os vizinhos e hash idêntico em ordem inversa. O personagem estava apoiado no topo nas duas posições. Sem malha líquida nesta etapa.

A navegação por M, setas e retorno ao jogo passou. A cena independente rodou manualmente por 420 quadros com encerramento externo do teste. A captura separada passou pelo ciclo de nove vistas. Conferidas as imagens de exploração, janelas e mapas. As sementes 0, 1, 2 e 42 conservaram os hashes de biomas da 15. Diagnostico, TesteTerreno, TesteExploracao, TesteAgua e o percurso continental acelerado passaram.

## 16b — Água continental

Godot 4.6.1 .NET Debug, mesmo equipamento da etapa 0. A [validação da cena principal](../jogo/testes/etapa-16b/principal.log) conferiu o preenchimento até a superfície, a geometria da água, a colisão no sólido e a igualdade dos blocos ao gerar as janelas em ordem inversa. A teve 7.969 colunas molhadas e B teve 8.470. Foram comparadas 1.572 posições de margem por janela. O [mapa](../jogo/testes/etapa-16b/mapa.png) permaneceu manual com M. A cena independente abriu e a captura percorreu nove vistas. Foram inspecionadas 14 imagens, incluindo a [vista superior do rio](../jogo/testes/etapa-16b/rio-superior.png).

| Semente | Trechos | Travessias entre chunks | Desníveis no eixo | Largura inicial | Passos por faces | Chunks na rota | Destino |
|---|---:|---:|---:|---:|---:|---:|---|
| [0](../jogo/testes/etapa-16b/seed-0.log) | 1933 | 245 | 1621 | 1,75 | 96 | 5 | Oceano |
| [1](../jogo/testes/etapa-16b/seed-1.log) | 1601 | 205 | 1597 | 1,50 | 88 | 4 | Oceano |
| [2](../jogo/testes/etapa-16b/seed-2.log) | 1584 | 200 | 1480 | 1,61 | 140 | 5 | Lago |
| [42](../jogo/testes/etapa-16b/seed-42.log) | 1629 | 195 | 1348 | 1,57 | 108 | 5 | Lago |

Os testes cobriram quatro diagonais sintéticas, todos os eixos de canal, saídas ativas e colunas de oceano e lago. Em cada semente foi seguida uma rota estreita nos voxels gerados. Na 42 a rota vai de (657,365) a (741,349). Diagnostico, TesteTerreno, TesteExploracao e TesteAgua passaram.

[Percurso](../jogo/testes/etapa-16b/percurso.log) em OpenGL Compatibility 1152×768, VSync desligado, 42. Três voltas de 60 s, cada uma com 10 cruzamentos, 48 chunks instalados e retorno a 36 seções, 50.066 faces, fila vazia e hash 7BB01EB0A425F1FC5051ED56C3B2F384E92D8996C197BE29213B6696311D287D. Pico residente de 296,2 MiB. Primeira janela com 34,748 ms de preenchimento, 262,697 ms de malha e 51,797 ms de envio.

| Volta | FPS | Média ms | p95 ms | p99 ms | Pior ms | Acima de 16,67 ms | Desenhos forçados |
|---|---:|---:|---:|---:|---:|---:|---:|
| 1 | 230,84 | 4,332 | 5,907 | 8,029 | 40,264 | 2 | 841 |
| 2 | 144,96 | 6,899 | 8,480 | 9,171 | 14,590 | 0 | 8698 |
| 3 | 158,51 | 6,309 | 8,338 | 9,173 | 358,296 | 3 | 7226 |

A média ficou dentro da meta. O pico de 358,296 ms merece acompanhamento. O maior envio da terceira volta foi 8,64 ms. O registro agregado não identifica a causa da pausa. A quantidade de desenhos forçados pelo teste difere da 16a, impedindo atribuir toda a diferença de FPS à água.

## 16b.1 — Caminhada e corrida

Godot 4.6.1 .NET Debug, OpenGL Compatibility, equipamento da etapa 0, semente 42. [Cena principal](../jogo/testes/etapa-16b.1/principal.log) a 1152×768 com eventos simulados de S e Shift. Em três intervalos de um segundo, o personagem percorreu 3,999, 7,698 e 4,299 blocos, terminando cada trecho a 4, 8 e 4 blocos/s. A variação de velocidade foi limitada a 0,4 bloco/s por passo de 1/60 s. O repouso foi recuperado ao soltar as teclas.

Amostragem a 1200 Hz mediu abertura longitudinal máxima entre os pivôs das botas de 8,000 voxels andando e 9,536 correndo. O apoio em velocidade estável compensou o deslocamento no plano. Apenas a corrida teve suspensão. Foram conferidas quatro imagens, incluindo [caminhada](../jogo/testes/etapa-16b.1/caminhada.png) e [corrida](../jogo/testes/etapa-16b.1/corrida.png). Passaram os testes de diagonal, impulso, pouso, degrau e bloqueio nas duas velocidades. TesteAnimacao, TesteExploracao e TesteAgua passaram.

[Percurso](../jogo/testes/etapa-16b.1/percurso.log) com VSync desligado. Em cada sentido, 10 s de caminhada e corrida até completar 168 blocos. Cada volta de 60 s cruzou dez fronteiras, instalou 48 chunks e terminou com fila vazia e o mesmo hash da 16b. Pico residente de 357,4 MiB.

| Volta | FPS | Média ms | p95 ms | p99 ms | Pior ms | Acima de 16,67 ms |
|---|---:|---:|---:|---:|---:|---:|
| 1 | 224,38 | 4,457 | 5,859 | 7,647 | 28,575 | 3 |
| 2 | 225,10 | 4,442 | 5,761 | 7,466 | 61,514 | 10 |
| 3 | 222,90 | 4,486 | 5,939 | 8,300 | 31,118 | 15 |

A média atingiu a meta nas três voltas. Ocorreram 28 quadros acima do orçamento entre 40.345 quadros. Não houve desenhos forçados. As condições e velocidades mudaram desde a 16b, portanto a diferença de FPS não mede isoladamente o custo da animação.

## 16b.2 — Câmera de exploração

Godot 4.6.1 .NET Debug, OpenGL Compatibility, equipamento da etapa 0, semente 42. [Cena principal](../jogo/testes/etapa-16b.2/principal.log) com entradas simuladas. A rotação de 360°, a visão baixa e superior, o zoom de 2,4 a 9 blocos, o retorno de V e M e o salto passaram. Quatro imagens conferidas. A cena do F6 abriu separadamente. TesteAnimacao, TesteExploracao, TesteAgua e TesteContinentes passaram.

Em degraus sintéticos de ±1 bloco a 60 Hz, o deslocamento vertical máximo do alvo foi 0,1358 bloco por atualização em ambos os sentidos. No trecho de caminhada e corrida da cena, quatro subidas tiveram o mesmo máximo. A altura visual acompanhou o salto em 2,20 blocos. Parede e quina limitaram a distância a 2,34 blocos sem colisão com a água. Ao liberar, a distância passou a 2,687 no primeiro passo e recuperou o zoom original.

Em 3.600 consultas isoladas de colisão, mediana de 0,0077 ms, p99 de 0,0127 ms e máximo de 0,1055 ms na última execução. A medição isola a órbita em torno do ponto inicial e exclui geração, envio de malhas e desenho.

[Percurso de três voltas](../jogo/testes/etapa-16b.2/percurso.log) a 1152×768, VSync desligado. Cada volta de 60 s alternou caminhada e corrida, cruzou dez fronteiras e terminou com 16 chunks, fila vazia e o mesmo hash da 16b.1. Pico de memória residente de 310,1 MiB.

| Volta | FPS | Média ms | p95 ms | p99 ms | Pior ms | Acima de 16,67 ms | Desenhos forçados |
|---|---:|---:|---:|---:|---:|---:|---:|
| 1 | 218,30 | 4,581 | 6,980 | 11,273 | 26,823 | 15 | 0 |
| 2 | 150,84 | 6,629 | 10,265 | 15,286 | 352,995 | 57 | 5740 |
| 3 | 144,82 | 6,905 | 8,187 | 9,555 | 24,655 | 4 | 8690 |

A média passou nas três voltas. A pausa de 352,995 ms continua sem causa isolada. O maior envio da segunda volta foi 20,23 ms. O uso de desenhos forçados pelo teste nas duas últimas voltas limita a comparação com a 16b.1. A suavização vertical não elimina pausas de processamento.

## 16b.3 — Física aquática

Godot 4.6.1 .NET Debug, OpenGL Compatibility, equipamento da etapa 0, semente 42. [Teste na cena do F5](../jogo/testes/etapa-16b.3/principal.log) com entradas simuladas. Queda de oito blocos sobre o canal em (513,229), quatro blocos de profundidade. A menor distância dos pés até o fundo foi 2,901 blocos e a imersão estabilizou em 1,099 bloco. O personagem [flutuou](../jogo/testes/etapa-16b.3/superficie.png), [mergulhou](../jogo/testes/etapa-16b.3/mergulho.png) com Ctrl, voltou sem salto, subiu mais rápido com Espaço e alcançou a [margem](../jogo/testes/etapa-16b.3/margem.png) a oito blocos. A figura ainda usa a postura anterior.

Na piscina sintética, velocidades de 2,6 no raso, 3 em natação normal e 5 blocos/s em natação rápida. Passaram a colisão com o fundo, o retorno à superfície, a saída com um degrau, o bloqueio sob teto e o barranco alto. Passaram também TesteAnimacao, TesteExploracao, TesteAgua, TesteContinentes e o percurso rápido.

[Percurso de exploração](../jogo/testes/etapa-16b.3/percurso.log), 1152×768, VSync desligado. Três voltas de 60 s, dez fronteiras por volta, fila vazia e mesmo hash no retorno. Pico residente de 298,6 MiB e nenhum desenho forçado. O percurso mede exploração geral, não natação contínua. A série começou antes dos ajustes finais de contato com o leito e de transição para o raso. O teste do F5 e o percurso acelerado foram executados na versão final.

| Volta | FPS | Média ms | p95 ms | p99 ms | Pior ms | Acima de 16,67 ms |
|---|---:|---:|---:|---:|---:|---:|
| 1 | 211,73 | 4,723 | 8,097 | 10,217 | 30,766 | 12 |
| 2 | 201,43 | 4,965 | 8,631 | 10,692 | 26,051 | 18 |
| 3 | 223,60 | 4,472 | 6,507 | 9,216 | 17,518 | 5 |

## 16b.4 — Animação e visão aquática

Godot 4.6.1 .NET Debug, OpenGL Compatibility, equipamento da etapa 0, semente 42. [Cena principal](../jogo/testes/etapa-16b.4/principal.log) com entradas simuladas. Em 180 passos a 60 Hz, após o aquecimento inicial foram observadas 7 alternâncias das mãos e 14 das pernas. A transformação em terra voltou à original. No rio (513,229), a imersão em repouso foi de 1,099 bloco. Passaram mergulho, troca de perspectiva, câmera fora da água com jogador submerso, reentrada, recuperação do ambiente e saída na margem. Conferidas sete imagens, incluindo [perfil](../jogo/testes/etapa-16b.4/perfil.png), [mergulho](../jogo/testes/etapa-16b.4/mergulho.png) e [primeira pessoa](../jogo/testes/etapa-16b.4/submersa.png). TesteAnimacao, TesteExploracao, TesteAgua e TesteContinentes passaram.

[Percurso geral](../jogo/testes/etapa-16b.4/percurso.log) a 1152×768, VSync desligado. Cada volta de 60 s cruzou dez fronteiras, instalou 48 chunks e retornou com a fila vazia e o mesmo hash da 16b.3. Pico residente de 290,9 MiB. Sem desenhos forçados. Estas medidas abrangem a exploração geral, sem isolar o custo da câmera submersa.

| Volta | FPS | Média ms | p95 ms | p99 ms | Pior ms | Acima de 16,67 ms |
|---|---:|---:|---:|---:|---:|---:|
| 1 | 240,68 | 4,155 | 4,253 | 4,375 | 17,874 | 1 |
| 2 | 240,60 | 4,156 | 4,242 | 4,383 | 22,815 | 3 |
| 3 | 240,75 | 4,154 | 4,233 | 4,362 | 16,596 | 0 |

## 16c — Integração visual

Godot 4.6.1 .NET Debug, equipamento da etapa 0, RTX 3060 Laptop, OpenGL Compatibility, 1152×768, semente 42. [Cena principal](../jogo/testes/etapa-16c/principal.log) e [painel independente](../jogo/testes/etapa-16c/vista-painel-42.png) executados pelo Godot. As duas janelas de 128² coincidiram com a regeneração inversa, inclusive nas emendas. Conferidos os panoramas A e B, costa, barranca, rio, vegetação e escala. Das 952 raízes verificadas no continente, cinco ficam em A. O recorte apresentou 29 topos de pedra, 186 tufos, 10 topos de arbusto e oito tons de terreno vegetal. Figura de 2,27 blocos junto a carvalho de 18. A física percorreu 171 pontos de apoio no mundo instalado, do bosque à margem e ao mirante, com alturas de 61, 60 e 74. As fotos dos pontos foram feitas com reposicionamento. Câmera, locomoção, animação, água, floresta, exploração e mapa passaram nas regressões.

[Carga](../jogo/testes/etapa-16c/inicio.log) da instanciação até a cena pronta, incluindo mapa e colisão, sem a abertura do motor. Primeira de 752,89 ms e mediana das cinco seguintes de 574,05 ms. 42 seções, 63.395 faces e 126.790 triângulos.

| Componente em ms | Primeira | Mediana quente |
|---|---:|---:|
| Mapa | 247,444 | 201,959 |
| Preenchimento | 29,352 | 26,424 |
| Vegetação e detalhes | 53,974 | 23,241 |
| Malha | 271,704 | 244,937 |
| Envio | 40,851 | 29,487 |

[Percurso](../jogo/testes/etapa-16c/percurso.log) sem VSync. Três voltas de 60 s com desvio de cinco blocos após 153 a leste para contornar um tronco. Cada volta cruzou dez fronteiras, instalou 48 chunks e voltou ao hash inicial com fila vazia. Máximos de 59 seções, 16 chunks residentes, quatro pedidos, dois trabalhadores e 356,5 MiB. Movimento incluindo colisão consumiu 502, 1319 e 651 ms acumulados.

| Volta | FPS | Média ms | p95 ms | p99 ms | Pior ms | Acima de 16,67 ms | Desenhos forçados |
|---|---:|---:|---:|---:|---:|---:|---:|
| 1 | 174,67 | 5,725 | 7,965 | 9,118 | 38,966 | 3 | 5661 |
| 2 | 149,68 | 6,681 | 12,670 | 18,172 | 405,566 | 128 | 2254 |
| 3 | 141,66 | 7,059 | 9,101 | 13,440 | 71,729 | 30 | 7158 |

A média atende à meta, com pior regularidade que na 16b.4. A segunda volta teve pico de envio de 49,27 ms, insuficiente para explicar sozinho o quadro de 405,566 ms. Causa não isolada. O desvio e os desenhos forçados limitam a comparação direta com a etapa anterior.

## 17 — Lote da fase C e investigação dos quadros lentos

Windows x64, i7-12700H, 23,7 GiB, RTX 3060 Laptop, Godot 4.6.1 .NET Debug, SDK 8.0.206. [Comandos e definições](../jogo/PROJETO.md#etapa-17--lote-e-diagnóstico-de-quadros). Compilação passou sem erros ou avisos. Alterações nos testes TesteContinentes, TesteContinentes.Lote, TesteContinentes.Biomas e TesteFluxo, registros em jogo/testes/etapa-17 e documentação. Sem alteração do gerador, do personagem ou dos controles.

### Sementes e determinismo

- **Passou** em dois processos Godot sem janela, 0 a 29 sem substituições. [Direto](../jogo/testes/etapa-17/direto.csv) e [inverso](../jogo/testes/etapa-17/inverso.csv) idênticos byte a byte, SHA-256 AE0C2EFEDE25E35FDFF3DC26430C83839A6EA6C815196EF43C45E764F5A9A898. Trinta mapas distintos. Os hashes das janelas iniciais coincidiram com os 16 chunks gerados em ordem inversa. Apoio inicial confirmado.
- **Passou** na drenagem. Em cada execução, 1.966.080 origens verificadas até a saída, zero ciclos, conservação de fluxo e continuidade dos canais. Maior percurso fluvial de nascente até saída com 41 células na semente 22. [Registros diretos](../jogo/testes/etapa-17/direto.log) e [inversos](../jogo/testes/etapa-17/inverso.log).
- **Passou** na diversidade das referências 0, 1 e 2 e na inspeção do [painel das 30 sementes](../jogo/testes/etapa-17/painel.png). Maior proporção terrestre de um bioma de 32,901% para floresta na 0. A única ausência foi Montanha na [23](../jogo/testes/etapa-17/seed-23.log). A altura máxima chegou a 98,647 blocos, mas todas as 1.987 células terrestres com altura ≥77 receberam Neve pela prioridade do frio. Exceção de composição fora das referências, sem falha de drenagem.
- Água entre 40,87% na 25 e 69,71% na 14. A diferença acompanha sobretudo a área oceânica, de 16.719 a 42.254 células. Na 14, só 145 células terrestres alcançam 77 blocos. A 21 alcança 120,94 blocos e tem 153 nascentes, com 18.421 células terrestres nessa faixa alta. O [maior lago](../jogo/testes/etapa-17/seed-26.log) na 26 tem 4.454 células, com margem, nível e extravasor válidos. Regressões completas do mapa passaram com --teste --seed=N para 14, 21, 23, 25, 26 e 42.
- **Passou** nos tempos. [Primeira bateria](../jogo/testes/etapa-17/tempos-direto.csv) e [segunda bateria](../jogo/testes/etapa-17/tempos-inverso.csv) mediram 123,731 a 338,119 ms por mapa e 359,467 a 1.012,477 ms por janela em CPU após preparar a fonte. Pico residente de 221,6 MiB no lote.

### Exploração na semente 42

**Passou** nas metas de carga, memória e média de quadro. OpenGL Compatibility, 1152×768. [Carga gráfica](../jogo/testes/etapa-17/inicio.log) até colisão pronta, 746,21 ms na primeira e 585,85 ms na mediana de cinco aquecidas. Respectivamente, em ms, mapa 248,412 / 201,464, preenchimento 29,601 / 27,177, vegetação 54,097 / 22,842, malha 260,758 / 249,515 e envio 40,385 / 29,207. Mesmas 42 seções, 63.395 faces e 126.790 triângulos da 16c.

[Percurso instrumentado](../jogo/testes/etapa-17/percurso.log) de 60 s por volta, sem VSync, mesma câmera e desvio da 16c. Cada volta cruzou dez fronteiras e instalou 48 chunks. Máximos de quatro pedidos, dois trabalhadores, 59 seções e 341,3 MiB. Retorno com 16 chunks, fila vazia, hash da 16c e [imagem conferida](../jogo/testes/etapa-17/retorno.png). Movimento com colisão acumulou 843, 945 e 859 ms.

| Volta | FPS | Média ms | p95 ms | p99 ms | Pior ms | Acima de 16,67 ms | RSS final MiB |
|---|---:|---:|---:|---:|---:|---:|---:|
| 1 | 236,06 | 4,236 | 4,682 | 6,554 | 64,877 | 7 | 328,9 |
| 2 | 235,12 | 4,253 | 4,823 | 6,932 | 22,121 | 3 | 330,0 |
| 3 | 238,97 | 4,185 | 4,670 | 5,276 | 12,290 | 0 | 328,6 |

**Causa histórica não verificada.** O quadro de 405,566 ms da 16c não reapareceu. Em 42.611 quadros houve dez acima do orçamento, três com instalação de chunk e dois desses com pausa do GC. O pior ocorreu no tick 2408 da primeira volta, com 0,330 ms na simulação, 64,546 ms aguardando ProcessFrame, sem tarefa de chunk ativa, envio ou pausa gerenciada. A terceira volta percorreu a mesma região sem exceder o orçamento. Não há evidência de travamento reproduzível nessa coordenada. A espera inclui motor, renderização e agendamento do sistema. O registro não separa esses custos. Não houve desenhos forçados nesta série, contra 15.073 na 16c. A diferença entre séries impede atribuir a melhora a uma correção. A instrumentação fica disponível para capturar recorrências.

## 18a — Variações e modelos

Godot 4.6.1 .NET Debug, SDK 8.0.206, equipamento da etapa 0, OpenGL Compatibility, 1152×768, sincronização do projeto. [Comandos](../jogo/PROJETO.md#etapa-18a--galeria-de-aparência). Compilação passou sem avisos ou erros. Mudanças em Figuras/Aparencia, ModeloD, Avatar, Calca.gdshader e na cena e script TesteAparencia. Sem aleatoriedade na aparência.

- **Passou** na [grade](../jogo/testes/etapa-18a/grade.log). Três espécies × dois corpos × quatro cortes × três barbas. As 144 vistas em tons de cinza foram abertas e conferidas. O teste encontrou 72 máscaras laterais distintas. Paletas de quatro peles, seis cabelos e quatro íris por espécie. Conferidos o recorte oco, a ponta da orelha e a presença dos olhos.
- **Passou** na inspeção de [Vareli regular](../jogo/testes/etapa-18a/Vareli-Regular.png) e [robusto](../jogo/testes/etapa-18a/Vareli-Robusto.png), [Silvane regular](../jogo/testes/etapa-18a/Silvane-Regular.png) e [robusto](../jogo/testes/etapa-18a/Silvane-Robusto.png), [Brumor regular](../jogo/testes/etapa-18a/Brumor-Regular.png) e [robusto](../jogo/testes/etapa-18a/Brumor-Robusto.png). [Seis modelos coloridos](../jogo/testes/etapa-18a/modelos.png) conferidos de frente e perfil.
- Montagem das páginas de 12 figuras entre 676 e 1.064 ms. Seis figuras coloridas em 317 ms. Pico residente de 360,7 MiB. A troca de página é síncrona e pode pausar a galeria. Estes tempos medem montagem e não FPS. Não havia galeria equivalente na 17.
- **Passou** na abertura da [cena principal](../jogo/testes/etapa-18a/f5.log) na semente 42, com as mesmas 42 seções e 63.395 faces da 17, e da [galeria](../jogo/testes/etapa-18a/f6.log) via linha de comando. TesteAnimacao, TesteExploracao, TesteAgua e TesteContinentes passaram. Navegação manual por teclado não verificada. Criação interativa e escolha de classe permanecem fora da etapa.

## 18b — Criação e prévia interativa

Godot 4.6.1 .NET Debug, SDK 8.0.206, máquina da etapa 0, Compatibility, 1152×768, VSync desligado no projeto. [Comandos](../jogo/PROJETO.md#etapa-18b--criar-e-testar-um-personagem). Compilação passou sem avisos ou erros. Arquivos de implementação em Criacao.tscn, Criacao.cs, Criacao.Teste.cs, Terreno.cs, Figuras/ModeloD.cs e Voxels/Grade.cs.

- **Passou** no [teste gráfico](../jogo/testes/etapa-18b/criacao.log) com eventos simulados. [Abertura](../jogo/testes/etapa-18b/inicio.png), seis modelos, preservação de nome, apoio, espaço entre mangas e mãos, nove opções de edição, giro por arrasto, roda e F2. Conferidos [manual de frente](../jogo/testes/etapa-18b/manual.png), [perfil](../jogo/testes/etapa-18b/perfil.png) e [retorno](../jogo/testes/etapa-18b/retorno.png).
- **Passou** na comparação de geometria, cores e movimento nas entradas com [Paladino](../jogo/testes/etapa-18b/paladino.png) [no mundo](../jogo/testes/etapa-18b/mundo-modelo.png) e [criação manual no mundo](../jogo/testes/etapa-18b/mundo-manual.png). Semente 42, 42 seções e 63.395 faces. Conferidas as sete imagens. As cenas equivalentes ao F5 e F6 também abriram pela linha de comando, sem validação automática e com encerramento temporizado externo.
- **Passou** nas regressões TesteAnimacao, TesteExploracao, TesteAgua, TesteContinentes e [TesteAparencia](../jogo/testes/etapa-18b/grade.log). As seis grades estruturais de 18a mantiveram os hashes de imagem. O PNG colorido mudou, sem diferença aparente na inspeção. A verificação adicional confirmou vértices, cores e índices idênticos entre a varredura integral e a otimizada em todas as peças dos seis modelos. A causa da diferença no PNG não foi isolada.
- Mediana de 23,21 ms e máximo de 30,95 ms no processamento síncrono dos cliques do teste, incluindo a tentativa sem nome e sem contabilizar a apresentação do quadro. Pico de 339,3 MiB. Montagem da galeria colorida em 92,67 ms frente a 316,82 ms em 18a. Escolha de classe, equipamento e persistência fora do escopo.

## 18b.1 — Pescoço da Silvane

Godot 4.6.1 .NET Debug, SDK 8.0.206, equipamento da etapa 0, Compatibility, 1152×768. [Comandos](../jogo/PROJETO.md#18b1--conferir-a-silvane). Compilação passou sem erros nem avisos. Alterados Figuras/ModeloD.cs e Criacao.Teste.cs.

- **Passou** na cena Criacao.tscn do F6, executada pelo console com eventos simulados. Conferidas vistas frontal, lateral e traseira do Patrulheiro e Mago [antes](../jogo/testes/etapa-18b.1/antes/) e [depois](../jogo/testes/etapa-18b.1/). A faixa loira sob o queixo saiu da vista frontal. As capturas inicio.png e paladino.png mantiveram o mesmo SHA-256 individual de antes, cobrindo Vareli e Brumor.
- **Passou** no [teste de criação](../jogo/testes/etapa-18b.1/criacao.log). Conferidos os seis modelos, nome, apoio, vão das mãos, edição, giro, zoom, F2 e correspondência de malhas e cores nas duas entradas no mundo com semente 42. TesteAnimacao, TesteExploracao, TesteAgua e TesteContinentes passaram.
- Cliques com mediana de 22,30 ms e máximo de 25,64 ms, contra 23,21 e 30,95 ms em 18b. Pico de 339,3 MiB. Sem mudança de animação. Não se repetiu o percurso de FPS nesta revisão visual.

## 18b.2 — Caminhada e laboratório

Godot 4.6.1 .NET Debug, SDK 8.0.206, equipamento da etapa 0, Compatibility, 1152×768, VSync desligado. [Comandos](../jogo/PROJETO.md#18b2--laboratório-de-animações). Compilação passou sem erros ou avisos. Alterados Avatar, Passada, Calca.gdshader, TesteAnimacao e Terreno.Locomocao. Adicionados Laboratorio.tscn e scripts de cena e validação.

- **Passou** no [laboratório](../jogo/testes/etapa-18b.2/lab.log). 240 amostras por modelo, seis modelos, folga mínima entre manga e punho de 1,8183 voxel de figura e erro máximo de apoio de 0,000002 voxel na caminhada em piso plano. Conferidos pausa, avanço e retorno por quadro, cinco ritmos e igualdade da pose de corrida a 20%. Cena normal aberta também sem modo de teste.
- **Passou** na inspeção das 18 comparações de frente, perfil e costas, das quatro fases do Patrulheiro, da corrida e das três capturas da exploração. [Pasta com as 26 imagens](../jogo/testes/etapa-18b.2/), [contato](../jogo/testes/etapa-18b.2/fase-0.png) e [passagem](../jogo/testes/etapa-18b.2/fase-1.png).
- **Passou** na [exploração](../jogo/testes/etapa-18b.2/f5.log) com entradas simuladas e semente 42. Caminhada a 4 blocos/s sem suspensão, corrida a 8, desaceleração e parada. [Animação](../jogo/testes/etapa-18b.2/TesteAnimacao.log) com três degraus, 24 alternâncias, salto e pouso. Após ajustar o arco, o máximo de deslocamento da mão caiu de 1,303 para 1,219 voxel por quadro, dentro do limite anterior de 1,25. TesteExploracao, TesteAgua e TesteContinentes também passaram.
- Custo de 600 poses em CPU de 6,622 ms na primeira medição e mediana de 6,265 ms nas cinco seguintes. O percurso completo de FPS e a revisão da corrida ficam para 18b.3.

## 18b.3 — Corrida e transições

Godot 4.6.1 .NET Debug, SDK 8.0.206, equipamento da etapa 0, OpenGL Compatibility, 1152×768, VSync desligado. [Comandos](../jogo/PROJETO.md#18b3--corrida-e-transições). Compilação passou sem erros ou avisos. Alterados Passada, Avatar, Terreno, Laboratorio, seus testes de ciclo, locomoção, câmera e nado e destino de captura do TesteFluxo.

- **Passou** no [laboratório](../jogo/testes/etapa-18b.3/lab.log). Seis modelos em três vistas. Por ciclo e modelo, 240 amostras, 66 em suspensão na corrida e zero na caminhada. Folga mínima de 1,0009 voxel entre manga e mão na corrida. Erro de apoio máximo de 0,000002 voxel nos ciclos estáveis. Verificadas pausa, ritmos, avanço e retorno e 240 quadros de transição por visual.
- **Passou** na [exploração](../jogo/testes/etapa-18b.3/locomocao.log) com entradas simuladas na semente 42. As três espécies nos dois corpos percorreram 19 blocos cada com aceleração, salto, pouso e parada. Velocidades estáveis de 4 e 8 blocos/s. [Câmera](../jogo/testes/etapa-18b.3/camera.log) com quatro degraus, salto, órbita, zoom, V e M. [Natação](../jogo/testes/etapa-18b.3/nado.log) a 3 e 5 blocos/s, mergulho e saída. Regressões TesteAnimacao, TesteExploracao, TesteAgua e TesteContinentes passaram. Cenas abertas pela linha de comando. Inspeção visual das [capturas](../jogo/testes/etapa-18b.3/) incluindo corrida, transições e retorno.

[Percurso](../jogo/testes/etapa-18b.3/percurso.log) da etapa 17, semente 42. Cada volta durou 60 s, cruzou dez fronteiras e instalou 48 chunks. Fila final vazia e mesmo hash da 17. Pico de 365,3 MiB, 59 seções, quatro pedidos e dois trabalhadores.

| Volta | FPS | Média ms | p95 ms | p99 ms | Pior ms | Acima de 16,67 ms |
|---|---:|---:|---:|---:|---:|---:|
| 1 | 221,55 | 4,514 | 6,104 | 9,660 | 60,376 | 21 |
| 2 | 231,37 | 4,322 | 5,120 | 7,665 | 48,397 | 15 |
| 3 | 228,74 | 4,372 | 5,448 | 8,410 | 31,412 | 17 |

**Passou** nas metas de média e memória. Média de 227,2 FPS frente a 236,7 na etapa 17. Houve 53 quadros acima do orçamento contra dez na 17. Todos os 53 coincidiram com instalação de chunks. No pior, o envio levou 51,538 ms e houve pausa de GC de 33,226 ms, intervalos potencialmente sobrepostos. A causa da variação entre execuções não foi isolada.

## 18c — Criação com equipamento

Godot 4.6.1 .NET Debug, Compatibility, RTX 3060 Laptop, 1152 × 768. [Registro](../jogo/testes/etapa-18c/criacao.log). Uma execução com 36 pares na prévia, edição manual e três entradas na semente 42. Processamento síncrono dos cliques da interface sem confirmação teve mediana de 3,87 ms e máximo de 35,23 ms. A medição exclui a renderização posterior. Pico residente do processo de 378,5 MiB. A geração do mapa levou de 254,68 a 257,38 ms nas três entradas. Esse intervalo mede somente o mapa.

## 18c.1 — Armas em repouso

[Registro](../jogo/testes/etapa-18c.1/criacao.log) em Godot 4.6.1 .NET Debug, Compatibility, RTX 3060 Laptop, 1152 × 768. Inspeção frontal e lateral das seis classes sobre o modelo Mago. Nos 36 pares, os cabos coincidiram com o centro e eixo dos punhos e a menor altura de vértice foi 0,76 unidade local do esqueleto. Três entradas no mundo. Cliques sem confirmação, sem contar renderização, tiveram mediana de 8,38 ms e máximo de 65,16 ms. Pico residente de 357,4 MiB. Um ensaio anterior com poses intermediárias marcou 5,22 ms e 48,27 ms. A variação entre execuções impede atribuir os tempos apenas às armas.

## 18c.2 — Equipamentos em movimento

Godot 4.6.1 .NET Debug, Compatibility, RTX 3060 Laptop, 1152 × 768. [Laboratório](../jogo/testes/etapa-18c.2/lab.log) com 480 amostras aquáticas em dois sentidos e 600 terrestres por classe. Inspeção das poses de corrida, salto, nado e mergulho. [Criação e exploração](../jogo/testes/etapa-18c.2/criacao.log) com 36 pares na prévia, três entradas de referência e seis travessias no rio da semente 42. Cliques da criação sem confirmação ou renderização com mediana de 4,76 ms e máximo de 36,72 ms. Pico residente de 378,8 MiB. Esses valores não medem FPS. TesteAnimacao, TesteExploracao e TesteAgua passaram.

## 19 — Interação

[Execução](../jogo/testes/etapa-19/interacao.log) na cena principal em Godot 4.6.1 .NET Debug, Compatibility, RTX 3060 Laptop, 1152 × 768, semente 42. Média de 1,72 µs em 10.000 chamadas de seleção em primeira pessoa, sem desenho da interface. Mapa frio de 293,85 ms. Grade de teste aceitou 3,99 e 4 blocos, rejeitou 4,01 e bloqueou o objeto atrás de uma parede. Inspeção das seis capturas de mira, resposta e arbusto. Dados das seções intactos. TesteAnimacao, TesteExploracao, TesteAgua e TesteContinentes passaram.

## 20 — Inventário e coleta

Godot 4.6.1 .NET Debug, Compatibility, RTX 3060 Laptop, 1152 × 768. [Cena principal](../jogo/testes/etapa-20/inventario.log) com média de 3,64 µs por seleção em 10.000 chamadas, sem desenho da interface. Inspeção da bolsa com fruta e após consumo. [Criação](../jogo/testes/etapa-20/criacao.log) com 36 pares, seis travessias e inspeção das quantidades equipadas após reinício de posição. Pico residente de 401,2 MiB na execução da criação. Cliques do editor de aparência e classe sem confirmação ou renderização com mediana de 4,00 ms e máximo de 30,03 ms. Regressões de animação, exploração, água e biomas passaram.

## 21 — Brumelo

[Cena principal](../jogo/testes/etapa-21/brumelo.log), semente 42, Godot 4.6.1 .NET Debug, Compatibility, RTX 3060 Laptop, 1152 × 768. Passeio de 1,45 bloco antes do alerta e fuga de 1,89 bloco na janela observada. 3.600 atualizações com verificação de apoio em 20,36 ms no total, cerca de 5,66 µs por atualização, sem renderização. Inspecionadas quatro capturas. Parede, teto, água, precipício, contato lateral, retorno e reinício passaram. [Coleta e inventário](../jogo/testes/etapa-21/inventario.log), animação, exploração, água e biomas aprovados.

## 22 — Missão e pet

[Execução na cena principal](../jogo/testes/etapa-22/amizade.log), semente 42, Godot 4.6.1 .NET Debug, RTX 3060 Laptop, Compatibility, 1152 × 768. Partida com teclado e mouse simulados sem teleporte. Cinco capturas inspecionadas. Encontro, coleta, oferta à distância e repetição não concluíram antecipadamente nem duplicaram o consumo. O pet deslocou-se 6,85 blocos e parou a 1,85 do jogador. Foram 9,44 ms para 185 passos físicos em lote, sem renderização. Regressões de animação, exploração, água e biomas passaram.

## 23 — Partida local

Godot 4.6.1 .NET Debug, RTX 3060 Laptop, Compatibility, 1152 × 768. [Gravação](../jogo/testes/etapa-23/gravar.log) com disparo em 5,01 ms e 155,21 ms totais incluindo confirmação de substituição no teste. [Retomada](../jogo/testes/etapa-23/carregar.log) em outro processo com releitura aquecida do JSON em 0,73 ms e geração do mapa em 349,22 ms. A releitura não mede a inicialização completa. Inspeção das telas da missão, confirmação e inventário. [Formato](../jogo/testes/etapa-23/Formato.log), [gerador](../jogo/testes/etapa-23/Gerador.log) e [arquivo truncado](../jogo/testes/etapa-23/Corrompido.log) rejeitados sem sobrescrita. Regressões de animação, exploração, água e biomas passaram.

## Etapa 24 · povoado

Godot 4.6.1 .NET, Compatibility, RTX 3060 Laptop, 1152×768 sem VSync, semente 42. [Seis cargas](../jogo/testes/etapa-24/inicio.log) de 559 a 1110 ms, planejamento de 1,95 a 18,36 ms. [TesteFluxo](../jogo/testes/etapa-24/fluxo.log) com o terreno da vila em três voltas de 60 s, sem simular Nara e pet. Pico de memória 323 MiB. Dez cruzamentos e 48 instalações por volta, fila final zerada e mesmo hash de retorno.

| Volta | FPS | Média ms | p95 ms | Máx. ms | Quadros acima de 16,67 ms |
|---|---:|---:|---:|---:|---:|
| 1 | 188,18 | 5,314 | 7,111 | 32,157 | 4 |
| 2 | 144,96 | 6,898 | 7,243 | 11,044 | 0 |
| 3 | 144,95 | 6,899 | 7,290 | 10,441 | 0 |

No pior quadro, 31,898 ms em desenho forçado, sem upload ou GC registrados. O [percurso da cena principal](../jogo/testes/etapa-24/vila.log) mede separadamente 720 passos de física até Nara. Os tempos de física não incluem renderização.

## Fase D.1 · medições previstas para 24g

Repetir o percurso da 24 com a mesma configuração e separar o custo do terreno do teste completo com personagens. Medir antes e depois na mesma rota pela mata, praça e interior, com três execuções de 60 segundos. Registrar média, p95, pior quadro, memória residente e de pico, tempo de carga, chamadas de desenho e instâncias ativas. Conferir descarregamento ao sair e voltar. Aplicar as metas do início deste protocolo. Comparar agrupamento por MultiMesh e níveis de detalhe somente onde o custo justificar.

## 24a · custo geométrico dos estudos

[Godot 4.6.1 .NET, Compatibility, 1152 × 768](../jogo/testes/etapa-24a/estudo.log). A cama de 2 × 3 a 8 voxels por bloco gerou 1.376 faces expostas e a 16 gerou 5.572 (4,05 vezes). A anterior de 1 × 3 a 16 gerou 3.332. O arbusto a 8 gerou 904 com frutas e 894 sem elas. Contagens do mesher atual nas maquetes, sem inferir FPS do mundo ou custo do importador. O F5 não carrega as maquetes. Regressões de [animação](../jogo/testes/etapa-24a/TesteAnimacao.log) e [exploração](../jogo/testes/etapa-24a/TesteExploracao.log) passaram. Validação de colisões e medições com instâncias no povoado ficam para a integração.

## 24b · laboratório voxel

[Ensaio de 30 conversões em memória](../jogo/testes/etapa-24b/laboratorio.log) no Godot 4.6.1 .NET Debug, Compatibility, RTX 3060 Laptop, 1152 × 768. Barco com 1.387 voxels e 1.552 faces. Mediana de 3,636 ms e p95 de 8,557 ms para leitura dos bytes, construção e envio da malha. Exclui disco, serialização e início do editor. O laboratório carregou dois controles, cada um com um único recurso derivado. A abertura normal foi limitada externamente a 360 quadros no ensaio.

A [reimportação](../jogo/testes/etapa-24b/importacao.log) registrou erro de consulta à configuração Android na saída do editor. A [nova verificação](../jogo/testes/etapa-24b/verificacao-editor.log) e a abertura do editor concluíram sem repetir o erro. Regressões de [animação](../jogo/testes/etapa-24b/TesteAnimacao.log) e [exploração](../jogo/testes/etapa-24b/TesteExploracao.log) passaram.

## 24c · móveis no laboratório

[Godot 4.6.1 .NET, Compatibility, 1152 × 768, RTX 3060 Laptop](../jogo/testes/etapa-24c/moveis.log). Seleção das oito variantes entre 3,40 e 5,44 ms, uma amostra por peça, incluindo leitura e configuração, sem aguardar desenho. A cama mantém 5.572 faces, a cadeira tem 1.726 e a mesa 3.440. Estantes com 6.136 e 6.030 faces. As oito caixas, o apoio no piso e a escala foram conferidos. Na reprodução de 5 × 6, o Corpo percorreu sete blocos em cada sentido pelo eixo da porta, com os pés no piso nos 210 passos. [Animação](../jogo/testes/etapa-24c/TesteAnimacao.log) e [exploração](../jogo/testes/etapa-24c/TesteExploracao.log) passaram. O impacto na exploração depende da distribuição em 24f e será medido na 24g.

## 24d · natureza no laboratório

[Testes a 1152 × 768](../jogo/testes/etapa-24d/natureza.log), Godot 4.6.1 .NET Debug, RTX 3060 Laptop. Selecionar cada um dos dez modelos uma vez levou em média 10,62 ms, incluindo a leitura do par quando disponível e sem esperar pelo desenho. Na região central, a quatro blocos, os dois arbustos passaram de 6.385 e 3.968 pixels de tons quentes a zero após F. A inspeção visual confirmou a diferença no fundo neutro. [Importador](../jogo/testes/etapa-24d/24b.log) e [móveis](../jogo/testes/etapa-24d/24c.log) passaram novamente. O custo e a legibilidade no mundo dependem da integração da 24f.

## D.2 · protocolo proposto

Começar pela triagem do percurso da 24g. Comparar apenas as vistas afetadas. Para a série completa, medir três voltas de 60 segundos por finalista em ambiente e resolução iguais e registrar tempo médio, p95, p99, pico, memória, chamadas de desenho e alcance em blocos. Comparar o AA durante giros de câmera e os níveis de detalhe em movimento. Na 24o registrar hardware, renderizador e custo de cada perfil, incluindo o menor que atenda à meta de 60 FPS. Restringir conclusões aos dispositivos testados.

## 24e · fachada no F6

[Godot 4.6.1 .NET, Compatibility, RTX 3060 Laptop, 1152 × 768](../jogo/testes/etapa-24e/fachada.log). Tempo de montagem síncrona da parede, piso, peças, iluminação e personagem em cena isolada após inicializar a primeira fachada. Uma amostra por largura, sem esperar o desenho. Os tempos não representam o custo por quadro.

| Largura em blocos | Instâncias de peças | Montagem | Soma da diferença no canal vermelho |
|---|---:|---:|---:|
| 7 | 28 | 24,57 ms | 1.616,1 |
| 9 | 32 | 36,27 ms | 1.556,8 |
| 11 | 36 | 51,74 ms | 1.375,4 |

O teste amostrou a região central da imagem a cada dois pixels, subtraindo a vista apagada da acesa. A inspeção visual confirmou a luz quente na fachada. Conferidos 14 volumes, ausência de interseção entre os limites das peças com margem de 0,001 bloco e vão livre de 3 × 4. Corpo caminhou oito blocos na ida e oito na volta em cada montagem. Regressões de [animação](../jogo/testes/etapa-24e/TesteAnimacao.log) e [exploração](../jogo/testes/etapa-24e/TesteExploracao.log) passaram. Medir novamente na integração antes de definir orçamento para múltiplas casas.

## 24f · Verificação funcional

Godot 4.6.1 .NET, cena principal renderizada a 1152 × 768, semente 42. Em [720 passos](../jogo/testes/etapa-24f/vila.log), mediana de 0,029 ms, p95 de 0,147 ms e máximo de 2,771 ms. Maior envio de 14,35 ms. São tempos parciais do percurso automatizado. A comparação com a etapa 24 e as séries completas pertencem à 24g.

## 24g · Assets no mundo

Windows x64, i7-12700H, 23,7 GiB, RTX 3060 Laptop, driver 621.47, Godot 4.6.1 .NET, SDK 8.0.206, Debug, Compatibility, 1152 × 768, VSync desativado. Semente 42. Testes sequenciais. Os resultados de sessões diferentes incluem variação no ritmo de exibição e na velocidade da máquina.

### Terreno e carregamento

[Seis cargas](../jogo/testes/etapa-24g/inicio.log) com mapa, grade lógica, malhas e assets. Primeira de 981,36 ms e mediana aquecida de 1.684,96 ms (627,36 ms na [24](../jogo/testes/etapa-24/inicio.log)). A pior carga de 1.760,44 ms ficou dentro da meta de 10 s. A variação também afetou mapa e terreno, portanto a diferença não isola o custo dos modelos.

[TesteFluxo](../jogo/testes/etapa-24g/fluxo.log) manteve o percurso histórico sem simulação de Nara e do Brumelo. Dez cruzamentos, 48 instalações, quatro pedidos no pico da fila, 59 seções no máximo. Voltou às 44 seções, 64.329 faces do terreno, 16 chunks e fila vazia com o mesmo hash nas três voltas.

| Volta | FPS | Média ms | p95 | p99 | Pior | Desenhos por quadro | RSS final MiB |
|---|---:|---:|---:|---:|---:|---:|---:|
| 1 | 59,96 | 16,678 | 17,735 | 22,543 | 65,703 | 81,0 | 354 |
| 2 | 59,90 | 16,695 | 16,894 | 17,500 | 49,104 | 81,4 | 344 |
| 3 | 59,98 | 16,673 | 16,984 | 17,514 | 41,898 | 81,3 | 340 |

Pico de 362 MiB contra 323 MiB na [24](../jogo/testes/etapa-24/fluxo.log). A meta estrita de 60 FPS ficou por pouco fora do alcance nesta série. Os três piores quadros incluíram a instalação de um chunk, com 46,356, 33,673 e 31,409 ms de envio respectivamente e sem pausa registrada de GC. O tempo abrange terreno, água e modelos. Na 24 o teste forçou desenhos e atingiu 144,95 a 188,18 FPS. Nesta sessão a janela desenhou espontaneamente. O histórico não permite atribuir a diferença de FPS apenas aos assets.

### Custo dos modelos e controle de renderização

O [laboratório](../jogo/testes/etapa-24g/laboratorio.log) contou cada malha uma vez, incluindo os controles e as quatro variantes colhidas. De 77.794 para 27.625 quadriláteros (−64,5%), ou 155.588 para 55.250 triângulos. A soma do catálogo não é o total visível em um quadro.

O primeiro ensaio chamava ForceDraw a cada ciclo. Na [24](../jogo/testes/etapa-24g/referencia.log) as três médias foram 31,53, 33,37 e 33,52 ms. Na [24g](../jogo/testes/etapa-24g/depois.log) foram 30,80, 33,32 e 33,32 ms. O [controle](../jogo/testes/etapa-24g/controle.log) em repouso confirmou 904 desenhos para 904 ciclos normais em 10 s contra 602 para 301 ciclos forçados em outros 10 s. O percurso final conta FramePostDraw e só solicita desenho quando falta um quadro, como TesteFluxo.

As medianas das três médias de primitivas por quadro na mesma rota foram 90.453 na 24, 750.111 [antes da compactação](../jogo/testes/etapa-24g/antes.log) e 421.828 depois. Redução observada de 43,8% sobre a 24f, ainda acima do cenário com blocos provisórios. Chamadas médias por quadro na volta central de cada série de 49,4, 79,1 e 78,7. A 24f foi medida antes da pausa, em outra sessão. Não usar a diferença de duração dessas séries como ganho de FPS.

### Cena principal com personagens

[Três voltas de 60 s](../jogo/testes/etapa-24g/principal.log) com Brumelo e Nara, do início ao bosque 130 blocos a leste, retorno, praça e interior 48 blocos ao norte, voltando ao início. Um desenho por ciclo, nenhum forçado. A janela atingiu outro ritmo de exibição nesta série. Os FPS de rotas diferentes não medem ganho causal de otimização.

| Volta | Quadros | Média ms | p95 | p99 | Pior | Acima de 16,67 ms | Chamadas médias | RSS após retorno MiB | Instalação VOX total / máxima ms |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 1 | 13.677 | 4,387 | 4,369 | 16,651 | 20,746 | 88 | 87,3 | 351,4 | 7,81 / 3,15 |
| 2 | 14.404 | 4,166 | 4,277 | 4,567 | 33,978 | 4 | 87,4 | 346,5 | 4,08 / 0,39 |
| 3 | 14.403 | 4,166 | 4,281 | 4,554 | 32,127 | 6 | 87,5 | 334,7 | 3,98 / 0,40 |

Meta média atendida no F5. Pico residente de 367,6 MiB. O processo iniciou a primeira volta com 334,3 MiB e terminou próximo desse valor. Até 564 instâncias em 93 grupos nos pontos conferidos. Fila máxima de quatro, vazia no retorno com 16 chunks e hash preservado. O quadro de 33,978 ms não apresentou envio, fila ou pausa de GC. Persistem picos isolados sem causa confirmada. Não foi aplicado LOD. A instalação isolada dos modelos ficou abaixo do orçamento de quadro e a redução de geometria preservou as superfícies.

## 24h · Comparação visual

Semente 42, mesma máquina da 24g (i7-12700H, 23,7 GiB, RTX 3060 Laptop, Windows x64, driver 621.47), Godot 4.6.1 .NET Debug, SDK 8.0.206, Compatibility, 1152 × 768, VSync desligado. [A atual](../jogo/testes/etapa-24h/A.log), [B vibrante](../jogo/testes/etapa-24h/B.log) e [C suave](../jogo/testes/etapa-24h/C.log) em processos sucessivos. Três voltas de 60 s por opção no percurso da 24g. Janela de 128 × 128 blocos, 16 chunks, sem ampliar alcance ou alterar câmera, exposição inicial e colisões.

| Opção e volta | Média ms | p95 ms | p99 ms | Máx. ms | Chamadas/quadro | Pico do processo MiB | Acima de 16,67 ms |
|---|---:|---:|---:|---:|---:|---:|---:|
| A 1 | 14,748 | 16,747 | 16,988 | 24,840 | 87,6 | 373,1 | 1409 |
| A 2 | 16,662 | 17,021 | 17,343 | 24,089 | 83,5 | 374,5 | 1577 |
| A 3 | 16,662 | 16,796 | 17,063 | 20,732 | 79,0 | 374,5 | 1504 |
| B 1 | 10,969 | 16,883 | 17,238 | 35,691 | 85,8 | 388,6 | 1325 |
| B 2 | 4,195 | 4,484 | 5,638 | 24,578 | 80,0 | 388,6 | 3 |
| B 3 | 4,164 | 4,324 | 4,719 | 17,798 | 80,0 | 390,2 | 1 |
| C 1 | 4,164 | 4,232 | 4,569 | 32,321 | 88,4 | 369,8 | 3 |
| C 2 | 4,156 | 4,224 | 4,512 | 16,718 | 88,4 | 369,8 | 1 |
| C 3 | 4,154 | 4,221 | 4,470 | 17,543 | 88,5 | 369,8 | 1 |

As médias ficaram dentro da meta de 16,67 ms e a memória abaixo de 1 GiB. Todas as voltas retornaram à origem com hash preservado e fila vazia. O pior quadro de B ocorreu sem pausa medida de GC ou envio de chunk. O ritmo da janela variou muito entre séries e na própria B. A prévia de B e C acrescenta uma leitura de tela e um passe de cor. As diferenças entre médias não permitem isolar o custo desse passe ou afirmar ganho de FPS. Os orçamentos dos perfis na [ficha](etapas/D.2.md) ainda exigem testes por dispositivo.

## 24i · Sombras solares

Godot 4.6.1 .NET, SDK 8.0.206, Debug, Compatibility, RTX 3060 Laptop 621.47, i7-12700H, Windows x64, 23,7 GiB, 1152 × 768 sem VSync. Semente 42. Três voltas de 60 s por configuração na cena principal com personagens, pelo percurso da 24g. Janela de 128 × 128 blocos. Mesma direção B nas três séries, [A sem sombras](../jogo/testes/etapa-24i/A.log), [B com 24 blocos](../jogo/testes/etapa-24i/B.log) e [C com 48](../jogo/testes/etapa-24i/C.log). Uma renderização por ciclo e nenhuma forçada. Todos os retornos preservaram o hash, com 16 chunks e fila vazia.

| Série e volta | Média ms | p95 ms | p99 ms | Máx. ms | Chamadas/quadro | Pico MiB | Acima de 16,67 ms |
|---|---:|---:|---:|---:|---:|---:|---:|
| A 1 | 15,418 | 17,070 | 17,493 | 39,269 | 88,1 | 374,9 | 1582 |
| A 2 | 17,099 | 17,259 | 20,694 | 662,409 | 83,8 | 374,9 | 1624 |
| A 3 | 16,680 | 16,888 | 17,307 | 33,068 | 79,5 | 374,9 | 1524 |
| B 1 | 15,600 | 17,602 | 23,040 | 101,346 | 173,2 | 376,6 | 1717 |
| B 2 | 16,689 | 16,872 | 17,201 | 40,624 | 172,7 | 376,6 | 1526 |
| B 3 | 16,662 | 16,848 | 17,193 | 19,959 | 173,1 | 376,6 | 1585 |
| C 1 | 16,128 | 17,262 | 19,301 | 44,048 | 206,2 | 372,1 | 1655 |
| C 2 | 17,292 | 17,889 | 32,831 | 313,068 | 199,3 | 372,1 | 1680 |
| C 3 | 16,670 | 16,928 | 17,366 | 36,736 | 196,9 | 372,1 | 1640 |

O padrão de 24 blocos somou 11.045 quadros em 180,03 s, cerca de 61,4 FPS. A segunda volta excedeu por 0,019 ms o alvo de 16,67 ms. Os picos impedem afirmar 60 FPS constantes. A memória ficou abaixo de 1 GiB. Medianas de 83,8, 173,1 e 199,3 chamadas de desenho por quadro. Dobrar o alcance adicionou 15% sobre 24 blocos. As variações entre voltas não permitem deduzir o custo exato de GPU apenas pelas médias.

Em B, o pico de 101,346 ms coincidiu com 12,969 ms de GC e 22,071 ms de envio, com três pedidos na fila. Em A, 662,409 e 365,740 ms consecutivos sem envio, GC ou fila. Em C, o pico de 313,068 ms também ocorreu sem esses eventos. A causa das pausas maiores permanece aberta. Evitar atribuí-las exclusivamente às sombras. Nenhuma amostra foi removida.

## 24j · Oclusão e contato

Godot 4.6.1 .NET Debug, Compatibility, RTX 3060 Laptop, Windows, 1152 × 768, VSync desativado, semente 42, estilo vibrante e sombras solares a 24 blocos. [A leve](../jogo/testes/etapa-24j/A.log) e [B completo](../jogo/testes/etapa-24j/B.log) fizeram três voltas de 60 segundos cada. O [ensaio C com SSAO](../jogo/testes/etapa-24j/C.log) foi interrompido após uma volta completa para reduzir o consumo. A comparação de custo de C é preliminar.

| Série e volta | Média ms | p95 | p99 | Máx. ms | Chamadas/quadro | Pico MiB | Acima de 16,67 ms |
|---|---:|---:|---:|---:|---:|---:|---:|
| A 1 | 4,164 | 4,210 | 4,452 | 23,296 | 173,1 | 371,4 | 10 |
| A 2 | 4,223 | 4,379 | 6,019 | 28,032 | 173,1 | 371,4 | 16 |
| A 3 | 4,173 | 4,350 | 5,015 | 15,107 | 173,1 | 380 | 0 |
| B 1 | 4,201 | 4,377 | 5,747 | 25,922 | 182,2 | 376,4 | 4 |
| B 2 | 4,188 | 4,406 | 5,607 | 13,157 | 182,4 | 376,4 | 0 |
| B 3 | 4,177 | 4,305 | 4,708 | 27,122 | 179,0 | 376,4 | 11 |
| C 1 | 4,158 | 4,262 | 4,529 | 12,146 | 170,7 | 378,4 | 0 |

Mediana das médias de 4,173 ms em A e 4,188 ms em B. A diferença de 0,015 ms é pequena frente à variação entre voltas. B chegou a 376,4 MiB, com 15 quadros acima do orçamento e pico de 27,122 ms. Ambos atenderam às metas médias. A triagem acelerada não substitui essas medições de FPS livre.

## 24k · Água e vento

[Triagem](../jogo/testes/etapa-24k/triagem.log) na cena principal, seed 42, Godot 4.6.1 Compatibility, RTX 3060 Laptop, 1152 × 768, sol de 24 blocos. Percurso acelerado 6× com limite de 60 FPS. Em 600 quadros (10,11 s), média 16,855 ms, p95 16,745 ms e p99 16,819 ms. Média de 180,2 chamadas, RSS final 416,8 MiB e pico 439,9 MiB.

Dois quadros acima de 33,34 ms no retorno (ticks 1692 e 1704, 87,575 e 93,106 ms). Envio máximo de 5,85 ms. A amostra não isola a causa dos picos nem mede FPS livre. Reservar a comparação completa para o fechamento da fase.

## 24l · Horizonte

Cena principal, seed 42, Godot 4.6.1 .NET Debug Compatibility, RTX 3060 Laptop, 1152 × 768, horizonte padrão de 144 blocos. Mapas com 265.220 bytes de dados brutos e preparação entre 52,40 e 61,00 ms. Duas triagens de 600 quadros, percurso 6× limitado a 60 FPS.

| Execução | Média ms | p95 ms | p99 ms | Máximo ms | RSS final MiB | Pico MiB |
|---|---:|---:|---:|---:|---:|---:|
| [Inicial](../jogo/testes/etapa-24l/triagem.log) | 17,591 | 16,773 | 16,903 | 410,099 | 431,9 | 450,9 |
| [Repetição](../jogo/testes/etapa-24l/retorno.log) | 16,644 | 16,832 | 16,923 | 17,221 | 373,5 | 393,3 |

Na primeira passagem os ticks 1692 e 1704 tiveram 410,099 e 213,755 ms. Os mesmos pontos tiveram picos menores na 24k. Na repetição nenhum quadro passou de 33,34 ms. Causa não isolada. O ensaio verifica a travessia e o retorno sem medir FPS livre.

## 24l.1 · LOD

[Triagem Equilibrada](../jogo/testes/etapa-24l.1/triagem.log) na seed 42, Godot 4.6.1 .NET Debug, Compatibility, RTX 3060 Laptop, 1152 × 768. Em 600 quadros limitados a 60 FPS e percurso acelerado 6×, média 16,977 ms, p95 16,692 ms e p99 16,744 ms. Um pico de 226,804 ms no tick 1692, mesmo trecho da 24l, causa ainda não isolada. RSS final 436,7 MiB, pico 466,8 MiB, 202,4 chamadas por quadro. Horizonte incluindo LOD em 164,52 a 179,73 ms contra 52,40 a 61,00 ms na 24l.

[Mirante](../jogo/testes/etapa-24l.1/vistas.log) com 952 árvores no mapa, 103 grupos e 25.069 peças. Amostra curta de 20 sinais de fim de desenho por perfil, câmera parada e limitador ativo. Os intervalos médios de 15,07 a 15,08 ms incluem o primeiro quadro parcial. Esse teste confirma a apresentação nos quatro perfis e não estima FPS livre ou custo da travessia no Ultra.

## 24m · Cor e brilho

[Triagem no F5](../jogo/testes/etapa-24m/triagem.log) com seed 42, perfil Equilibrada, Vibrante e brilho ligado. Godot 4.6.1 .NET Debug Compatibility, RTX 3060 Laptop, 1152 × 768. Percurso acelerado 6× a 60 FPS limitados. Em 600 quadros e 9,99 s, média 16,656 ms, p95 16,687 ms, p99 16,774 ms e máximo 17,383 ms. Nenhum quadro acima de 33,34 ms. RSS final 368,4 MiB, pico 401,0 MiB. Uma passagem não isola o custo do efeito nem confirma resolução dos picos anteriores.

## 24n · MSAA

[Giros curtos](../jogo/testes/etapa-24n/vistas.log) em 1152 × 768, seed 42, Godot 4.6.1 .NET Debug Compatibility, RTX 3060 Laptop. Doze quadros por vista e modo sem VSync, fora da leitura de imagens. [Nitidez local](../jogo/testes/etapa-24n/nitidez.log) pela raiz da média quadrática das diferenças de cinza entre pixels adjacentes nos dois eixos (0–255). Menor valor indica transições mais suaves, sem medir isoladamente qualidade visual. As folhas continuam em movimento.

| AA | Giro cabelo e folhas (ms) | Giro telhado (ms) | Cabelo RMS | Folhas RMS | Telhado RMS |
|---|---:|---:|---:|---:|---:|
| Desligado | 4,143 | 5,526 | 17,97 | 9,67 | 18,11 |
| 2× | 4,145 | 6,069 | 17,36 | 8,74 | 15,82 |
| 4× | 4,760 | 6,412 | 16,08 | 7,77 | 15,10 |
| 8× | 5,108 | 6,816 | 15,93 | 7,50 | 14,96 |

[Triagem padrão 2×](../jogo/testes/etapa-24n/triagem.log) com limite de 60 FPS e percurso acelerado 6×. Em 600 quadros (9,99 s), média 16,656 ms, p95 16,685 ms, p99 16,718 ms, máximo 16,874 ms, zero acima de 33,34 ms. RSS final 382,0 MiB e pico 406,3 MiB. Os giros curtos não permitem extrapolar o custo de uma exploração prolongada.

## 24o · Perfis

[Percurso da 24g](../jogo/testes/etapa-24o/perfis.log), seed 42, Windows x64, i7-12700H, 23,7 GiB, RTX 3060 Laptop 621.47, Godot 4.6.1 .NET Debug Compatibility, 1152 × 768. [Efeitos e alcance](../jogo/PROJETO.md#24o--perfis-gráficos). Uma triagem de 600 quadros por perfil, 6×, teto de 60 FPS, mesmo processo na ordem da tabela. Tempos em ms. RSS após retorno em MiB. GPU é o tempo médio informado pelo viewport.

| Perfil | Média | p95 | p99 | Pico | GPU | Chamadas | RSS | Acima de 33,34 ms |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| Baixo | 17,248 | 16,709 | 17,103 | 313,819 | 2,322 | 93,1 | 453,0 | 4 |
| Médio | 16,665 | 16,698 | 16,860 | 37,432 | 3,740 | 188,5 | 454,4 | 1 |
| Alto | 16,659 | 16,692 | 16,787 | 17,012 | 3,990 | 224,8 | 455,6 | 0 |
| Ultra | 16,657 | 16,709 | 16,972 | 17,302 | 4,023 | 229,9 | 469,0 | 0 |

Pico do processo de 483,0 MiB. No Médio as chamadas médias passaram de 202,6 na 24n para 188,5. A comparação não isola cada mudança. O Médio foi o primeiro perfil com média até 16,67 ms. A ordem e o aquecimento limitam comparações. O Baixo teve o menor custo de GPU. [Repetição isolada](../jogo/testes/etapa-24o/baixo.log) com média 16,734 ms e pico 82,957 ms no mesmo tick 1938. Na primeira passagem, o pico nesse ponto coincidiu com 1,893 ms de envio e zero de pausa de GC medida. A causa não foi isolada. Sem série longa ou conclusão de FPS livre, estabilidade prolongada ou desempenho em 1440p.

## Plano de validação de D.3 e D.4

Na D.3, usar a [24o](#24o--perfis) como referência. Priorizar pares de vistas afetadas e triagem da rota curta. Para picos, registrar o quadro e os vizinhos, tempo de CPU e GPU quando disponível, espera, instalação, fila e pausas de memória. O pico de 313,819 ms no tick 1938 coincidiu com 1,893 ms de envio. Outros picos ocorreram sem envio. A coincidência não comprova a causa. Comparar passagens frias e aquecidas sob o mesmo limite de FPS. Separar triagem de certificação sustentada.

Na D.4, repetir o trajeto com a mesma entrada, câmera, aparência e equipamento. Registrar tempo e distância em velocidade estável, ciclos completos, contato dos pés e deslizamento. Separar variação de cadência de perda de quadros. Ver [ficha D.4](etapas/D.4.md). Nenhuma nova medição foi feita no planejamento.

## 24p e 24q

[Triagem](../jogo/testes/etapa-24pq/triagem.log) na cena principal, seed 42, 1152 × 768, referência Média, Godot 4.6.1 .NET Debug Compatibility, RTX 3060 Laptop. Em 600 quadros com limite de 60 FPS e rota acelerada 6×, média 16,655 ms, p95 16,692 ms, p99 16,731 ms e pico 16,933 ms. RSS final 406,2 MiB e pico 408,2 MiB. Média de 190,2 chamadas. A máscara acrescenta 1 MiB bruto. A lâmina distante tem 18.012 faces. O preparo do horizonte levou 229,35 ms nesta execução. Sem medição de FPS livre ou certificação de estabilidade prolongada.

## 24r e 24s

Cena principal, mesmas condições da 24pq, seed 42, Médio, 1152 × 768, 600 quadros a 60 FPS com rota 6×. [Primeira passagem](../jogo/testes/etapa-24rs/triagem.log) com 339.216 faces e pico isolado de 198,737 ms no tick 1938. Causa não determinada.

[Após agrupar os topos em retângulos e reutilizar o buffer](../jogo/testes/etapa-24rs/perfil.log), 296.085 faces de terreno, média 16,658 ms, p95 16,694 ms, p99 16,796 ms, máximo 17,120 ms e 203 chamadas médias. RSS final 452,4 MiB, pico 491,3 MiB. Preparo do horizonte 460,87 ms ante 229,35 ms na 24pq. RSS final aumentou 46,2 MiB. O pico anterior não se repetiu nesta amostra curta. Não mede FPS livre nem estabilidade prolongada.

## 24t

[Triagem curta](../jogo/testes/etapa-24t/triagem.log) da cena principal nas condições da 24rs, perfil Médio, seed 42, 1152 × 768, limite de 60 FPS, 600 quadros a 6×. Média 16,659 ms, p95 16,689 ms, p99 16,781 ms, máximo 17,543 ms. Chamadas médias de 203,0 para 259,6. RSS final 503,8 MiB e pico 510,4 MiB. Sem ensaio prolongado ou FPS livre.

[Ensaio separado dos alcances](../jogo/testes/etapa-24t/raios.log). De Alto a Ultra, 1,548 s para completar a faixa. De Ultra a Baixo, 652 ms para reduzir de 169 a 5 seções extras. A contagem de nós voltou à inicial, mas o RSS permaneceu em 642 MiB na leitura imediata. O teste não mede devolução posterior de memória ao sistema nem desempenho sustentado no Ultra.

## 24u

Cena principal, seed 42, Médio, 1152 × 768, RTX 3060 Laptop, Godot 4.6.1 .NET Compatibility. Uma triagem de 600 quadros por versão, rota 6× limitada a 60 FPS, sem capturas durante a medição. A saída de uma seção da janela local descartava o detalhe antes de a representação visual ficar pronta.

| Métrica | [Antes](../jogo/testes/etapa-24u/antes.log) | [Depois](../jogo/testes/etapa-24u/depois.log) |
|---|---:|---:|
| Travessias | 10 | 10 |
| Seções que perderam detalhe ao sair | 40 | 0 |
| Envios visuais | 129 | 85 |
| Instalações visuais acumuladas | 246,91 ms | 164,06 ms |
| Instalações locais acumuladas | 85,58 ms | 13,24 ms |
| p99 | 16,801 ms | 16,754 ms |
| Máximo | 17,024 ms | 16,922 ms |
| Pico de memória residente | 507,6 MiB | 562,4 MiB |

Na volta à origem pelo eixo X, o pior quadro inicial (tick 1374) coincidiu com duas tarefas visuais, GPU reportada de 3,570 ms, zero pausa de GC e nenhum envio. Depois, o máximo da rota (tick 3498) coincidiu com GPU de 3,397 ms, sem tarefas, envios ou pausa de GC. A leitura da GPU pode ter atraso. A média ficou em 16,657 ms nas duas passagens. A redução de trabalho de instalação veio com maior pico de memória observado. O pico anterior de 198,737 ms não se repetiu e sua causa segue indeterminada. A amostra não comprova eliminação de pausas esporádicas.

## 24v

Windows x64, i7-12700H, 23,7 GiB, RTX 3060 Laptop, driver 621.47. Godot 4.6.1 .NET Debug, SDK 8.0.206, Compatibility OpenGL 3.3, VSync desligado, 1152 × 768. Seed 42. [Rota 24g](../jogo/testes/etapa-24v/perfis.log) acelerada 6×, 600 quadros por perfil com limite de 60 FPS, sem capturas na medição. Tempos em ms. RSS em MiB após retorno. [Alcance](../jogo/testes/etapa-24v/raios.log) em blocos, mínimo de quatro direções por grupo no mirante, após carregar.

| Perfil | Eixo / diagonal | Horizonte configurado | Média | p95 | p99 | Máximo | RSS |
|---|---:|---:|---:|---:|---:|---:|---:|
| Baixo | 65 / 88 | 192 | 16,948 | 16,689 | 16,844 | 208,692 | 594,7 |
| Médio | 97 / 112 | 320 | 16,661 | 16,690 | 16,748 | 17,170 | 585,2 |
| Alto | 161 / 178 | 512 | 16,661 | 16,685 | 16,781 | 17,094 | 626,2 |
| Ultra | 225 / 248 | 768 | 16,661 | 16,695 | 16,915 | 17,488 | 690,3 |
| [Baixo isolado](../jogo/testes/etapa-24v/baixo.log) | — | 192 | 16,657 | 16,712 | 16,790 | 16,950 | 525,9 |

A meta de média até 16,67 ms falhou no primeiro Baixo. No tick 1938, mesmo ponto do pico da 24rs, havia duas tarefas locais, envio local de 0,258 ms, nenhum envio visual, GPU reportada de 2,948 ms e pausa de GC zero. Causa indeterminada. O pico não reapareceu no processo isolado. Não há evidência suficiente para atribuir o evento ao perfil.

Pico de RSS do processo dos quatro perfis de 690,3 MiB, abaixo de 1 GiB. Na medição separada de alcance, reduzir de Ultra para Baixo liberou 164 seções extras em 652 ms, com RSS imediato de 625 MiB antes e depois. A triagem otimizada não mede FPS livre, estabilidade sustentada de três voltas de 60 s ou desempenho em outras GPUs.

## 24w · Referência de movimento

Godot 4.6.1 .NET Debug Compatibility, 1152 × 768, limite de 60 FPS. [Tempos e cadências](etapas/D.4.md#24w) em tempo simulado, com 24 trechos planos e 24 ciclos de laboratório. A medição exclui o tempo de captura e não estima latência de entrada, FPS livre ou estabilidade gráfica. A pendência de desempenho da 24v permanece aberta.

## 24x · Ensaio de cadência

[Referência e variantes](etapas/D.4.md#24x) em Godot 4.6.1 .NET Debug Compatibility, 1152 × 768. Dois processos, F5 com 72 trechos de tempo simulado a 60 Hz e F6 com 17.280 posições amostradas. Velocidades medidas de 3,999 e 7,998 blocos/s. Erro máximo de apoio registrado de 0,000002 voxel de figura. O objetivo foi comparar animações, sem medir FPS livre.

## 24x.1 · Corrida experimental

[Ensaio A/D](etapas/D.4.md#24x1) em Godot 4.6.1 .NET Debug Compatibility, 1152 × 768. 48 percursos a 60 Hz simulados e 11.520 posições de laboratório. Suspensão em 124/240 amostras de corrida D contra 66/240 em A. A cadência foi preservada pelo aumento do deslocamento da raiz por ciclo e pela redução da fração de apoio. Medição de locomoção, sem avaliação de FPS livre.

## 24y

Godot 4.6.1 .NET Debug, Compatibility, 1152 × 768. [Integração](etapas/D.4.md#24y) com testes funcionais curtos. Em 60 passos de simulação a partir da caminhada, Shift percorreu 10,181 blocos incluindo a aceleração, terminando a 11 blocos/s. A caminhada percorreu 3,999 blocos no mesmo tempo. Órbita isolada com mediana de 0,0090 ms e p99 de 0,0157 ms. No F6, 48 ciclos de 240 amostras para apoio e folga. Essas medições não estimam FPS livre.

## 24z

Godot 4.6.1 .NET, Compatibility, 1152 × 768, limite de 60 FPS. [Teste de entradas](etapas/D.4.md#24z) com eventos sintéticos nas duas cenas. 12/12 verificações passaram. O mapa informou 273,750 ms na primeira abertura da seed 42. Amostra única de carga, sem inferência sobre FPS ou regressão de desempenho.

## 24z.1

Godot 4.6.1 .NET Debug, Compatibility, RTX 3060 Laptop, 1152 × 768, limite de 60 FPS. Uma execução por cenário, sem varrer perfis. [Órbita isolada](../jogo/testes/etapa-24z.1/camera.log) com mediana 0,0106 ms, p99 0,0199 ms e máximo 0,1044 ms. Na 24y a mediana foi 0,0090 ms e o p99 0,0157 ms. A amostra curta não permite atribuir a variação a uma regressão ou estimar FPS livre. Pico da 24v ainda pendente.

Em 60 passos físicos, 3,999 blocos andando e 10,181 acelerando da caminhada para corrida, iguais à 24y. Laboratório com 48 ciclos de 240 posições. [Resultados](etapas/D.4.md#24z1).

## Fase E · Protocolo previsto

Planejar uma bateria por [bloco](../ROTEIRO-IA.md#blocos-da-fase-e). Compartilhar a mesma cena, semente e preparação quando os critérios permitirem. Após uma correção, repetir os casos afetados. Registrar uma vez a cobertura por etapa, inclusive falhas e itens não verificados. Usar testes curtos de C# para tempos, acertos e transições. No F6 inspecionar quadros críticos e no F5 validar o encontro pedido. Repetir a matriz completa de seis aparências e seis classes na 28i ou quando uma alteração compartilhada justificar. Usar cópias isoladas de saves na 26f e na 30c. Registrar cenário, versão, perfil, amostras, resultados e limitações. Sem medições novas neste planejamento.

Na [30d](etapas/E.6.md), comparar a mesma rota e câmera com zero, um e vários inimigos. Separar o custo dos efeitos do custo de simulação e animação. Medir mediana, p99, pior quadro e memória. Revisitar o [pico da 24v](#24v) com o perfil Baixo, sem atribuí-lo antecipadamente ao combate.

## Bloco 1

`dotnet build jogo/Cubetuzas.csproj --no-restore` passou com zero erros e avisos. Ensaio C# isolado com o relógio e segmentos sintéticos a 15, 30, 60, 120 e 144 Hz. Em cada frequência passaram contato único, limite, erro além da ponta, parede sólida, cabeça, cancelamento e reinício. A ponta sintética chegou a 1,70 bloco, com contato no centro a 2,14 e erro a 2,17 pela extensão do alvo. Esses números não medem o alcance real da animação. Não foram medidos FPS, latência ou desempenho gráfico. F5 e F6 ficam com o autor.

## Bloco 1.1

Compilação .NET sem erros ou avisos. Ensaio isolado em C# com Grade e Mesher. Busca pelas seis faces a partir do punho alcançou todas as células ocupadas. A, C, B, E e F tiveram respectivamente 1880, 2724, 4772, 5540 e 8148 células conectadas. A extensão longitudinal dos vértices confirmou 78, 90, 106, 116 e 122 células. Encaixes visuais e controles do Godot pendentes de validação pelo autor.

## Bloco 1.2

Compilação do projeto .NET sem erros ou avisos. Ensaio isolado com o cálculo do cabo e as extremidades dos cinco modelos da montagem compilada, centro fixo a 8 voxels e alvo alinhado. A 15, 30, 60, 120 e 144 Hz simulados, cada espada registrou um único acerto a 1 e 1,8 bloco, nenhum a 4 blocos e nenhum a 2 blocos com parede intermediária. 100 de 100 casos passaram. O ensaio não mede FPS nem valida visualmente o avatar, o deslocamento ou a transição aquática.

## Bloco 1.3

Build .NET sem erros ou avisos. Ensaio C# isolado com as cinco geometrias, seis golpes, Attack Speed 0,5×, 1× e 2,5×, simulação a 30, 60 e 144 Hz. Em cada combinação, contato único a 1 e 1,8 bloco, erro a 4 e bloqueio por parede a 2. 1.080/1.080 casos passaram com centro fixo. Também foram conferidos o tempo inversamente proporcional à velocidade e o movimento da ponta no plano da lâmina em nove amostras internas por janela. Sem medições gráficas ou execução das cenas. A avaliação visual, a persistência no Godot e o alcance em deslocamento ficam com o autor.

## Bloco 1.4

Build .NET com zero avisos ou erros. Ensaio C# isolado da assistência com 126 casos aprovados. Três níveis, dois lados, rumos de 0° e ±175° e sete situações por combinação, incluindo bloqueio informado, desnível, distância e passagem por ±180°. Com erro de 20° a dois blocos em linha livre, o desvio restante foi 20°, 10° e 2°. O teste não executou a cena nem mediu acertos visuais.

**Investigação de nitidez.** Cor.gdshader lê o quadro atual no nível zero. O brilho seletivo espalha luz de oito vizinhos em torno de regiões claras. Não foi encontrado histórico temporal, amostragem por velocidade ou desfoque de movimento configurado. O projeto usa Compatibility, MSAA selecionável e VSync desligado no arquivo de projeto. A câmera acompanha a posição na física e também gira nos eventos do mouse. A diferença de cadência pode gerar percepção de movimento irregular. Nem isso nem o brilho estão confirmados como causa.

N exibe a dimensão do viewport, AA, brilho, VSync, frequência física, taxa de chamadas de processamento, pior intervalo e quantos quadros não tiveram novo passo físico na amostra de cerca de um segundo. Esse último número pode ser normal quando a taxa de renderização supera a da física. Não representa tempo de GPU ou quadros perdidos. Comparação visual em [rota constante](../jogo/PROJETO.md#bloco-14) pendente do autor.

## Bloco 2

Compilação .NET 8 sem avisos ou erros. Ensaio temporário sobre o assembly compilado com piso plano e passos de 1/60 s verificou limites de vida, cura, derrota única, perseguição, um acerto na janela, fuga durante preparo, parede, volta à patrulha e ausência de dano após derrota.

Cópias de etapa-23/partida.json e etapa-24g/regressao/pet.json abriram com vida cheia. Gravação nova e migração com backup passaram. Releitura com 50/0 manteve os campos anteriores exceto a versão. Remover VidaJogador do formato 2 bloqueou a substituição e preservou os bytes. A validação do .NET ignora metadados internos de Nullable para ler equipamento opcional.

Sem execução gráfica ou medição de FPS. [Roteiro do autor](../jogo/PROJETO.md#bloco-2) cobre poses, colisões reais, golpes em movimento, renascimento e reabertura no mundo.

## Bloco 3

Build .NET sem avisos nem erros. Ensaio C# temporário com Corpo compilado e as fontes de Esquiva e CorteEspada. Passaram 48 combinações de rolamento e dash a 30, 60 e 120 Hz em piso reto, diagonal, parede de um voxel, quina, degrau, queda, raso e água profunda. Em piso livre, erro de distância abaixo de 0,001 bloco. Velocidade média por passo dentro do pico teórico. Cinco instantes da espada leve em 70, 120, 190, 290 e 400 ms confirmaram as prioridades. Conferidos repetição, recarga e proteção aos 40, 100 e 180 ms. Sem medição gráfica. [Testes manuais](../jogo/PROJETO.md#teste-de-esquiva) com o autor.

## Bloco 4

Build .NET sem erros ou avisos. Ensaio temporário no assembly compilado confirmou a ordem dos quatro combos, a mão ativa, rejeição de entrada no início do preparo, reserva única após cliques repetidos, retorno ao primeiro golpe após pausa e limpeza por cancelamento. A verificação angular passou em 24 combinações de orientação e direção. Sem execução gráfica ou medição de desempenho. [Validação em jogo e laboratório pelo autor](../jogo/PROJETO.md#bloco-4).

### Precisão do bloco 4

Build sem avisos ou erros. Ensaio isolado em cópias de etapa-23/partida.json e etapa-24g/regressao/pet.json. Conferidos campos anteriores, gravação e releitura após o primeiro e último golpe, vida do jogador em 0,375 e derrota única aos 30, 50 e 20 contatos de espada, adaga e machado. Conferidos limite de cura, dano NaN ignorado e bloqueio de sobrescrita de arquivo inválido.

### Bloco 4.1

Compilação .NET sem erros ou avisos. Ensaio temporário com o assembly compilado verificou os 17 conjuntos, danos finais, etapas, mão ativa, janela de entrada e reinício da sequência. Foram amostradas 561 poses matemáticas do cabo ou da estocada, verificando posições finitas e determinantes das bases próximos de 1. Sem renderização ou medição de FPS. [Inspeção visual e contato em jogo pelo autor](../jogo/PROJETO.md#bloco-41).

### Bloco 4.2

Build .NET sem erros ou avisos. Verificação isolada dos seis perfis no golpe horizontal padrão a 30, 60 e 120 Hz. Conferidos limite de mobilidade e soma da redução integrada, com danos preservados. Comprimentos calculados de 99,76%, 110,08% e 120,40% da altura padrão. [Inspeção no Godot](../jogo/PROJETO.md#bloco-42) com o autor. Sem medição de FPS.

## Bloco 5

Build .NET sem restauração, zero erros e avisos. Ensaio temporário contra a DLL passou para arco e cajado com alvo, parede de um voxel em passo longo, origem bloqueada, saída da região e alcance máximo. Conferidos disparo único por ciclo com clique e retenção, cancelamento da repetição, 23 conjuntos, seis de distância, seis classes e seis aparências. A contagem não valida encaixes. F5, F6, repetição real de entrada e medições ficam com o autor.

### Revisão do arco

Build limpo. Ensaio na DLL a 60 Hz confirmou zero flechas durante cinco segundos de retenção, uma ao soltar, zero após cancelar e uma no clique curto. F5 e F6 pendentes com o autor.

## Bloco 6

Compilação .NET sem restauração, zero avisos e erros. Ensaio isolado da DLL com Cascardo a X=10,31 em piso plano, eixo Y, jogador a X=8. Deslocamento de 0,0616 e 0,28 bloco nos extremos leve e pesado. Com parede ou falta de piso a partir de X=11, deslocamento zero. Frente preservada nos quatro casos. Sem execução gráfica, medição de quadros ou audição. [Comparação curta](../jogo/PROJETO.md#bloco-6) delegada ao autor.

## Bloco 7

Build .NET Debug sem restauração, zero avisos ou erros. Ensaios de lógica diretamente na DLL, sem abrir o Godot.

- Sementes 42, 73 e 123, 42 setores por semente com terreno, vila e vegetação. Respectivamente 13, 16 e 13 postos. Duas consultas por setor coincidiram, sem IDs repetidos, postos bloqueados ou invasão das zonas protegidas. Na semente 42, os três locais do teste F7 estavam livres.
- Um corte atravessou dois alvos e recusou o segundo contato em cada um. Projétil escolheu o alvo dianteiro mesmo listado por último. Uma parede anterior impediu ambos os acertos.
- Migração isolada do pet da 24v (formato 1 usado na D.4), de cópia da partida local v2 e de dados de teste v2/v3. Releitura preservou os campos anteriores, inclusive vida fracionária e derrotas. Backup verificado na cópia real. ID repetido bloqueou a regravação sem alterar o arquivo inválido. A partida original não foi editada.
- **30d pendente com o autor.** F7 registra intervalos reais entre quadros, mediana, p99, máximo, fila no pico, RSS inicial/final e custo médio de IA com tiros, poses com HUD e efeitos. As parcelas de CPU são parciais. Não representam o custo da GPU nem o tempo total de renderização.
- **24v em separado.** O [registro de 24rs](../jogo/testes/etapa-24rs/triagem.log) mostra 198,737 ms no tick 1938 e o [de 24v](../jogo/testes/etapa-24v/perfis.log) mostra 208,692 ms no mesmo trecho de volta, ambos com duas tarefas e sem pausa de GC. Envios locais de 1,759 e 0,258 ms. O pico não reapareceu no Baixo isolado (16,950 ms). Os dados não isolam a causa. F7 não reproduz a travessia acelerada de setores.

## Bloco 8

Compilação Debug sem restauração, zero erros e avisos. Verificação do TTF com fontTools e Pillow, 141 caracteres, algarismos com avanço igual e acentos portugueses presentes. A 24 px, 100/100 ocupa 84 px dos 89 reservados na barra. A amostra da fonte é independente do Godot. [Avaliação visual no F5](../jogo/PROJETO.md#bloco-8) com o autor.

## Bloco 9

Build .NET Debug sem restauração, zero erros e avisos. Ensaio na DLL verificou vida cheia, metade, 0,4 de 90 e zero sem afetar outro alvo de 120 PV. Avaliação visual de posicionamento, oclusão e grupos reservada ao autor.

## E.7 · Bloco 10

Build .NET sem erros ou avisos. Painéis centrais se ajustam ao conteúdo e à janela por eventos. Testes visuais e medições em execução ficam com o autor. Sem novos números de desempenho.

## Fase F

Protocolo planejado para os [seis blocos](../ROTEIRO-IA.md#blocos-da-fase-f). Na implementação, compilar por entrega e limitar as verificações técnicas aos riscos alterados, como migração, XP duplicado ou cobrança repetida. O autor executa testes visuais e medições. Registrar resultados recebidos e deixar os demais pendentes. Na F.6, comparar o mesmo encontro e perfil gráfico antes e depois das habilidades. Manter separados o pico da 24v e as métricas F7.

### F.1 · Bloco 1

Build .NET sem erros ou avisos. TesteProgressao.tscn em Godot 4.6.1 headless passou para salto de níveis com excedente, teto, crédito único por morte, exclusão de treino, tempo e distância de retorno. Leitura do exemplo v1 com pet e de amostras v2 e v3 derivadas dele. Conversão para v4 e releitura de XP, vida e prazo fracionário passaram. Não houve execução do mundo pelo F5 ou medição de desempenho. Validação audiovisual, morte e retorno efetivo dos grupos ficam com o autor.

### F.2 · Bloco 2

Build sem erros ou avisos. TesteProgressao.tscn headless passou para as seis classes, duas aparências, troca e retorno à espada, vida fracionária, ritmo, saldo esgotado e gasto inválido. Migração do save v1 e exemplos derivados v2–v4 para v5, gravação de pontos e releitura repetida. F5, F6 e medições visuais ficam com o autor.


### F.3 · Bloco 3

Build .NET sem avisos ou erros. TesteProgressao.tscn headless passou para corrida livre e em combate, reserva conjunta, esquiva em recarga, saldo insuficiente, exaustão, recuperação, fim do combate, restauração e migração de amostras v1–v5 para v6. Verificação visual e medições do mundo ficam com o autor.

## F.3 · Blocos 3.1 a 3.3

Build limpo e TesteProgressao em modo headless. Verificadas mochila vazia, duas frutas agrupadas, remoção da última unidade e par de adagas. A validação visual e as medições em jogo ficam com o autor.

## F.4 · Bloco 4

Build sem avisos ou erros. TesteProgressao headless passou para ações configuradas, catálogo, graus, recusas simuladas por arma, alcance, visibilidade, mana e recarga, interrupção, estorno, cobrança única, tempo nulo e retomada do grau III em save v6. Geometria da mira, contato e animação pendentes no F5 do autor. Sem medição de FPS nesta entrega.

## F.5 · Verificação técnica

Build sem erros ou avisos e TesteProgressao headless aprovado. Casos de catálogo e simulação listados na [ficha F.5](etapas/F.5.md). Efeitos agrupados em lotes de até 36 prismas ou 18 no modo reduzido. Luz da Bola de fogo apenas em efeitos completos. Sem medição de FPS ou execução visual do F5. Comparação pelo autor pendente.

Revisão F.5 — build limpo e TesteProgressao aprovado com investida contra o boneco, teleporte além do boneco e antes da parede, arco sobre obstáculo e pouso. A contagem anterior de 36 prismas por lote foi ampliada. O meteoro usa até 200 em efeitos completos e 88 em reduzidos. Comparação visual e de FPS pendente.

F.5 — TesteProgressao passou com dois alvos laterais, limite da estocada, novo golpe, contato múltiplo do machado, faixa de Investida e parede, teleporte de 12 blocos e impulso até pousar. Momento visual da onda sísmica e sensação de alcance em jogo ficam para o F5 do autor.

## F.5 · Blocos 5.1–5.3

Build limpo. TesteProgressao headless conferiu 17 amostras por habilidade com o Modelo D, transformações finitas, poses de soltura distintas, retorno do punho direito ao repouso e temporizadores básicos inativos. Conferiu distância e alinhamento dos punhos em nove amostras de preparo por habilidade com cada arma de duas mãos. Regressões F.1–F.5 aprovadas. Não mede a qualidade visual, a mixagem ou o FPS. Avaliação em jogo com o autor.

## F.5 · 35j e 35k

Build sem erros ou avisos e TesteProgressao headless aprovado. Amostragem dos modelos corpo a corpo a 0,5×, 1× e 3×, incluindo o último golpe ligado ao primeiro. Conferidas transformações finitas, igualdade dos punhos na troca, ordem, reserva e fim sem repetição. Corrigida a descontinuidade detectada nas adagas. Avaliação visual em movimento e medições ficam com o autor.

## F.5 · 35l e 35m

Build limpo e TesteProgressao aprovado no Godot 4.6.1 .NET sem janela. Em 17 modelos, quatro golpes consecutivos contra dois volumes de alvo em quatro posições deram 544 contatos esperados e confirmados. Piso plano, 60 Hz, alvos centrados a 0,8 e 1,5 bloco e deslocados ±0,4 a dois blocos. São consultas independentes por posição. Movimento de inimigos, terreno irregular e fluidez visual ficam para o autor no F5/F6.

## F.6 · Bloco 6

Build .NET sem avisos ou erros. Godot 4.6.1 sem janela aprovou TesteProgressao, incluindo níveis 1 a 20, distribuição no nível 5, golpe de grau 2, mana, gravação temporária e retomada, além das migrações v1–v5. LaboratorioProgressao inicializou sem erros em dois quadros. Teste visual, sensação de dificuldade e medições de desempenho ficam com o autor.

## Fase G

Protocolo futuro dos [seis blocos](../ROTEIRO-IA.md#blocos-da-fase-g). Nenhuma medição realizada no planejamento. Compilar uma vez por entrega e selecionar verificações técnicas conforme o risco alterado.

| Bloco | Verificação técnica | Conferência do autor |
|---|---|---|
| 1 | Migração v6, leitura repetida, identidade e posse | Retomar personagem e conferir progresso |
| 2 | Trocas sem espaço e cancelamento | I, C, arrastar, comparar, foco e Esc |
| 3 | Limites de crítico, bônus e efeitos duplicados | Ataques, velocidade e habilidades no F5 |
| 4 | Recalcular atributos e saldos sem acúmulo | Encaixe em movimento e capacete oculto |
| 5 | Reentrada, coleta, baú e reaparecimento | Visibilidade, interação e mochila cheia |
| 6 | Simulação reproduzível e isolamento F6 | Comparar níveis 1, 10 e 20 e retomar no F5 |

Nas medições do autor, manter seed, encontro, percurso e perfil gráfico comparáveis. Registrar tamanho da amostra e frequências do loot separadamente dos tempos de quadro. Preservar o histórico da 24v e as pendências F7.

### G.1 · Resultado técnico

Build .NET sem erros ou avisos. TesteProgressao passou no Godot 4.6.1 sem janela, com arquivos temporários em .godot. Verificados os seis conjuntos iniciais, 23 referências de modelos e migrações v1–v6 para v7. A atualização direta da v6 preservou uma cópia idêntica ao arquivo anterior.

Duas gravações com retomada mantiveram os IDs e bônus distintos de duas adagas, a espada na mochila, recursos, classe, aparência, XP, pontos, missão e pet. O teste rejeitou duplicidade de ID, modelo desconhecido, nível inválido, mão repetida, bônus ausente ou não finito e adaga sem par sem alterar o arquivo válido. Também rejeitou escudo com espada de duas mãos. Conferência F5 pelo autor pendente.

### G.2 · Resultado técnico

Compilação sem erros ou avisos. TesteProgressao passou no Godot 4.6.1 sem janela. Inclui uma partida v7 sem classe, kit único, mochila cheia, espada e escudo, arma de duas mãos, par de adagas, troca de anéis, descarte, posições, rejeição de célula duplicada e restauração do Battleaxe Eclipse em v8. Testes visuais, arraste real, cancelamento por Esc e legibilidade pelo autor ainda pendentes.

### G.3 · Resultado técnico

Build .NET sem erros ou avisos. TesteProgressao passou no Godot 4.6.1 sem janela. Foram verificadas 115 combinações de modelo e raridade, compatibilidade dos modificadores, 18 validações de habilidade com o conjunto equivalente sem classe, dez trocas comum/rara, remoção de bônus, limites de variação e crítico, gatilho da espada lendária e retomada do mostruário com migração v8 para v9. A suíte também exercitou saves anteriores. Verificação visual dos impactos, cadência, HUD e demais efeitos pelo autor ainda pendente.

## G.4 · Verificação técnica

Build sem avisos e TesteProgressao sem janela no Godot 4.6.1 aprovados. Comparação dos ossos e empunhaduras com e sem traje em 24 combinações, trocas, acessórios e retomada v10. Interseções visuais e fluidez ficam com o autor pelo F5. Sem medição de FPS nesta entrega.

## G.5 · Saque

Build .NET sem erros ou avisos. TesteProgressao aprovado sem janela em Godot 4.6.1. Seed 42 com terreno, povoado e floresta, reinstalação do setor inicial e comparação da posição do baú. Testados também migração v10, retomada antes e depois de recolher, tentativa duplicada, mochila cheia e 20 ciclos de derrota com reposição controlada. A travessia real, o foco, o feixe e a leitura dos nomes no F5 ficam com o autor. Sem medição de FPS.

## G.6 · Laboratório

Build limpo e abertura sem janela de LaboratorioProgressao.tscn no Godot 4.6.1. TesteProgressao aprovado para o catálogo nos níveis 1, 10 e 20, seed 42, repetição dos perfis raros e simetria dos bônus. Regressão de saves v1–v11, mochila, trajes, missão, pet, habilidades, combate, baú e recarga de setor. Sem medição de FPS.

Ataques básicos diretos por segundo em dano esperado, classe da arma, conjunto Cedro sem colar, personagem, arma e Cascardo no nível indicado. A última coluna conta o golpe fatal recebido sem esquiva, guarda ou cura.

| Arma | Nível | DPS comum | DPS raro | DPS lendário | Golpe fatal |
|---|---:|---:|---:|---:|---:|
| Espada A | 1 | 14,01 | 14,43 | 15,49 | 32 |
| Espada A | 10 | 23,32 | 24,72 | 27,42 | 30 |
| Espada A | 20 | 33,54 | 36,59 | 41,97 | 30 |
| Agulhas | 1 | 12,56 | 13,51 | 14,65 | 29 |
| Agulhas | 10 | 19,15 | 22,14 | 24,93 | 23 |
| Agulhas | 20 | 25,28 | 31,33 | 36,74 | 20 |

Antes do ajuste no nível 20, Espada A comum/lendária tinha 36,49/45,66 DPS e Agulhas 27,51/42,62. A diferença relativa das adagas caiu para 45%. Uma seed não representa todas as combinações possíveis.

Saque com 10.000 tentativas por tabela, seed 42. As seis repetições produziram contagens idênticas. Compare com os [pesos](../jogo/PROJETO.md#g5--saque-regional).

| Origem | Vazio | Comum | Incomum | Raro | Épico | Lendário |
|---|---:|---:|---:|---:|---:|---:|
| Cascardo 1 |5521|2487|1686|306|0|0|
| Cascardo 2 |4524|2781|1807|672|216|0|
| Cascardo 3 |3521|2517|2192|1280|396|94|
| Baú 1 |0|4436|3467|1692|405|0|
| Baú 2 |0|2527|4002|2484|893|94|
| Baú 3 |0|1235|3201|3467|1791|306|

Pendentes com o autor no F5 e F6 ficam a legibilidade, o ritmo real dos encontros e o ciclo completo de coleta, troca e retomada.

## Fase H

Protocolo futuro, sem medições nesta revisão. Por bloco, compilar e verificar os contratos críticos. O autor fica com testes visuais e medições em jogo.

- H.1 · Conferir conversão de coordenadas, limites, persistência, isolamento por partida e consulta completa sem revelação. No F5 comparar direção, PINs e névoa antes e depois de retomar. Conferir o atlas técnico pelo F6.
- H.2–H.4 · Validar conectividade, colisões, chaves alcançáveis, retorno e reentrada. Registrar tempo de transição e picos com sementes reproduzíveis.
- H.5 · Verificar fases, pontos fracos, derrota e concessão única. O autor avalia legibilidade dos ataques, áudio, câmera e opções de resposta.
- H.6 · Comparar início, meio e teto, seis classes, duração, memória e tempos de quadro em visitas repetidas. Registrar seed, perfil gráfico e hardware. Separar testes isolados das medições de jogo.

## H.1 · Mapa e entradas

Build sem avisos ou erros e TesteProgressao sem janela no Godot 4.6.1 aprovados. Seed 42 com 12 entradas iguais em duas gerações. Conferidos caminho central seco, degraus de até um bloco, espaço livre até três blocos de altura e portão. Testados projeção e inversa, alternância sem descoberta, descoberta única, edição e exclusão de PIN no registro, persistência e migração de v1–v11 para v12. A suíte trabalhou em arquivo de teste.

Pendentes com o autor no F5 ficam legibilidade, controles de mouse, orientação visual, chegada efetiva às ruínas e gravação durante a exploração. Conferir camadas técnicas no F6. Sem medição de FPS ou varredura de todas as seeds.

## H.2 · Travessia

Godot 4.6.1 sem janela. Build sem erros ou avisos. TesteProgressao conferiu repetição e variação da planta, 12 combinações de seed e entrada, travessia física de cada ligação em ambos os sentidos e pontos de chegada do pet. Verificados save v13, leitura de v1–v12, reentrada com baú aberto, máscara de descoberta e velocidade nas extremidades do rolamento em caminhada e corrida.

`Terreno.tscn -- --validar-44` usa uma partida descartável. Passaram troca e restauração do mundo, ambiente interno, abertura e fechamento do mapa, presença do pet, saldo de recursos na entrada, comando de espada durante a esquiva e retomada. O ensaio chama a transição e injeta o comando de ataque diretamente. O uso real de E e do mouse, câmera, iluminação, fluidez e tempos de transição ficam com o autor. Não houve medição de FPS.

### H.2 · Refinamento de portal e cantaria

Oito modelos importados. Build sem erros ou avisos. O ensaio --validar-44 passou em OpenGL Compatibility, inclusive criação dos modelos e travessia. O ambiente restrito registrou falhas de gravação das preferências do editor na importação e do cache de shaders no teste. Sem erro de compilação de shader no log. Conferência visual e FPS pendentes.

H.2 · Planta v2. Build limpo. TesteProgressao passou com 12 plantas, três ramificações centrais e travessia bidirecional. --validar-44 passou sem janela. Aparência e desempenho no F5 ficam com o autor.

## H.3 · Guarnição

Build sem erros ou avisos. TesteProgressao sem janela passou pelos cinco tipos com alvo estacionário, aviso antes do contato, recompensa única, gravação e ausência do derrotado após leitura. --validar-44 passou com modelos, travessia e pet. Faltam avaliação visual, circulação em grupo e medição pelo autor.

## H.3 · Bloco 3.2

Build sem avisos e TesteProgressao sem janela aprovados. Conferidos DPS básico teórico de 18,23, base das artes de 3,6, soma de afixos críticos e parâmetros do Sismo. Testes de jogo e laboratório ficam com o autor.

## H.4 · Mecanismos

Build sem avisos ou erros. TesteProgressao passou em 12 plantas com trancas, exigência de chave, rota principal independente, alavanca e travessia após abertura. Verificados aviso, evasão e rearme da runa, gravação com chave, retomada após abrir a grade, derrota do guarda, mochila cheia e bloqueio de segunda recompensa. --validar-44 passou sem janela. Composição, alcance percebido e ritmo do combate ficam para o autor no F5.

## H.5 · Guardião

Build sem erros ou avisos. TesteProgressao passou em simulação sem janela pelas seis ações, aviso antes do impacto, salto sobre a onda, transição abaixo de 50%, contatos repetidos de lâmina e flecha até a derrota, pontos fracos, vitória única e coleta após mochila cheia e recarga. O teste de cena --validar-44 passou por invocação, vitória forçada, saída e montagem do machado. As simulações isolam mecânicas. Avaliação de dificuldade, câmera, animação, som e partidas completas pelo F5 ficam com o autor.

## H.6 · Tentativas

Godot 4.6.1 .NET sem janela, compilação sem avisos ou erros. TesteProgressao, --validar-44 e LaboratorioRuinas --validar-48 passaram. Migração até v14, planta antiga bloqueada, derrota, reentrada, reinício, prêmio único e IDs do resgate após salvar. SHA-256 da partida real idêntico antes e depois.

Última rodada da cena principal, seed 42, entrada 9, perfil 0/1/1/1/1/1, sem GPU. Entradas em 229,6 / 205,6 / 199,0 ms, saídas em 1,0 / 0,4 / 0,4 ms. Pico de delta 149,2 ms e RSS de 327,5 a 372,5 MiB. A simulação encadeia transições antes de liberar todos os nós no fim do quadro. Verificar a estabilização da memória e a pausa de entrada no F5 real. O cronômetro de transição mede o trabalho síncrono e exclui o fade.

DPS básico teórico do laboratório com arma comum, traje médio, sem habilidades ou deslocamento. Seed 42, entrada 0, 10 salas, 17 vigias, 2 elites.

| Classe | Nv. 1 | Nv. 10 | Nv. 20 |
|---|---:|---:|---:|
| Aventureiro | 14,0 | 23,3 | 33,5 |
| Patrulheiro | 7,0 | 12,7 | 19,9 |
| Ladino | 22,2 | 33,9 | 44,7 |
| Mago | 12,6 | 22,7 | 35,7 |
| Guerreiro | 16,1 | 26,8 | 38,5 |
| Paladino | 12,7 | 17,8 | 21,6 |

Para moderar o tempo de ataque contínuo das classes com menor DPS no teto, o Guardião mantém 280 PV iniciais e ganha 20 por nível em vez de 22. Baús especiais sobem de 19% a 28% de épico, descontados do raro, com 1% lendário. Verificar em jogo com as seis classes, especialmente arco e adagas. Pendentes duração de 10–20 min, leitura visual, comandos de confirmação e perfil com GPU pelo autor.

## Pressão dos inimigos

H.7 · Comparar a mesma seed, nível, equipamento e grupo antes e depois. No F5, repetir parado atacando, recuando em linha reta com ataque básico e usando esquiva ativa. Registrar tempo até primeira ameaça, golpes sofridos e duração. Se as duas primeiras estratégias vencerem sistematicamente sem risco, revisar aproximação, alcance e intervalos. Manter vitórias sem dano possíveis por domínio da esquiva. Travar a direção após o aviso, impedir golpes através de paredes e preservar recuperação punível. No F6, comparar poses e sinais isolados quando disponíveis. Acompanhar as pausas e o RSS da H.6.

## H.7.1 · Cascardos

Build sem avisos ou erros. Godot 4.6.1 sem janela, TesteProgressao aprovado, incluindo carregamento dos modelos. Em piso plano a quatro blocos, três variantes × 30/60/120 Hz × quatro respostas. Cada primeira carga acertou uma vez contra alvo parado ou recuando a 5 blocos/s desde o aviso. Movimento lateral à mesma velocidade e parede após aviso evitaram contato. Sem medições gráficas. Pendentes recuo contínuo antes do aviso, combate de grupo e encostas no F5. Manter acompanhamento da H.6.

## H.7.2 · Vigias

Build sem avisos ou erros. TesteProgressao sem janela carregou os cinco papéis comuns e com ornamentos de elite. Validou aviso antes do contato, previsão fixa do Arqueiro, defesa frontal e flanco do Espreitador. O importador gerou os 18 recursos. O Godot não conseguiu gravar as preferências globais do editor durante a importação. Pendentes avaliação visual e pressão dos grupos no F5. Manter acompanhamento da H.6.

## H.7.3 · Guardião

Build sem erros ou avisos. TesteProgressao verificou seis ataques, salto da onda, direção anunciada, reação a oito blocos nas duas fases, coroa, núcleo, Seiva e recuperação de pendências. A cena principal com --validar-44 em memória carregou as duas formas, venceu e reiniciou a instância. O editor registrou um erro de gravação segura durante a importação, sem identificar o arquivo. Os 17 módulos foram importados e carregados. Avaliação visual e dificuldade real com o autor. Manter pendências da H.6.

## H.7.4 · Salas e baús

Build sem avisos ou erros. TesteProgressao passou nas 12 plantas, travessias nos dois sentidos, trancas laterais e migração de pendências v2. Cena principal sem janela --validar-44 passou com os dois baús e reinício preservando o ID da Seiva. Seed 42, entrada 9, perfil 0/1/1/1/1/1. Entradas de 448,6 / 285,5 / 296,1 ms e RSS de 345,3 a 438,5 MiB em transições encadeadas. Investigar na H.7.7 a pausa, estabilização da memória e aviso ObjectDB ao sair. O importador gerou os três recursos mas não pôde gravar preferências globais do editor. Testes visuais com o autor.

## H.7.5 e H.7.6 · Verificações técnicas

Compilação sem avisos ou erros. TesteProgressao verificou seis ações, direção, resposta à distância, salto e pontos fracos. Cena principal descartável com --validar-44 verificou três séries por forma e proteção entre golpes. O teste de entrada simulou preparo e encerramento de cada um dos 18 gestos, cancelamento ao soltar e retomada de corte ou disparo. Não simula cada habilidade completa com seus alvos e deslocamentos. Pendentes avaliação visual e ritmo em jogo. Aviso ObjectDB ao sair voltou a ocorrer. Manter para H.7.7.

## H.7.7

Godot 4.6.1 sem janela, seed 42, entrada 9, perfil 0/1/1/1/1/1. 114.888 faces na estrutura. Amostra de três travessias, sem custo gráfico ou fade.

| Versão | Entradas (ms) | Pico de quadro (ms) | RSS observado (MiB) |
|---|---|---|---|
| H.6 | 229,6 / 205,6 / 199,0 | 149,2 | 327,5–372,5 |
| H.7.7 | 264,0 / 234,3 / 218,0 | 148,4 | 346,3–391,9 |

Saídas em 1,1 / 0,6 / 0,5 ms. A mediana de entrada ainda supera a H.6 em 28,7 ms. Manter pendentes a pausa, os picos e a estabilização da memória com GPU. A travessia automática registrou uma esquiva e zero golpes recebidos, sem sessão jogável cronometrada. Na saída, o log H.6 inclui classe ativa, nível, tempo ativo, golpes inimigos que reduziram a vida e esquivas iniciadas desde a entrada. Não conta armadilhas. Medir combate real no F5 com o autor.

DPS básico do laboratório em alvo neutro com arma comum, traje médio e sem habilidades.

| Classe | Nv. 1 | Nv. 10 | Nv. 20 |
|---|---:|---:|---:|
| Aventureiro | 14,0 | 23,3 | 33,5 |
| Patrulheiro | 7,0 | 12,7 | 19,9 |
| Ladino | 22,2 | 33,9 | 44,7 |
| Mago | 12,6 | 22,7 | 35,7 |
| Guerreiro | 16,1 | 26,8 | 38,5 |
| Paladino | 12,7 | 17,8 | 21,6 |

O Ladino lidera em alvo fixo. Conferir em jogo o custo de permanecer em alcance curto e a vantagem de distância do Patrulheiro antes de ajustar dano.

I.6 — Shift+F1 em depuração inicia uma amostra de 180 intervalos reais, em milissegundos, com mediana, p95, pico e RSS inicial/final do processo. Aguardar estabilização após viajar. Comparar mesma resolução e perfil na praça de Alta Pedra com moradores visíveis e fora da cidade. Registrar as duas saídas. Medições pendentes com o autor.

## Fase J

J.6 retomará as medições pendentes da I.6 e a investigação dos picos históricos, inclusive o de 406 ms. Separar o custo de abrir uma partida, viajar e entrar nas ruínas das amostras em repouso. Anotar seed, versão, perfil, resolução e percurso. Usar a mesma configuração para comparar praça e exterior com Shift+F1. Registrar o aviso intermitente de ObjectDB no encerramento separadamente. Medições com o autor.
