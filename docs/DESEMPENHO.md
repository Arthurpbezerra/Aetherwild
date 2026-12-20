# Protocolo de validação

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
3. Para exploração, fixar câmera, semente e percurso de 60 s cruzando ao menos quatro fronteiras e retornando à origem. Repetir três vezes. Relatar média, percentis 95 e 99 e pior quadro em ms. Observar memória após retorno e pausas ao carregar.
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
