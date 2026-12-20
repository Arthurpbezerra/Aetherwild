# Estado atual

**Fases A, B e B.1 concluídas. Etapas 0 a 11e.3 aprovadas.** [Projeto e comandos](../jogo/PROJETO.md). Godot 4.6.1 .NET e SDK .NET 8.0.206.

F5 abre a exploração com o Modelo D em terceira pessoa com repouso e caminhada. V alterna a perspectiva. Use 1, 2 ou 3 para inspecionar e 4 para voltar. A janela acompanha a exploração. A cabeça da [fase B](etapas/B.md) está disponível em TesteCabeca.tscn com F6. A figura completa está em TesteFigura.tscn com F6. A exploração inclui floresta sintética com três espécies, pedras, tufos e arbustos. TesteArvores.tscn compara as três formas com F6. Use 5 para ir à margem do lago artificial e R para voltar ao início. Fase C ainda não iniciada.

**11e validada.** O autor escolheu o Modelo D. [Anatomia](../jogo/testes/etapa-11b/regua.png). [Rosto e cabelo](../jogo/testes/etapa-11c/regua.png). [Mãos em movimento](../jogo/testes/etapa-11d/degraus-salto.png). [Rosto restaurado no F5](../jogo/testes/etapa-11d.1/lago-frente.png). [Controle da 11e](../jogo/testes/etapa-11e/regua.png). **11e.3 aprovada pelo autor** após os refinamentos da branch refino/11e.1. [Controle 11e.2](../jogo/testes/etapa-11e.2/regua.png) e [referência aprovada 11e.3](../jogo/testes/etapa-11e.3/regua.png). Seguir a ordem do roteiro com foco na jogabilidade. Novas revisões visuais ficam para quando o autor solicitar. Próxima etapa sob solicitação, [12a](etapas/C.md).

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
