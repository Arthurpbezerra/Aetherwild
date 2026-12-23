# Fase D.1 — Assets voxel do mundo

**24a aprovada com cama de 2 × 3 blocos. 24b aprovada. 24c aprovada. 24d aprovada. 24e aprovada. 24f aprovada.** [Pranchas e medidas](../DIRECAO-ARTISTICA.md#24a--escala-do-ambiente). Executar uma etapa por vez. Preservar a exploração da [fase D](D.md), o Modelo D, o mapa e as cenas de teste existentes.

## Entregas e critérios de aceitação

| Etapa | Escopo | Como validar |
|---|---|---|
| 24a | Definir a [direção artística](../DIRECAO-ARTISTICA.md) do ambiente. Documentar paleta, escala, eixos, pivôs, volumes de colisão e convenções de nomes. | Comparar estudos de cama e arbusto com o personagem de frente, perfil e à distância de jogo. Registrar medidas, espaços de circulação e a escolha visual antes de produzir a coleção. |
| 24b | Preparar o fluxo MagicaVoxel → arquivo original `.vox` → recurso reutilizável no Godot 4 .NET. Criar um laboratório permanente pelo F6 com seleção, giro, zoom, régua e colisão visível. | Importar um modelo assimétrico de controle. Conferir cores, orientação, dimensões e apoio no piso. Editar, reimportar e reabrir sem duplicação. Rejeitar arquivo truncado ou recurso incompatível com diagnóstico claro. O laboratório permanece aberto até o usuário sair. |
| 24c | Produzir cama, cadeira, mesa e estante modulares com variantes de acabamento. | No laboratório, conferir altura junto ao personagem, encaixe no piso, espaço ocupado e colisão. Reservar 2 × 3 blocos para a cama e conferir a passagem na casa menor. Dormir e sentar ficam fora desta entrega. |
| 24d | Produzir arbustos com galhos, folhas e frutas removíveis, ervas, flores, cogumelos e pedras. | Alternar estados disponível e colhido no laboratório. Distinguir a fruta à distância de coleta. Conferir apoio, variações e identificação de cada recurso. |
| 24e | Produzir portas, janelas, módulos de telhado, cercas, placas e luminárias. | Montar uma fachada de teste. Conferir encaixes, variações de largura das casas, iluminação e passagem do personagem. Preservar as aberturas acessíveis. |
| 24f | Integrar os conjuntos pelo F5. Variar por semente e contexto, respeitando bioma, relevo, ruas e planta das casas. Retirar a representação provisória de cada objeto substituído. | Testar sementes 0, 1, 2, 42 e 73. Recarregar chunks em ordem diferente e comparar posições e variantes. Na 42, entrar e sair dos cinco interiores, conversar com Nara, colher uma fruta, salvar, reabrir e concluir a missão sem duplicar a coleta. Testar também partida da 24 com pet. |
| 24g | Medir e otimizar malhas, instâncias, colisões e carregamento. Revisar o conjunto no F5 e no laboratório. | Comparar com a etapa 24 pelo [protocolo](../DESEMPENHO.md). Verificar vegetação densa, vila e interiores, ausência de objetos duplicados nas emendas e retorno da memória após descarregamento. Registrar custos, regressões e pendências. Parar antes da [fase D.2](D.2.md). |

## Organização prevista

Manter fontes editáveis originais em `jogo/Assets/Furniture/`, `Nature/`, `Architecture/` e `Decorations/` sob a mesma raiz. Catalogar identificador estável, arquivo, variante, escala, pivô, ocupação, colisão e estados aplicáveis. Separar fontes dos dados gerados pelo importador. Exemplos de nomes futuros incluem `Bed_Wood_01.vox` e `Bush_Berry_01.vox`.

Planejar 25 a 40 modelos como estimativa para a coleção completa. Priorizar objetos reutilizáveis. Armas, criaturas, comércio, combate e novos tipos de cidade ficam fora desta fase.

## Validação da 24b

[Laboratório e controles](../../jogo/PROJETO.md#24b--laboratório-voxel). Modelos originais de controle em arquivos VOX 150 e 200 produzidos por código. A [edição de um voxel](../../jogo/testes/etapa-24b/edicao.log) e a [restauração](../../jogo/testes/etapa-24b/laboratorio.log) mantiveram o caminho e UID do barco, sem duplicação. Foram inspecionadas as vistas do [barco](../../jogo/testes/etapa-24b/barco.png), da [colisão](../../jogo/testes/etapa-24b/colisao.png) e do [foguete](../../jogo/testes/etapa-24b/foguete.png). A edição dentro do aplicativo MagicaVoxel não foi testada. Etapa aprovada pelo autor.

## Validação da 24c

O [catálogo de móveis](../DIRECAO-ARTISTICA.md#24c--mobília) registra duas variantes para cada peça. [Teste do laboratório](../../jogo/testes/etapa-24c/moveis.log) com comparação visual, verificação dos volumes e passagem na planta mínima. Etapa aprovada pelo autor. F5 e a fase de integração permanecem inalterados.

## Validação da 24d

[Catálogo](../DIRECAO-ARTISTICA.md#24d--natureza) com duas variações por família. A [validação do laboratório](../../jogo/testes/etapa-24d/natureza.log) cobre a identificação, a escala e a leitura a quatro blocos. A coleta simulada é reversível e não grava progresso. Etapa aprovada pelo autor.

## Validação da 24e

[Kit](../DIRECAO-ARTISTICA.md#24e--kit-de-fachada) com duas variantes por família. As [verificações](../../jogo/testes/etapa-24e/fachada.log) começam no catálogo e abrem a fachada por A. Conferir a passagem nos dois sentidos com Espaço e comparar as luminárias com L. A cena permite inspecionar a frente e o verso da fachada. A montagem no continente está na 24f.

## Validação da 24f

Na [cena principal](../../jogo/PROJETO.md#24f--mundo-procedural), regenerar 16 chunks em ordem inversa reproduziu todos os descritores, incluindo orientação e escala. As sementes 0, 1, 2, 42 e 73 produziram respectivamente 657, 819, 702, 498 e 735 objetos, com quatro camas e dez folhas de porta em cada amostra. [Registro do percurso](../../jogo/testes/etapa-24f/vila.log).

Na 42, o teste atravessou as cinco entradas nos dois sentidos, conversou com Nara e recuperou a posição interior e o diálogo em outro processo. A porta de Nara abre para dentro para liberar a rua transversal. Em partida separada, a [coleta](../../jogo/testes/etapa-24f/coleta.log) persistiu com o visual colhido, a segunda tentativa foi bloqueada e a [missão](../../jogo/testes/etapa-24f/concluir.log) terminou com Brumelo seguindo o jogador. A cópia da partida da 24 manteve pet e inventário antes e depois da migração. Backup idêntico ao original por SHA-256.

Capturas de interiores, fachada e missão inspecionadas. Regressões de animação, exploração, água e continentes passaram. A comparação com a etapa 24 está na 24g.

## Validação da 24g

- F6 em LaboratorioVox.tscn. Conferidas as superfícies dos [38 arquivos](../../jogo/testes/etapa-24g/laboratorio.log) e as regressões de [importação](../../jogo/testes/etapa-24g/24b.log), [mobília e passagem](../../jogo/testes/etapa-24g/24c.log), [natureza e coleta](../../jogo/testes/etapa-24g/24d.log) e [fachadas](../../jogo/testes/etapa-24g/24e.log). As três larguras permitiram ida e volta.
- F5 em Terreno.tscn. [Cinco sementes](../../jogo/testes/etapa-24g/vila.log), 16 chunks por semente gerados nas duas ordens, sem diferença de variante ou pivô. Na 42, entrada e saída das cinco casas, conversa, gravação, retomada, coleta única, missão e partida antiga com pet passaram. Mantida a grade simples de colisão. A física de 720 passos registrou mediana de 0,078 ms, p95 de 0,359 ms e máximo de 11,683 ms.
- Capturas abertas para revisão da mata, da vila, do interior e do laboratório. Conferidas as instâncias por recurso e a propriedade dos pivôs nas emendas. [Resultados e limitações](../DESEMPENHO.md#24g--assets-no-mundo).
