# Arquitetura planejada

## Responsabilidades

| Módulo C# | Dados e responsabilidade |
|---|---|
| Core | Coordenadas, escala, configuração versionada e sementes |
| Voxels | Seções, materiais, vizinhança e alteração localizada |
| WorldGen | Campos 2D, drenagem, colunas, estruturas e preenchimento |
| Rendering | Buffers de vértices, índices, conversão para ArrayMesh e materiais |
| Characters | Volumes originais, união, paletas, esqueleto e animação |
| Gameplay | Controle, interação, inventário, objetivos e persistência |
| UI | Criação de personagem, menus e diagnóstico |

Core, Voxels, a simulação e a construção de buffers devem ser testáveis em C# sem abrir uma cena. O adaptador Godot cria recursos, colisões e nós na thread principal. Trabalhadores recebem dados independentes e devolvem buffers com coordenada e versão da solicitação. Descartar resultados antigos. Limitar filas e trabalho de integração por quadro conforme as medições.

## Coordenadas e memória

- A simulação usa (x, y, z) com z vertical. Centralizar a conversão para Godot em (x, z, −y), inclusive normais, câmera e colisão. Testar ida e volta e orientação das faces.
- Cada célula cobre 4×4 blocos. Um chunk horizontal cobre 32×32 blocos, ou 8×8 células. Dividir a coluna em cinco seções de 32³. Usar intervalos semiabertos, com 0 ≤ z < 160. Uma janela alinhada de 128² cobre 16 chunks e até 80 seções de dados, fora margens de consulta.
- Guardar materiais e variações em arrays compactos com paleta. Começar com orçamento de 4 bytes por voxel, medir o tamanho real e dispensar seções vazias. Uma janela densa nesse orçamento ocupa 10 MiB antes de malhas, colisões e cópias.
- Indexar por posição local com x variando mais rápido. Consultar coordenadas globais para ruído e estruturas. Usar divisão pelo piso para coordenadas negativas nas margens.

## Contratos entre sistemas

1. Semente, versão do gerador e parâmetros definem o mapa. Derivar sementes de domínio por identificadores estáveis. Fixar algoritmo e ordem de serialização. Evitar hashes de objetos e aleatoriedade global.
2. A fonte provisória e a definitiva entregam colunas com a mesma convenção espacial. A definitiva lê altura, materiais, clima, água e vegetação. Interpolar campos contínuos. Reavaliar categorias por regras e preservar trajetórias dos canais.
3. Cada seção consulta uma margem de um voxel em todas as direções para faces e oclusão, inclusive diagonais. Consultar dados do vizinho mesmo quando sua malha ainda não existe. Invalidar seções que dependem das células alteradas.
4. Para estruturas, ampliar a busca de candidatos pelo alcance máximo da espécie, além da margem de oclusão. Gerar cada árvore pela posição global da raiz e escrever apenas a interseção local. Resolver sobreposições por prioridade estável, com madeira antes de folhas e desempate pela origem.
5. Separar geometria opaca e água. Remover faces entre líquidos iguais, preservar o leito visível e gerar colisão do terreno sólido. Medir o ganho da fusão de faces após variar as cores.
6. O salvamento identifica a versão do gerador e guarda diferenças em relação à base regenerável. Recusar versões incompatíveis com diagnóstico e preservar o arquivo original.

## Criação do personagem na fase D

Guardar a aparência editável e o identificador de classe em campos independentes. Um modelo visual fornece valores iniciais para a aparência. A prévia e o personagem controlado usam as mesmas escolhas e os mesmos encaixes. A classe fornece os itens iniciais na criação. Ao carregar uma partida, restaurar a aparência efetiva, a classe e os itens salvos, inclusive quando o equipamento já mudou.

## Limites de dependência

O terreno fornece dados para renderização e colisão. A simulação nunca consulta a cena para decidir o conteúdo de uma célula. A figura usa volumes menores e pivôs próprios, compartilhando somente as rotinas de malha compatíveis. Manter o formato de entrada separado da união para permitir um editor de modelos originais no futuro.

## Modelo D — encaixes de 11e

O Avatar jogável expõe três Marker3D filhos dos pivôs animados. Uma unidade local vale um voxel de figura (1/11 de bloco). Use o sistema de coordenadas do boneco no Godot, com +Y para cima, +Z para a frente e +X para a esquerda do personagem. A malha tem duas células por voxel. O marcador herda a escala do pivô sem aplicar novamente o fator 1/2 da malha.

| Marcador | Pai | Origem relativa ao pai | Orientação de repouso |
|---|---|---|---|
| EmpunhaduraD | MaoD | (0, 0, 0) | −17° em Z |
| EmpunhaduraE | MaoE | (0, 0, 0) | +17° em Z |
| Costas | Peito | X = 0, Y = 1,5, Z = −7 | Eixos do peito |

O pivô de cada mão coincide com o centro do punho. O eixo +Y local aponta ao longo do cabo e −Z indica o lado da marca transversal no teste. A orientação deriva da inclinação de cada punho. O pivô Peito fica 8 voxels acima das solas em repouso. Costas fica 1,5 voxel acima dele e 7 para trás, na face externa da mochila. Um acessório deve crescer para −Z. Para uma peça futura, alinhar a origem ao ponto de contato e usar a transformação local do marcador. Os marcadores não desenham geometria no F5.
