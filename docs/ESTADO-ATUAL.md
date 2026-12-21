# Estado atual

**Fases A, B e B.1 concluídas. Etapas 0 a 11e.3 aprovadas.** [Projeto e comandos](../jogo/PROJETO.md). Godot 4.6.1 .NET e SDK .NET 8.0.206.

F5 abre o continente com o Modelo D. WASD caminha, Shift + WASD corre e Espaço pula preservando o impulso. M abre e fecha o mapa e suspende o movimento. A roda ajusta o zoom em terceira pessoa. V alterna a câmera, 1 a 3 inspecionam o terreno, 4 volta à exploração, 5 vai à costa, 6 leva à margem do rio destacado quando disponível e R volta ao início. Oceano, lagos e rios têm água translúcida. No raso o personagem anda mais devagar. Em água profunda, WASD nada, Shift acelera, Ctrl mergulha e Espaço sobe ou ajuda a sair. Soltar Ctrl permite flutuar. A figura alterna braçadas e pernadas. A visão subaquática acompanha a câmera. A vegetação acompanha os biomas. A tecla 6 permite ver o bosque junto ao rio na semente 42. Para o mapa independente, abra [TesteContinentes.tscn](../jogo/TesteContinentes.tscn) e pressione F6. Use ← e → sem limite de tempo. C alterna os campos climáticos, R destaca o percurso em rios e S alterna as saídas em lagos.

**11e validada.** O autor escolheu o Modelo D. [Anatomia](../jogo/testes/etapa-11b/regua.png). [Rosto e cabelo](../jogo/testes/etapa-11c/regua.png). [Mãos em movimento](../jogo/testes/etapa-11d/degraus-salto.png). [Rosto restaurado no F5](../jogo/testes/etapa-11d.1/lago-frente.png). [Controle da 11e](../jogo/testes/etapa-11e/regua.png). **11e.3 aprovada pelo autor** após os refinamentos da branch refino/11e.1. [Controle 11e.2](../jogo/testes/etapa-11e.2/regua.png) e [referência aprovada 11e.3](../jogo/testes/etapa-11e.3/regua.png). Seguir a ordem do roteiro com foco na jogabilidade. Novas revisões visuais ficam para quando o autor solicitar. **Fase C validada até 17** na branch fase-c. Fase D não iniciada.

Planejamento da [fase D](etapas/D.md) atualizado. A criação prevê seis modelos editáveis em 18a, criação manual ou por modelo em 18b e escolha independente de classe em 18c. Implementação pendente.

## Registro por entrega

Ao encerrar uma etapa, atualizar o resumo acima e acrescentar uma linha. Incluir o caminho real do PROJETO.md assim que ele existir.

| Etapa e data | Resultado | Evidências e comandos | Pendências ou regressões | Próxima etapa elegível |
|---|---|---|---|---|
| 0 · 19/12/2026 | Passou na compilação, teste C# e captura | [Comandos](../jogo/PROJETO.md), [PNG aberto e validado](../jogo/testes/etapa-0/diagnostico.png), [medições](DESEMPENHO.md) | Primeira referência, sem regressões anteriores | 1 |
| 1 · 19/12/2026 | Passou nas contagens, oclusão, determinismo e inspeção visual | [Testes](../jogo/testes/etapa-1/teste.log), [quina](../jogo/testes/etapa-1/quina.png), [túnel](../jogo/testes/etapa-1/tunel.png), [32³](DESEMPENHO.md) | Escalas e 129.600 pixels da etapa 0 aprovados | 2 |
| 2 · 19/12/2026 | Passou nas duas ordens, edição e oclusão diagonal | [Testes](../jogo/testes/etapa-2/TesteSecoes.log), [imagens e comandos](../jogo/PROJETO.md), [medições](DESEMPENHO.md) | Regressões de dados 0 e 1 aprovadas | 3 |
| 3 · 19/12/2026 | Passou em 4×4 chunks, alturas, ordem inversa e inspeção visual | [Dados](../jogo/testes/etapa-3/TesteTerreno.log), [comandos e vistas](../jogo/PROJETO.md), [medições](DESEMPENHO.md) | Dados 0–2 e cores de 0 aprovados | 4 |
| 4 · 19/12/2026 | Travessia, subida, queda, parada, salto, parede e vistas aprovados | [Dados](../jogo/testes/etapa-4/TesteExploracao.log), [controles e comandos](../jogo/PROJETO.md) | Regressões de dados 0 a 3 aprovadas. Entrada física no editor não testada | 5 |
| 5 · 19/12/2026 | Três voltas renderizadas aprovadas, hashes idênticos, memória e FPS dentro das metas | [Medições](DESEMPENHO.md), [comandos](../jogo/PROJETO.md), [série](../jogo/testes/etapa-5/serie.log) | Dados 0–4 aprovados. Reinício síncrono. | 6a, somente mediante solicitação |
| 6a · 19/12/2026 | União, conectividade, cores e seis vistas aprovadas | [Dados](../jogo/testes/etapa-6a/dados.log), [comandos](../jogo/PROJETO.md), [medidas](DESEMPENHO.md) | Regressões 0–4 e fluxo rápido aprovados. F5 preservado. | 6b somente mediante solicitação |
| 6b · 19/12/2026 | 12 combinações, 9 ossos, 25 voxels e 24 vistas aprovados | [Dados](../jogo/testes/etapa-6b/dados.log), [controles](../jogo/PROJETO.md), [medidas](DESEMPENHO.md) | Dados 0–4, fluxo rápido e 6a aprovados. F5 preservado. | 7 somente mediante solicitação |
| 7 · 19/12/2026 | Repouso, caminhada, transição, encaixes e exploração aprovados | [Dados](../jogo/testes/etapa-7/dados.log), [comandos](../jogo/PROJETO.md), [medições](DESEMPENHO.md) | Apoio validado em piso plano. Regressões 0–4, fluxo rápido e 6a–6b aprovadas. | 8 somente mediante solicitação |
| 8 · 19/12/2026 | Carvalho, duas sementes e quatro chunks nas duas ordens aprovados | [Dados](../jogo/testes/etapa-8/dados.log), [controles](../jogo/PROJETO.md), [medições](DESEMPENHO.md) | Dados 0–4, fluxo rápido e 6a–7 aprovados | 9 somente mediante solicitação |
| 9 · 19/12/2026 | Três silhuetas em duas sementes aprovadas | [Dados](../jogo/testes/etapa-9/dados.log), [controles](../jogo/PROJETO.md), [medições](DESEMPENHO.md) | Dados 0–4, fluxo rápido e 6a–8 aprovados | 10 somente mediante solicitação |
| 10 · 19/12/2026 | Floresta aprovada em 42 e 73, lotes de 1, 10 e 100 árvores | [Dados](../jogo/testes/etapa-10/dados.log), [medições](DESEMPENHO.md), [comandos](../jogo/PROJETO.md) | Dados 0–4 e 6a–9, fluxo rápido e três voltas renderizadas aprovados | 11 somente mediante solicitação |
| 11 · 19/12/2026 | Água e atmosfera aprovadas em margem artificial | [Dados](../jogo/testes/etapa-11/dados.log), [medições](DESEMPENHO.md), [comandos](../jogo/PROJETO.md) | Regressões até 10 passaram. Pico de 128,47 ms na primeira volta | Fase C somente mediante solicitação |
| 11a · 19/12/2026 | Direção artística definida | [Referências e critérios de 11b e 11c](DIRECAO-ARTISTICA.md) | Revisão visual de 6a, 6b, 7 e 11. Somente documentação, sem novos testes de execução. | 11a.1 somente mediante solicitação |
| 11a.1 | Prancha preparada e conferida | [Estudo](DIRECAO-ARTISTICA.md) | Quatro vistas por figura, semente 42 | Comparar com D em 11a.2 |
| 11a.2 | Estudo isolado do Modelo D | [Prancha](../jogo/testes/etapa-11a.2/comparacao.png) | Cinco pares conferidos no Godot | Modelo D escolhido |
| 11b | Modelo D integrado ao F5 | [Dados](../jogo/testes/etapa-11b/dados.log) | Anatomia, exploração, movimento e fluxo rápido passaram | 11c sob solicitação |
| 11c | Rosto e cabelo do Modelo D | [Dados](../jogo/testes/etapa-11c/dados.log) | Recorte, brilhos, paletas, exploração e regressões passaram | 11d sob solicitação |
| 11d | Mãos independentes no F5 | [Dados](../jogo/testes/etapa-11d/dados.log) | Piso, degraus, salto, pouso, colisões e fluxo rápido passaram | 11d.1 sob solicitação |
| 11d.1 | Rosto e franja da 11b | [Comparação](../jogo/testes/etapa-11d.1/captura.log) | Proporções, paletas, mãos, colisões e câmeras validadas | 11e sob solicitação |
| 11e | Modelo D modular e três encaixes | [Marcadores](../jogo/testes/etapa-11e/encaixes.png) | 12 combinações na 6b e no Modelo D, movimento, exploração e regressões passaram | 11e.1 |
| 11e.1 | Silhueta facial | [Teste](../jogo/testes/etapa-11e.1/dados.log) | Orelhas, olhos, proporções, movimento e encaixes validados | 11e.2 |
| 11e.2 | Cabelo esculpido em camadas | [Dados](../jogo/testes/etapa-11e.2/dados.log) | Paletas, animação e encaixes validados | 11e.3 |
| 11e.3 | Equilíbrio da silhueta | [Variações](../jogo/testes/etapa-11e.3/variantes.png) | Movimento, colisões, encaixes e câmeras passaram | 12a sob solicitação |
| 12a | Continentes v1 | [Mapa de altitude](../jogo/testes/etapa-12a/altitude-42.png) | Escalas, intervalo e repetição passaram | 12b sob solicitação |
| 12b | Oceano e costa | [Litoral](../jogo/testes/etapa-12b/litoral-42.png) | Ilha, bacia isolada, diagonal, canal e repetição passaram | 13a sob solicitação |
| 13a | Lagos e extravasores | [Mapa](../jogo/testes/etapa-13a/lagos-42.png) | Bacia fechada, encadeamento, planalto, níveis e saídas passaram | 13b sob solicitação |
| 13b | Drenagem e fluxo | [Fluxo](../jogo/testes/etapa-13b/fluxo-42.png) e [direções](../jogo/testes/etapa-13b/direcoes-42.png) | Sem ciclos, todos os caminhos terminam e a contribuição é conservada | 13c sob solicitação |
| 13c | Rios | [Mapa](../jogo/testes/etapa-13c/rios-42.png) | Continuidade, profundidade, descida e confluência validadas | 14 sob solicitação |
| 14 | Clima | [Temperatura](../jogo/testes/etapa-14/temperatura-42.png) e [umidade](../jogo/testes/etapa-14/umidade-42.png) | Empates, campo constante, altitude e evaporação validados | 15 sob solicitação |
| 15 | Biomas | [Painel](../jogo/testes/etapa-15/vista-painel-42.png) | Todas as classes nas três referências, maior ocupação terrestre de 32,90% | 16a sob solicitação |
| 16a | Relevo continental | [Mapa](../jogo/testes/etapa-16a/mapa.png) e [percurso](../jogo/testes/etapa-16a/percurso.log) | Duas janelas, margens, colisões e três voltas de 60 s validadas | 16b sob solicitação |
| 16b | Água continental | [Costa](../jogo/testes/etapa-16b/costa.png) e [rio](../jogo/testes/etapa-16b/rio.png) | Quatro sementes, foz em lago e oceano, testes de emendas e três voltas concluídos | 16b.1 concluída |
| 16b.1 | Caminhada e corrida | [F5](../jogo/testes/etapa-16b.1/principal.log) e [percurso](../jogo/testes/etapa-16b.1/percurso.log) | Shift, impulso, colisões e três voltas aprovados | 16b.2 concluída |
| 16b.2 | Câmera | [F5](../jogo/testes/etapa-16b.2/principal.log) e [percurso](../jogo/testes/etapa-16b.2/percurso.log) | Órbita, zoom, degraus, colisões e mapa validados. Pico de 353 ms no percurso | 16b.3 concluída |
| 16b.3 | Física aquática | [F5](../jogo/testes/etapa-16b.3/principal.log) e [rio](../jogo/testes/etapa-16b.3/superficie.png) | Queda, flutuação, mergulho, aceleração, colisões e saída validados | 16b.4 concluída |
| 16b.4 | Animação e visão aquática | [Perfil](../jogo/testes/etapa-16b.4/perfil.png) e [F5](../jogo/testes/etapa-16b.4/principal.log) | Braçadas, pernadas, V, cruzamento da superfície e retorno à terra validados | 16c concluída |
| 16c | Integração visual | [Bosque](../jogo/testes/etapa-16c/bosque.png), [mapa](../jogo/testes/etapa-16c/mapa.png) e [teste](../jogo/testes/etapa-16c/principal.log) | Relevo, árvores, detalhes, escala e percurso validados na semente 42. Picos de tempo de quadro registrados em DESEMPENHO.md | 17 concluída |
| 17 | Validação em lote | [Painel](../jogo/testes/etapa-17/painel.png) e [medições](DESEMPENHO.md) | 30/30 reproduzíveis, zero ciclos. Neve explica ausência de Montanha na 23. Pico de 406 ms não reproduzido, causa em aberto | Aguardar orientação |
