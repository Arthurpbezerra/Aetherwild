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

## Continentes v1 — 12a

Continentes recebe uma semente inteira e expõe uma grade de 256² células por índice (x,y) e por ReadOnlySpan, com X variando mais rápido. São quatro float por célula, totalizando 1 MiB de dados. O gerador usa apenas C# e o ruído de valor de Relevo, sem consultar as colunas provisórias.

1. Girar os eixos de amostragem com (4x+3y, 4y−3x) e multiplicar as escalas por cinco. Combinar cinco oitavas nos domínios 301–305 e aplicar a queda radial para obter Base em blocos. Esse campo intermediário admite valores negativos.
2. Compor Caos em [0,1] nos domínios 306–307 e Morros em [−1,1] nos domínios 308–310.
3. Somar à base a contribuição dos morros e do detalhe fino do domínio 311, modulados pelo caos. Limitar Altitude a [0,159] antes de converter para float. O nível 48 serve de referência.
4. Para comparar execuções, calcular SHA-256 das células em ordem linear, cada uma com Base, Caos, Morros e Altitude em IEEE 754 de 32 bits, little-endian. Registrar versão e semente junto ao hash.

## Litoral — 12b

Litoral lê a altitude contínua de Continentes e guarda uma zona por célula em um byte, na mesma ordem linear. A busca parte de todas as células da borda com altitude estritamente menor que Escalas.Mar. Propaga o oceano apenas pelos quatro lados entre células abaixo do nível. As demais células abaixo do nível são depressões internas. Entre as células com altura maior ou igual a 48, as que compartilham lado com o oceano são costa e as demais são interior. Cada célula oceânica entra uma vez na fila. A grade 256² ocupa 64 KiB e a fila temporária 256 KiB. O hash do litoral usa os bytes Interior 0, Costa 1, Oceano 2 e Depressão 3, com X variando mais rápido.

## Lagos — 13a

Lagos recebe a grade continental e o litoral correspondente. A fila de prioridade começa pelo oceano no nível 48 e pelas células secas do perímetro na cota do terreno. Processa primeiro a menor altura disponível, com desempate pelo índice linear. Ao encontrar terreno ainda não visitado abaixo da soleira, inunda por quatro lados a componente estritamente inferior a essa cota. Reinsere a soleira para permitir outras bacias com a mesma saída. Ordem local de visita X−, X+, Y−, Y+.

O terreno original permanece intacto. Ids usa −1 fora dos lagos e índices de Bacias nas células inundadas. Cada Bacia registra nível constante, área em células, índice da margem interna e índice da soleira adjacente. Superficie retorna nulo fora dos lagos, inclusive no oceano, definido pelo litoral. O hash usa primeiro os IDs Int32 e depois os registros na ordem de descoberta, com nível float e os três inteiros Int32 em little-endian.

## Drenagem — 13b

Drenagem mantém três vetores Int32 em ordem linear, sucessor, distância plana e fluxo. A altura efetiva é a superfície de cada lago, 48 no oceano e a altitude original no restante. Oceano e perímetro seco terminam com sucessor −1. Nas descidas, escolher o menor nível entre os quatro vizinhos, com desempate X−, X+, Y−, Y+. As saídas e as células com descida imediata têm distância zero.

Uma busca inversa em largura parte simultaneamente dessas células em ordem linear. Em níveis iguais, a primeira visita define a distância mínima e aponta para o vizinho já visitado. Um lago só pode enviar contribuição para fora pelo par margem interna e soleira da 13a. Cada passo reduz a altura efetiva ou, em empate, a distância. O algoritmo de Kahn soma uma unidade por célula não oceânica após receber todas as entradas. Uma grade incompleta ou cíclica gera erro. O hash intercala sucessor, distância e fluxo por célula, Int32 little-endian.

## 13c — Rede de rios

Rios indexa os trechos por célula terrestre fora de lagos com fluxo suficiente. Trajeto segue o sucessor da drenagem até lago, oceano ou saída seca (-1). Afluentes compartilham o trecho após a confluência. Um extravasor ativo é distinguido de uma nascente.

Para k = log2(fluxo / limiar), a largura em blocos é min(12, 1,5 + 1,25k) e a profundidade é min(5, 1 + 0,5k). O nível mantém a altitude original. O fundo é o nível menos a profundidade e substitui a altitude na cópia do terreno. Como o fluxo não diminui e o nível não sobe, o fundo também não sobe. O hash percorre canais em ordem de índice com BinaryWriter gravando De, Para, Largura, Fundo, Nivel, Afluentes e SaidaDeLago.

## 14 — Clima

[Clima](../jogo/WorldGen/Clima.cs) usa a altitude original e o fluxo acumulado. As células de oceano ficam zeradas e devem ser identificadas pelo litoral. Nas demais, os ruídos de temperatura (312–313) e umidade (314–315) misturam duas escalas com pesos 75% e 25%. A rocha usa o domínio 316. Cada campo de base, altitude e fluxo recebe postos independentes em [0,1]. O posto é a média dos índices empatados na ordenação crescente a partir de zero, dividida por N − 1. Valor único ou campo constante recebe 0,5.

- T = (postoT + 2 × (1 − postoAltitude) + rocha) / 2 − 1, em [−1,1].
- U inicial = (postoU + postoFluxo + 0,75 × 0,5) / 2,75, em [3/22, 19/22].
- U final = U inicial × (1 − 0,5 × max(0, T − 0,4) / 0,6), limitada teoricamente a [3/44, 19/22]. O painel usa [0,1] para comparar antes e depois.

O teste serializa em ordem crescente de índice fora do oceano com BinaryWriter. Cada registro contém índice Int32 e dez Single na ordem BaseT, BaseU, Rocha, PostoT, PostoU, PostoAltitude, PostoFluxo, Antes, Umidade e Temperatura.

## 15 — Biomas e afinidades

[Biomas](../jogo/WorldGen/Biomas.cs) mantém um Ambiente por célula. A água vem exclusivamente das máscaras de oceano, lago e canal, com densidade e pesos nulos. Em terra, a densidade multiplica umidade crescente entre 0,31 e 0,69, tolerância ao frio entre −0,65 e −0,20 e um fator espacial de 0,55 a 1. Os domínios 317 a 320 variam mata, carvalho, pinheiro e árvore morta. Os pesos relativos dependem de temperatura, umidade e densidade.

A primeira regra aplicável vence. Neve exige T < −0,42 e altitude ≥ 65. Montanha exige altitude ≥ 77, caos > 0,32 e densidade < 0,6. Deserto exige T > 0,36 e U < 0,31. Selva exige T > 0,23, U > 0,58 e densidade > 0,48. Savana exige T > 0,24 e U < 0,51. Taiga exige T < −0,22 e U > 0,32. Floresta exige densidade > 0,31. O restante é grama.

O hash percorre a grade com X variando primeiro. BinaryWriter grava o byte do bioma seguido por quatro Single na ordem densidade, carvalho, pinheiro e morta. Os campos anteriores mantêm hashes próprios.

## 16a — Colunas do continente

Terreno instancia uma fonte imutável por semente e a entrega ao Fluxo na carga inicial e nas tarefas de streaming. Cada bloco consulta os centros das células em coordenadas globais, com posição (bloco + 0,5) / 4 − 0,5 e amostras limitadas aos extremos da grade. Altitude, caos, temperatura e umidade são bilineares. O topo sólido é o piso da altitude original. A vizinhança usa a mesma função, inclusive nos cantos da margem de um voxel. Fora do mapa há ar.

As regras da 15 reavaliam a superfície por bloco. A máscara costeira e o fundo marinho usam areia. Inclinações acima de 0,83 têm prioridade e expõem pedra ou rocha musgosa. Variações locais nos domínios 321 e 322 modulam rocha profunda e superfície. Materiais 78 a 95 seguem o líquido reservado 77. Três blocos de subsolo separam superfície e rocha. As grades instaladas alimentam tanto a malha quanto a colisão do Corpo.

As posições de início e costa são células terrestres próximas de (99,184) e (113,154), com restrição de costa na segunda. O F6 indica as janelas de 128² blocos. O F5 move a janela de 4×4 chunks conforme o jogador caminha. As máscaras de canais e lagos permanecem no mapa global.

## 16b — Volumes de água

[Aguas](../jogo/WorldGen/Aguas.cs) prepara duas grades globais de bytes, nível e limite superior do leito, totalizando 2 MiB para 1024² colunas. Nível zero indica ausência de líquido. Oceano e lagos usam as máscaras e cotas da fase C. Cada célula cobre 4×4 colunas. O nível inteiro é o índice do último voxel líquido. O leito mantém a altitude interpolada quando ela já está abaixo do fundo calculado.

Os trechos ligam os centros discretos (4x+1, 4y+1). A linha avança um eixo por passo. A largura, o nível e o fundo variam entre amostras. A distância ao eixo resolve sobreposições, preservando bacias e oceano. Saídas de lago ativas ligam a margem interna à soleira. Nos desníveis o leito superior desce até permitir uma face compartilhada entre colunas molhadas. A grade global também atende às consultas de margem. A malha utiliza o material 77 e o shader da etapa 11. A colisão continua no sólido.

## 16b.1 — Locomoção

Terreno lê Shift físico e aproxima a velocidade de 4 ou 8 blocos/s a 24 blocos/s². Corpo normaliza a direção antes de aplicar a velocidade e retém o vetor horizontal de saída durante o salto. O deslocamento efetivo após colisão alimenta a fase da animação. O ciclo varia de 16 a 22 voxels e a fração de apoio de cada pé passa de 50% a 36%. Durante o apoio em ritmo constante a bota compensa o avanço da raiz. A corrida inclui uma fase de suspensão. O balanço de mãos aumenta e o peito inclina de 2° a 10° com a cabeça presa ao eixo do tronco. O shader distribui a flexão na calça do Modelo D. Sem alteração na geometria base, na caixa de colisão ou no gerador.

## 16b.2 — Órbita de terceira pessoa

[Orbita](../jogo/Exploracao/Orbita.cs) mantém altura filtrada, zoom desejado e distância efetiva. A altura dos pés passa por dois filtros exponenciais em série com taxa de 22 por segundo e atraso máximo de 1,02 bloco. Reposicionar reinicializa os filtros. O pivô fica 1,25 bloco acima dessa altura. Na primeira pessoa a altura dos olhos é limitada pelo topo do corpo na descida.

O mouse define diretamente a orientação em Terreno. A direção da câmera é convertida para a grade com Z vertical. O segmento até a distância máxima é testado contra caixas dos voxels sólidos expandidas em 0,16 bloco, incluindo quinas. A menor distância de entrada limita a posição imediatamente. O retorno e o zoom usam taxa exponencial de 10 por segundo. Água não conta como sólido. Abaixo de 1,15 bloco o avatar é ocultado sem mudar de modo.

## 16b.3 — Imersão e natação

Corpo consulta a coluna de voxels sob o centro dos pés em coordenadas globais. Imersao é a distância entre os pés e a face superior do líquido contínuo. Nadando exige pelo menos dois voxels de profundidade e imersão de 0,35 bloco. NoChao indica contato sólido, inclusive em mergulho. A entrada em natação cancela o impulso terrestre e reduz a velocidade vertical de impacto.

O controle vertical tende à imersão de 1,10 bloco em repouso. A velocidade de subida espontânea é limitada a 2,5 blocos/s e a assistida a 5. Ctrl prioriza o mergulho a 3,5 blocos/s. Os subpassos continuam consultando a caixa de colisão do personagem. A saída lateral perto da superfície verifica espaço acima do corpo e no destino. A câmera, as malhas e o gerador permanecem os da etapa anterior.

## 16b.4 — Pose de natação e câmera

Nado recebe o deslocamento horizontal efetivo, a velocidade vertical e o estado Nadando. A pose combina flutuação, inclinação, rotação lateral e contrarrotação da cabeça com os movimentos da figura. A mistura dura 0,25 s. A fase das pernas tem o dobro da frequência da fase das mãos. A transformação é aplicada no nó visual em torno de um pivô a 12 voxels dos pés, mantendo os encaixes e a colisão de Corpo.

A imersão do jogador ajusta a distância da câmera durante o mergulho sem substituir o zoom escolhido. O voxel na posição da lente controla a mistura entre os ambientes em cerca de 0,17 s. A troca de perspectiva e os reposicionamentos sincronizam a imagem imediatamente. O filtro não recebe entrada e fica abaixo da interface.

## 16c — Vegetação continental

Terreno fornece a mesma instância de TerrenoContinental a Fluxo e Floresta. Os candidatos usam células globais de 12×12 com deslocamento de 2 a 9 nos domínios 201 e 202. Os domínios 323 e 324 controlam aceitação por densidade e sorteio por afinidades climáticas. A raiz requer solo vegetal seco, variação de até dois blocos a dois de distância e ausência de água nos quatro pontos cardinais a três blocos. Não há árvores em deserto, neve ou montanha. Taiga exclui carvalho e selva exclui pinheiro.

O recorte inclui raízes externas em até 24 blocos, ordenadas por coordenadas. A malha usa a borda do vizinho. Apenas o ar recebe decoração. Os domínios 210 a 212 controlam os detalhes, com pedras também em solo árido e extensões apoiadas no mesmo nível. As chegadas de início, costa e rio reservam raios de 8 para raízes e 2 para centros de detalhes. Liquido.Bloqueia separa a colisão da solidez de renderização dos materiais 71 a 73. O ensaio histórico mantém as regras anteriores de distribuição.

## 18a — Montagem das variações

[Aparencia](../jogo/Figuras/Aparencia.cs) reúne espécie, corpo, corte, barba, olhar, índices de paleta e roupa visual. Cada modelo fornece uma instância inicial. Use uma cópia com with para editar sem alterar o catálogo. Montar resolve as cores da espécie e entrega um ModeloD para Avatar. A geração do mundo não depende dessas escolhas.

ModeloD compõe a grade antes da malha. O corte raspado apaga células da nuca. DeltaPerna desloca cintura, tronco, mãos e cabeça, enquanto Pescoco ajusta a altura da cabeça. Avatar ajusta os pivôs, inclusive dos ombros, e passa a altura da cintura ao shader da calça. As botas mantêm o apoio. O caminho sem aparência explícita preserva o controle de 11e.3. A cena de teste reutiliza a mesma malha para as duas vistas de cada figura.

## 18b — Prévia e teste no mundo

Criacao mantém o nome separado da cópia editável de Aparencia. A seleção de um modelo ou da base manual só troca a aparência. A prévia usa Avatar em SubViewport com mundo 3D próprio. A câmera ortográfica fica a três metros. Mudanças visuais recriam a figura, enquanto o giro e o zoom só solicitam um novo desenho. ModeloD registra os limites pintados de cada peça e Mesher.BuildRegion restringe a varredura sem recortar os vizinhos usados para oclusão. O terreno continua usando a grade inteira.

Ao testar, a cena instancia Terreno com VisualInicial e NomeJogador, suspendendo o desenho da prévia. F2 libera o mundo e devolve o cursor ao editor. O nome e a aparência duram até fechar a cena. A cena principal não depende da criação.

## 18b.2 — Caminhada

Passada calcula a fase pela distância e a inclinação da bota por interpolação suave. Avatar usa a mesma fase para contrapor mãos e ombros, amortecer o quadril e recuar o pé livre. A rotação local preserva a aresta do calcanhar ou da ponta. O shader da calça recebe a posição corrigida do tornozelo e os ângulos para ligar cintura, joelho e bota. O peso dos ajustes zera no repouso, na corrida plena e no nado pleno. A física e as colisões não mudam.

Laboratorio amostra Avatar diretamente para manter os dois lados na mesma fase, sem mover o mundo. CaminhadaAnterior desliga os ajustes só no controle à esquerda.

## 18b.3 — Corrida e transições

Avatar conserva o fator 1 + 0,04 × DeltaPerna ao reiniciar. Passada escala os ciclos de 16 e 22,8 voxels de figura e as elevações de 1,45 e 2,83. A fase depende da distância real. O apoio ocupa metade do ciclo por pé ao caminhar e 36% ao correr. A corrida aplica rotação própria das botas, inclinação do peito, impulso vertical e balanço de punhos e ombros. Os pesos são atenuados na água.

Terreno interpola a velocidade entre 4 e 8 blocos/s com a curva cúbica de Passada.Suave. A rampa pausa no ar e reinicia no reposicionamento. O laboratório reproduz a sequência a 60 Hz a partir do início para permitir revisão em qualquer sentido.

## 18c — Equipamento do personagem

Criacao.Classe.cs mantém Classe separada de Aparencia. Equipamento.Inicial resolve o par ordenado de itens. Vestir substitui apenas o suporte Item em cada marcador de empunhadura do Avatar. As malhas acompanham a animação das mãos. Terreno recebe ClasseInicial opcional e monta Equipado uma vez na criação do personagem. Sem classe inicial, o F5 mantém as mãos livres.

## 18c.1 — Referencial dos punhos

Equipamento.Repouso define o eixo do cabo, o giro e o deslocamento no espaço do osso. Avatar.PosarPunho aplica a pose ao marcador e à parte visual a partir da transformação original, preservando escala e pivô. O suporte Item permanece na origem local. Sem item, restaura-se o punho original.

## 18c.2 — Porte

Porte mantém o suporte original de cada item e a pose base do punho. Avatar aplica amortecimento por item à trajetória de Passada. O peso de Nado libera a mão e conduz uma interpolação no espaço do corpo. Ao cruzar metade da transição o mesmo suporte muda de pai entre a empunhadura e Costas. O laboratório reconstrói os estados a 60 Hz para permitir busca reversa.

## 19 — Seleção de voxel

Exploracao/Interacao.cs percorre as faces da grade por DDA em coordenadas da simulação. Consulta apenas seções residentes, atravessa ar e água e seleciona o primeiro sólido, inclusive vegetação baixa. Uma segunda consulta do peito até a face confirma alcance e visibilidade da mesma célula. Terreno.Interacao.cs projeta a mira, revalida na tecla E e apresenta a resposta. O alvo é transitório e não altera a geração.

## 20 — Inventário da sessão

Cada Terreno possui um Inventario em C# puro. Equipado é a fonte única para o conjunto vestido e sua contagem por mão. O inventário separa esses itens das pilhas consumíveis. Fonte.Localizar usa a posição global da copa do arbusto (73) inclusive ao mirar na base ou nas laterais (72). Tufos (71) usam a própria posição. O conjunto de fontes colhidas permanece ao descarregar chunks e reposicionar o personagem. A coleta consulta a seleção da etapa 19 no evento de tecla. Não há alteração de voxel ou versão do gerador.

## 21 — Criatura terrestre

Exploracao/Brumelo.cs simula estados e deslocamento em C# puro sobre Secoes. Cada subpasso de até 0,12 bloco exige apoio contínuo e dois blocos livres. Corpo verifica o contato lateral com o animal ativo. Figuras/BrumeloVisual.cs monta volumes separados e anima os pivôs sem reconstruir malhas. Terreno.Brumelo.cs coordena a instância, suspensa fora de 32 blocos ou sem região residente.

## 22 — Vínculo e acompanhamento

Terreno.Amizade apresenta a descoberta, oferta e conclusão. Brumelo.Alimentar verifica vínculo, distância, visibilidade e inventário. Só depois do consumo cria o vínculo no mesmo animal. O companheiro usa Corpo e deixa de bloquear o jogador. Segue em linha direta, com colisão e reagrupamento em solo seco livre próximo ao jogador se ficar travado ou muito distante. Não há busca de caminhos global. A simulação pausa com mapa ou inventário.

## 23 — Partida local

Exploracao/Partida.cs define o contrato JSON de formato 1 e gerador 1. Alterações incompatíveis no gerador exigem nova versão. A cena principal lê antes de construir o continente, restaura os equipamentos sem Iniciar e carrega a janela da posição salva. Fontes colhidas representam as diferenças persistentes da paisagem. Vetores seguem as coordenadas da simulação, com Z vertical. O pet vinculado retorna sem exigir nova fruta. Um pet distante da janela ativa é reunido ao jogador.

Terreno.Partida.cs copia o estado na thread principal. Uma tarefa sem acesso a nós grava o temporário na mesma pasta, descarrega os dados, relê para validar e renomeia sobre o destino. A cena aguarda a tarefa ao sair normalmente. Não sincroniza processos simultâneos. O identificador da partida distingue retomada e troca de personagem.

## Povoado da etapa 24

WorldGen/Povoado.cs envolve TerrenoContinental como IFonteColunas. Avalia até 16 posições cardeais entre 35 e 47 blocos do início, penalizando água, desnível e distância. A planta em coordenadas locais é construída antes dos trabalhos em paralelo. Cada recorte consulta o mesmo piso e os mesmos blocos estruturais, inclusive no halo. Floresta exclui raízes reservadas e Fluxo preserva as construções ao decorar. O atlas continental não desenha edifícios. Terreno.Vila.cs mantém Nara na cena e verifica distância, direção e linha de visão. O salvamento guarda o encontro, sem serializar a geometria.

## Fase D.1 · arquitetura proposta para assets

O MagicaVoxel será ferramenta de autoria. A 24b define o subconjunto de `.vox` aceito abaixo. Converter no editor para recursos que o jogo possa carregar sem instalar o modelador. Gerar uma malha compartilhada por variante com faces internas removidas e colisões simples por objeto. Evitar um nó por voxel.

Na 24f, Povoado e Floresta produzem ObjetoVox em C# puro. O chunk do pivô recebe tipo, variante, posição, giro e escala. Fluxo separa a malha do terreno da grade lógica de colisão e seleção. Terreno.Modelos resolve os arquivos VOX e agrupa por modelo em MultiMesh por chunk. Descarregar o chunk libera o lote e suas luzes. Na 24g, a coleta atualiza apenas os grupos da variante afetada no chunk da planta. O descarregamento libera os MultiMesh locais e mantém as malhas compartilhadas no catálogo da cena.

Preservar a identidade das fontes de coleta da etapa 20, hoje associadas aos blocos do arbusto. Resolver o alvo de F e E pela mesma chave persistente mesmo ao trocar a malha. Reconstruir os frutos a partir das fontes já colhidas. Validar a colisão na lógica de movimento do jogo e manter os dados de ocupação separados da aparência.

## 24b · Importação VOX

O [plugin de editor](../jogo/addons/vox/ImportadorVox.cs) associa .vox a ArrayMesh. O [leitor C# independente](../jogo/Voxels/LeitorVox.cs) interpreta o [formato do MagicaVoxel](https://github.com/ephtracy/voxel-model/blob/master/MagicaVoxel-file-format-vox.txt). A [conversão](../jogo/Voxels/MalhaVox.cs) usa Mesher e MalhaGodot. A paleta RGB alimenta cores de vértice com oclusão e sombreamento por face. O recurso guarda grade XYZ, escala, contagem de voxels e faces.

- Aceita versões 150 e 200 para um único par SIZE/XYZI, com PACK opcional de um modelo, RGBA ou paleta padrão. O índice 1 lê a primeira cor. O material é opaco. Seções auxiliares planas são ignoradas, inclusive materiais, camadas e transformações de cena. Exportar um único volume local estático. Não há composição de cenas ou animações.
- Até 16 MiB, 256 por eixo, 2.097.152 células e 65.536 voxels ocupados. Coordenadas repetidas ou fora da grade, índice zero, volumes adicionais e seções truncadas ou aninhadas geram diagnóstico.
- X, Y, Z locais passam a X, Z, −Y. Centro horizontal da grade e base do voxel ocupado mais baixo como pivô. Escala em voxels por bloco configurada no .import. Padrão 16. A caixa do laboratório usa os limites ocupados da malha, independentemente das margens da grade. A colisão do jogo permanece separada.
- O [laboratório](../jogo/LaboratorioVox.cs) usa apenas uma instância de modelo. A atualização recarrega o recurso pelo caminho da fonte, sem criar novos nós. A [API de importação do Godot](https://docs.godotengine.org/en/stable/tutorials/plugins/editor/import_plugins.html) administra o recurso derivado.

## 24d · estados de natureza

[LaboratorioVox.Natureza.cs](../jogo/LaboratorioVox.Natureza.cs) resolve pares .vox com grade e escala iguais. A lista omite _Picked e alterna a malha da instância atual sem mover pivô, câmera ou caixa de referência. A vista de alcance usa Interacao.Alcance medido da câmera ao centro do modelo cheio. É um ensaio de legibilidade isolado. A seleção real pelo peito e a oclusão no terreno continuam a cargo da exploração.

## D.2 · plano de renderização

Separar parâmetros gráficos por dispositivo da semente e do progresso da partida. Durante a 24h, inventariar iluminação por vértice, materiais sem iluminação, efeitos subaquáticos e compatibilidade. Aumentar o alcance visual por representações distantes sem exigir simulação e colisão em toda a paisagem. Conservar fontes de coleta, silhuetas, animações e geometria de colisão ao trocar de perfil. Nenhum desses ajustes é ativado pela 24d.

## 24e · fachada isolada

[Fachada.cs](../jogo/Fachada.cs) monta uma parede e piso de teste com Grade e Mesher. As peças usam recursos ArrayMesh reutilizados por caminho. Cada lado recebe uma série de telhas que sobe um bloco por passo, em duas fileiras de profundidade. O centro recebe a cumeeira. As folhas de porta abertas ficam fora dos três blocos centrais. A parede de teste alimenta Corpo numa grade local e o teste compara o vão com os limites transformados dos módulos. O catálogo exibe as caixas individuais. O movimento na fachada é restrito ao trajeto central.

O material local recebe iluminação ambiente, direcional e três OmniLight3D. Ao acender, a lanterna recupera as cores de vértice originais e a luz pontual ilumina os objetos próximos. O material importado compartilhado permanece intacto. A cena não altera WorldGen, Terreno.tscn ou a partida.

## 24g · Geometria importada

O importador VOX v1 usa CompactadorVox depois do Mesher e antes de aplicar escala e pivô. Agrupa retângulos coplanares somente se a normal e a cor iluminada forem idênticas nos quatro vértices de cada face. Mantém a diagonal e os quatro tons em faces com oclusão variável. O recurso informa faces_originais e faces. A grade lógica permanece independente dos triângulos do modelo. A verificação no laboratório reexpande cada retângulo, compara a cobertura e as cores com a origem e confere o total de índices do recurso importado.

## 24h · Inventário gráfico

- Em Terreno.cs, a malha do terreno e os MultiMesh do povoado e da natureza usam StandardMaterial3D com cor por vértice, rugosidade 1 e reflexo especular desligado. O Mesher já incorpora orientação da face e oclusão nos vértices. O sol direcional e o ambiente azulado iluminam esse conjunto. Conferir o risco de escurecimento duplo ao planejar sombras.
- O importador VOX usa Unshaded. Na exploração, Terreno.Modelos substitui o material, exceto nas luminárias. Estas mantêm a cor própria e uma OmniLight3D. Avatar, Modelo D, equipamentos e Brumelo usam materiais sem iluminação dinâmica. Nara reutiliza o avatar. A cor desses objetos também muda na prévia em tela.
- Agua.gdshader mantém transparência e movimento. Na imersão, Terreno.VisaoAquatica modifica a névoa e a luz ambiente e sobrepõe VisaoAquatica.gdshader. A prévia em Terreno.Estilos.cs usa um ColorRect antes desse filtro e da interface. Lê a imagem 3D uma vez por pixel, sem vizinhos, sem reconstruir profundidade e sem alterar materiais. Em A o retângulo fica oculto ou nem é criado.
- Compatibility no dispositivo testado executa a leitura da tela, luzes, céu procedural e névoa usados aqui. A cópia de tela pode custar largura de banda. Uma alternativa barata é ajustar as cores de origem e a luz ambiente, com cuidado nos objetos sem iluminação. Uma alternativa mais cara é separar a iluminação por material e avaliar sombras reais. O estudo não requer efeitos exclusivos de Forward+ nem testa troca de renderizador.

## 24i · Iluminação na exploração

Terreno.Luz.cs configura uma única DirectionalLight3D. Duas cascatas com transição, divisão a 32% do alcance e atenuação a partir de 82%. A rotação de −48° e −35° em X e Y mantém projeção lateral. Cor solar #FFE6BA e energia 0,39. Ambiente #CEDFFF com energia 0,78. A transição subaquática interpola a cor a partir do ambiente ativo e a recupera na saída. K troca a projeção sem recriar a luz nem alterar o mundo.

Terreno aplica o material opaco fosco com cor de vértice às instâncias de personagem, equipamento, Nara e Brumelo. O disco antigo do pet fica oculto na exploração. A calça usa dois shaders que incluem a mesma deformação. O construtor de Avatar escolhe o recurso antes de configurar os parâmetros do modelo. Os laboratórios preservam o material anterior. As malhas do terreno e os lotes de modelos usam a projeção nativa. As lâmpadas mantêm o material emissivo aparente sem iluminação dinâmica e luzes locais sem mapas de sombra. Nenhum passe adicional de oclusão foi introduzido.

## 24j · Oclusão e contato local

Mesher mantém os quatro níveis e a escolha da diagonal. Nas superfícies sólidas das malhas com água separada, a atenuação por vértice usa os multiplicadores 1, 0,86, 0,71 e 0,57. Água, VOX importados e figuras mantêm a curva anterior. A mudança não afeta os identificadores da grade.

Terreno.Contato.cs agrupa as manchas estáticas por chunk em um MultiMesh próprio, separado dos grupos de objetos coletáveis. A coleta preserva o apoio. Descarregar o chunk libera também o lote de contato. A cena reserva cinco apoios móveis para as botas do jogador e de Nara e a base do Brumelo. Confere suporte sólido, altura e limites laterais da célula. Oculta os apoios do jogador ao nadar, saltar ou esconder o avatar.

Contato.gdshader desenha uma forma suave sobre o piso, com teste de profundidade e sem escrever profundidade ou projetar sombra. O efeito perde força de 12 a 23 blocos. As formas são aproximações do volume dos modelos. O modo leve oculta essas formas, mantendo os recursos disponíveis para a troca imediata com O. O custo de preparação e memória dos lotes permanece.

## 24k · Máscara de vento

Fluxo calcula a máscara por seção na tarefa de malha. Copa usa os quatro vértices de cada face e consulta as oito células em torno do canto, incluindo a borda vizinha. MalhaGodot envia o peso pelo alfa da cor nas seções com folhas. Vento.gdshader mantém a superfície opaca e usa coordenadas mundiais. Para MultiMesh de plantas, o peso depende da altura sobre o pivô da instância, inclusive nas variantes colhidas.

## 24l · Paisagem distante

[Terreno.Horizonte.cs](../jogo/Terreno.Horizonte.cs) amostra a superfície do povoado e do continente a cada quatro blocos. A textura RGBA8 de 257 × 257 guarda cor e altura, incluindo a lâmina de água. A máscara R8 de 32 × 32 acompanha instalação e remoção de chunks. [Horizonte.gdshader](../jogo/Horizonte.gdshader) rebaixa os vértices cobertos pela janela detalhada e conserva os compartilhados com áreas pendentes. O plano acompanha a câmera em múltiplos de quatro. As dimensões do shader dependem do mundo de 1024 blocos.

A máscara de vento usa 0 para solo, 128 para madeira e apoios e 255 para folhas livres. A dissolução de árvores e plantas entre 35 e 46 blocos usa a posição da câmera principal. As vistas ortográficas desligam a dissolução e o plano.

## 24l.1 · Paisagem por nível de detalhe

[Terreno.Paisagem.cs](../jogo/Terreno.Paisagem.cs) agrupa caixas por setores de 128 blocos e categoria em MultiMesh. As raízes, espécies e escalas procedem da floresta da seed. As paredes e coberturas vêm das colunas e dos módulos do povoado. A vegetação baixa reutiliza a seleção de detalhes do gerador. A máscara de seções instaladas recorta somente as representações simplificadas. O shader reduz volumes secundários das copas de 86 a 119 blocos e usa um limite por categoria. O vento local deixa de descartar fragmentos por distância.

## 24m · Pós-processamento

[Cor.gdshader](../jogo/Cor.gdshader) aplica o ajuste em um ColorRect abaixo da sobreposição aquática e da interface. A cor base vem do pixel central. Com brilho ativo, oito amostras próximas selecionam fontes claras, reflexos e tons quentes. A contribuição depende da margem de cada canal até o branco. O filtro recebe a fração de imersão da câmera e omite as amostras extras sob imersão completa.

## 24n · Preferências locais

[Terreno.Graficos.cs](../jogo/Terreno.Graficos.cs) centraliza leitura e escrita por ConfigFile. A seção video guarda os índices msaa, sombras, distancia, cor, brilho e contato. Chaves ausentes, tipos inválidos e valores fora dos limites usam o padrão por campo. O painel mantém edições locais até aplicar. Bloqueia movimento e atalhos da exploração durante a edição e restaura o cursor ao fechar. A cena devolve o MSAA anterior ao viewport na saída.

## 24o · Perfis e descarte de setores

Os perfis reutilizam os campos do arquivo da 24n. A interface deduz a combinação ativa sem duplicar estado. A região de cada lote distante é o retângulo das raízes em XZ. Reavaliar após oito blocos de deslocamento da câmera ou troca de alcance, com oito blocos de folga e limite próprio da categoria. O shader mantém o recorte fino. Os quatro planos são criados sob demanda e reutilizados durante a vida da cena. Luzes de lanternas perdem intensidade entre 26 e 40 blocos.

## Contratos planejados após a 24o

- [D.3](etapas/D.3.md) deve distinguir simulação, detalhe visual e horizonte. Usar os mesmos dados da seed para as representações. Uma troca visual não pode duplicar NPCs, colisores, recompensas ou estados de coleta. Preservar a representação anterior até a substituta estar disponível.
- [D.4](etapas/D.4.md) deve medir deslocamento físico e fase da passada separadamente. Manter a caixa de colisão comum às aparências e os marcadores das armas.
- Para E, estudar regras de ação em C# testáveis fora da cena. Terreno coordena entrada e mundo. Avatar aplica a pose composta. Antes de gravar novos campos, considerar a validação estrita do JSON em [Partida.cs](../jogo/Exploracao/Partida.cs).

## 24p e 24q · Fachadas e água distante

A fachada usa intervalos de voxels consecutivos do mesmo material. O marcador lógico 112 e células vazias interrompem o intervalo. A fundação só se estende abaixo de blocos apoiados no piso. A cobertura usa o giro do módulo para alinhar o eixo de dois blocos com as fileiras.

A máscara R8 de água vem dos níveis por bloco de Aguas com as substituições de piso do povoado. Zero indica seco. [AguaDistante.cs](../jogo/WorldGen/AguaDistante.cs) reúne trechos contíguos de igual nível em faixas e fecha quedas entre níveis. O shader compartilhado usa a posição mundial e a mesma altura física. A máscara de seções instaladas exclui a lâmina distante onde há malha local. A física continua consultando as seções locais.

## 24r e 24s

[RelevoDistante](../jogo/WorldGen/RelevoDistante.cs) lê o piso do povoado e do continente por bloco. Agrupa retângulos de altura e material iguais em setores estáticos de 128 × 128 e consulta vizinhos além da borda para fechar degraus e margens. A máscara considera a coluna alta dona da parede. A cena reutiliza uma malha de trabalho para enviar os setores. A vegetação usa a cota das raízes e detalhes, com vento apenas nas peças vegetais marcadas. A máscara continua excluindo o desenho distante nas seções instaladas.

## 24t · Faixa de detalhe

[Terreno.Detalhe.cs](../jogo/Terreno.Detalhe.cs) cruza o disco horizontal da câmera com seções de 32 × 32. Replaneja após dois blocos de movimento, troca de alcance ou alteração da janela local. Prioriza menor distância ao retângulo. A fila aguarda o fluxo local, com até duas tarefas de geração, uma instalação e quatro remoções por quadro. Resultados obsoletos são descartados.

Fluxo.GerarFonte produz dados temporários sem acessar a cena. Só a thread principal envia as malhas e agrupa os modelos visuais, sem luzes adicionais. A máscara R8 indica detalhe instalado de qualquer origem. Apenas a janela local instala grades no Mundo e registra lotes de interação. Ao receber uma seção local, a cena libera a cópia visual. O horizonte continua disponível para cobrir regiões sem detalhe.

## 24u · Transferência de malhas

Ao sair da janela local, a seção entrega as malhas e os grupos de modelos já desenhados à faixa visual. Remove grades, referências interativas, luzes locais e apoios de contato. Ao voltar, espera a geração local ficar pronta, recupera as malhas de terreno por nível vertical e recria os lotes interativos com o estado de coleta vigente. A troca ocorre na thread principal antes da atualização da máscara. Resultados visuais atrasados não substituem seções já cobertas.

## 24y · Movimento

Corpo define a velocidade terrestre e limita o impulso de salto e a velocidade usada no cálculo aquático. A animação recebe a intensidade da aceleração separada da velocidade física. Passada inicia em D, que reproduz A ao caminhar. O laboratório usa a velocidade selecionada também na sequência de transições. Porte ajusta os punhos pelo tipo do item durante a corrida, sem trocar os marcadores ou atrelar a classe ao modelo.

## Fase E · Contratos planejados

A [E.1](etapas/E.1.md) começa pela evolução da ação em C# testável sem cena. Separar a intenção de movimento da direção do golpe. Compor locomoção, ação e aplicação final no avatar. Manter os pivôs do Modelo D e os marcadores de empunhadura e costas. Durante o corte, referenciar as mãos ao peito sem herdar indevidamente a orientação de repouso. Reutilizar a pose no F6 e F5.

Terreno coordena a cena. A ação controla preparação, janela ativa e recuperação. Rastrear os alvos já atingidos por golpe e o volume percorrido pela lâmina entre amostras. Verificar obstáculos do mundo. A interação por raio continua independente. Separar o deslocamento da esquiva do impulso do salto. O movimento visual não substitui a colisão física.

Na E.2, projetar leitura compatível com o JSON da D.4 por valores padrão ou migração versionada antes de gravar novos campos. Preservar arquivos ilegíveis, missão, inventário, personagem, pet e preferências gráficas separadas. A E.6 amplia a validação para múltiplos alvos e partidas de versões diferentes.

## E.1 · Corte de espada

`Exploracao/CorteEspada.cs` controla o relógio e testa os segmentos da lâmina em coordenadas da simulação. `Figuras/Avatar.cs` compõe a ação sobre a passada e converte as extremidades da malha da espada em pontos do mundo pela empunhadura direita. `Terreno.Treino.cs` integra o alvo único, o painel, a arma emprestada e o teste de voxels sólidos. O intervalo ativo é recortado antes de interpolar os segmentos com espaçamento máximo de 0,025 bloco entre amostras das extremidades. É uma aproximação linear entre poses. O boneco tem volumes simplificados e o registro único vale para este alvo.

## Bloco 1.1

`Figuras/Espadas.cs` descreve volumes procedurais com quatro células por voxel da figura. O catálogo é independente de `ItemInicial` e do JSON. `Avatar.ExibirEspada` oculta temporariamente os suportes equipados. A peça acompanha o marcador direito e o segundo punho usa o mesmo eixo a 18 células de distância. As poses de exposição são estáticas. O laboratório compara duas amostras em escala comum. A exploração bloqueia o corte durante a prévia e restaura o equipamento ao sair dela.

## Bloco 1.2

O modo de exposição estática da 1.1 permanece no laboratório. Para os golpes, Equipamento.Vestir associa ao avatar o modelo escolhido ou A por padrão. RitmoCorte fornece peso, fase e progresso angular ao mundo e ao laboratório. Avatar.Cabo define o referencial compartilhado pelos dois punhos com separação de 4,5 voxels da figura. A transição para o nado devolve o controle ao sistema de recolhimento.

O segmento de acerto usa os limites da lâmina no catálogo e a transformação global da empunhadura. A ponta chanfrada de F inclui deslocamento lateral. A varredura continua aproximada por segmentos entre poses, sem simular toda a largura da lâmina. Nenhum novo campo persistente.

## Bloco 1.3

AjusteGolpe.Calcular compõe os tempos base por empunhadura com o tipo, multiplicadores de fase e o inverso de AttackSpeed. Um fator adicional permite efeitos futuros sem alterar a configuração do usuário. A velocidade efetiva fica limitada a 0,5–3×. A ação captura o ritmo no início. A pose usa o mesmo relógio que o teste do fio. GestoEspada.Cabo orienta o eixo X da lâmina na tangente do arco e o eixo Y ao longo do cabo. A estocada translada a ponta em linha reta. A subdivisão do golpe amostra o movimento entre passos de física sem reaplicar o deslocamento ao jogador.

PainelGolpes compartilha os controles entre as cenas. Salvar escreve somente `user://treino-espadas.cfg`. O laboratório reproduz o gesto no lugar. A redução da velocidade terrestre é observável no F5.

## Bloco 1.4

A seção interface em `user://graficos.cfg` guarda ponto e assistencia fora dos seis valores do perfil gráfico. Configuração antiga sem essas chaves começa com ambos desligados. Aplicar salva os dois valores e Y grava a assistência ao alternar. A seleção de objetos ainda usa CentroMira mesmo com a marca oculta.

MiraTreino calcula a diferença angular pelo menor arco. Terreno fornece distância e visibilidade e aplica a correção ao golpe. A câmera acompanha o rumo normal também no treino. O diagnóstico amostra o intervalo real entre chamadas de _Process somente quando solicitado.

## E.2 · Encontro

Exploracao/Cascardo.cs mantém a máquina de estados em coordenadas da simulação. O inseto usa a consulta de piso livre de Brumelo e o traçado de Interacao, sem compartilhar o comportamento do pet. Corpo testa aproximação horizontal. CorteEspada usa a caixa do alvo mais próximo e a mesma varredura do fio contra obstáculos. Terreno.Encontro atualiza o encontro no passo de física da exploração após o jogador. Figuras/CascardoVisual apenas representa a pose. Partida persiste a vida de ambos.

## E.3 · Movimento defensivo

PassoDefensivo compartilha a curva cúbica e os tempos entre o laboratório e a exploração. Esquiva captura direção, variante e proteção. Terreno fornece a diferença de percurso por quadro a Corpo, que subdivide deslocamentos em até 0,25 bloco e interrompe o avanço ao perder o apoio ou entrar na água. Avatar aplica a pose ao nó visual interno. O giro não altera câmera, caixa física ou impulso do salto. O Brumelo continua seguindo sem reagrupar durante a ação. O estado é transitório.

## E.4 · Bloco 4

Exploracao/Combo.cs controla ordem, mão ativa, reserva de entrada e ângulo da guarda. CorteEspada mantém o relógio e um único contato por ação. Avatar.Fio transforma a lâmina da mão ativa ou a aresta do machado para a simulação. Os dois punhos do machado derivam do mesmo cabo. Terreno.Treino integra o clique, a troca temporária e os cancelamentos. Terreno.Encontro testa o atacante contra a orientação do avatar após a verificação de contato do Cascardo. Laboratorio reconstrói a sequência com as mesmas regras, sem física ou dano.

Atributos de combate usam float. Exploracao/Vida.cs concentra limites, arredondamento a três casas, tratamento de valores não finitos e sinalização única de derrota. Partida valida os campos pela mesma regra e preserva a fração do jogador e do inimigo. Inventário e contagens continuam inteiros.

## E.4 · Arsenal de treino

ModeloArma reúne as variantes de ensaio sem estender o enum serializado. Equipamento constrói as peças e informa o modelo ao Avatar para calcular a aresta ou ponta ativa. GestoEspada.Estocar orienta cada adaga na direção do avanço. O painel em Terreno.Arsenal usa um SubViewport isolado para prévia e só aplica o empréstimo ao confirmar. A exploração e o laboratório usam o mesmo catálogo, Combo e PerfilCombate. O modo manual de espada permanece separado.

### Bloco 4.2

RitmoCorte.Mobilidade descreve a curva instantânea. TempoPerdido integra a redução na preparação, contato e recuperação. Terreno usa a diferença entre amostras e o laboratório recompõe a fase da passada pela distância integrada. ModeloArma fornece centro, raio, gume, escala e separação das mãos. Equipamento e Avatar compartilham as medidas para malha e contato. O ajuste vertical do cabo considera o piso local, sem consulta adicional ao terreno.

## E.4 · Disparos

`Disparo` controla o ciclo. `Projetil` testa cada segmento até o alcance ou limite residente e escolhe o contato mais próximo entre voxels, boneco e Cascardo. O emissor não integra a lista de alvos. `Terreno.Disparo` verifica o caminho do peito à arma e direciona o tiro ao ponto da mira. `TiroVisual` fornece a origem na arma e compartilha as poses com o laboratório. O F6 não simula dano nem trajetória.

## E.5 · Resposta de combate

CorteEspada registra o contato aprovado. Terreno.Disparo apura a perda de vida depois da aplicação e encaminha o resultado a Terreno.Efeitos. O rastro guarda até 32 amostras do fio por até 75 ms. Partículas e textos reutilizam 36 cubos e oito rótulos. SonsCombate sintetiza oito amostras PCM na inicialização e alterna quatro canais. O laboratório compartilha Rastro, sem dano. Cascardo.Recuar usa o movimento validado do inimigo em passos de até 0,06 bloco, mantendo a direção anunciada.

## E.6 · Encontros

Exploracao/Bandos calcula os postos sem cenas, usando a malha lógica residente e a superfície da coluna. O ID é o índice linear do setor vezes três mais a vaga. Terreno.Bandos revisa a vizinhança de 3 × 3 setores a cada 0,35 s, registra vida ao descarregar e reutiliza os modelos de Cascardo. Corpo, mira, ataques e projéteis consultam a mesma lista. CorteEspada limpa os IDs atingidos a cada novo golpe. A simulação não depende do efeito visual. O arquivo recebe uma cópia ordenada dos estados antes da gravação assíncrona.

## E.7 · HUD

Terreno.Hud centraliza tipografia, layout e desenho dos dois indicadores na camada existente. O desenho é invalidado quando muda o inteiro exibido. A fonte [Cedro Pixel](../jogo/Assets/HUD/CedroPixel.ttf) é um recurso local. O [gerador](../ferramentas/fonte_cedro.py) usa Python e fontTools somente para editar a tipografia. O jogo carrega o TTF diretamente pelo Godot.

## E.7 · Bloco 9

Terreno.Rotulos projeta as posições pela câmera e desenha nomes individuais na camada do HUD. A barra lê Vida.Fracao, independente do arredondamento numérico. Os rótulos são filtrados por distância, visibilidade, setor e linha de visão. Há limite de deslocamento vertical para evitar associar um nome ao vizinho. Em aglomerações, rótulos sem espaço podem ficar ocultos. Terreno.Amizade controla o resumo e os detalhes. Terreno.Interacao dá prioridade às mensagens temporárias, depois conversa, oferta, coleta e exame.

## E.7 · Bloco 10

`jogo/MenuCedro.cs` reúne a fonte do HUD, paleta, tema dos controles, ícones e centralização dos painéis de inventário, arsenal e gráficos. Cada tela mantém seus eventos e estado. A criação e o laboratório preservam a escala própria.

## Porte D aprovado

Avatar usa PorteVisual.CompactoD por padrão e preserva as escalas independentes de mão e arma. A física do jogador é independente da grade visual. EscalaMundo mede malhas em repouso, sem alterar colisões.

## Ajuste de escala do mundo

Corpo usa altura física e raio por instância. O jogador usa 1,55 e 0,255. CorpoPet define as medidas do seguidor. Escalas.EscalaVertical orienta os lotes e as cenas de comparação, preservando as malhas VOX de origem e a base dos objetos.

## Fase F · Contratos planejados

Separar regras de progressão, atributos, recursos e habilidades das cenas e da geração. A simulação valida ações e concede XP. HUD e laboratório consultam esse estado. Conservar a precisão decimal centralizada do combate. Recalcular bônus a partir das escolhas persistidas.

A F.1 introduziu o formato 4 e manteve o gerador 3. Lê formatos 1–3 com XP inicial zero. Progressao deriva nível e saldo da experiência acumulada. A conquista do pet só premia a transição bem-sucedida. A morte natural registra o prazo pelo ID do posto antes de creditar XP. Terreno.Bandos mantém prazos em tempo simulado e EstadoBando grava o tempo restante. No formato 3, mortos sem prazo recebem o intervalo integral. As evoluções posteriores do save devem ler as entregas anteriores da F.

## F.2 · Atributos e save v5

Pontos valida investimentos contra o nível derivado da XP. Atributos calcula os totais a partir da classe, nível e pontos confirmados. Recalcular ao entrar, subir de nível e confirmar. A arma fornece a base, sem alterar a ficha. O projétil captura dano ao sair. O ritmo multiplica o ajuste de ataque corpo a corpo e avança o relógio local do disparo. Vida permanece quantizada em milésimos.

Formato 5 com gerador 3. Investidos contém os cinco inteiros livres gastos. Os formatos 1 a 4 começam com gastos zerados. Validar saldo e vida contra o máximo aplicável. Sem persistir prévia, valores derivados ou modificadores de equipamento.


## F.3 · Recursos e save v6

Recursos centraliza os saldos, a exaustão e os temporizadores. Tentar verifica os dois custos antes de iniciar uma ação e reverte a reserva se recusada. A física em jogo ativo avança os tempos. EstadoRecursos é um instantâneo validado contra os máximos derivados. O formato 6 preserva gerador 3 e lê v1–v5 com recursos cheios. Alterar capacidades mantém o déficit já consumido.

## F.3 · Menus

Inventario.Pilhas fornece apenas recursos e equipamento inicial possuídos. Terreno.Inventario controla a seleção e os filtros. Terreno.Atributos mantém a prévia local e a vitrine 3D. MenuAventura compartilha estilos e ícones. Trocar de aba preserva a prévia até confirmar ou fechar.

## F.4 · Habilidades

Exploracao/Habilidades.cs contém catálogo, validações, preparo e recargas por ID. Terreno.Habilidades liga Input Map, mira, validação do trajeto a partir do peito e da arma e retorno visual. Terreno.Disparo consome o preparo na soltura e reutiliza Projetil, Acertar e a recuperação normal. A simulação avança as recargas no mesmo relógio da física. Recursos.Tentar estorna uma emissão recusada. O save v6 já contém classe e experiência para reconstituir desbloqueios automáticos.

## F.5 · Execução das artes

Exploracao/Habilidades mantém definições, condições de área, custos e temporizadores. Corpo.TrechoLivre verifica o volume a cada 0,1 bloco. Terreno.Habilidades controla preparo, soltura e recuperação separados do ataque básico. Terreno.Artes executa deslocamentos, pulsos e impactos, Terreno.Disparo conduz projéteis e Terreno.Rastros anima lotes MultiMesh no relógio da física. Ataques em área verificam linha de visão por vítima e passam pelo mesmo Acertar do combate. Estados temporários não entram no save v6.

## F.5 · Gestos das habilidades

Figuras/GestoArte.cs amostra pose local por tipo, preparo, tempo desde a emissão, retorno e voo. Avatar combina a pose com a locomoção, os encaixes e a escala existente. TiroVisual só conserva o controle da corda e das flechas. Terreno.Habilidades separa a janela de comando da continuação visual. Terreno.Artes usa os mesmos intervalos da pose para os pulsos e dispara o áudio junto dos eventos. Cancelar o gesto limpa a camada e a prévia de fogo.

## F.5 · Continuidade dos combos

Combo calcula o próximo ritmo sem iniciar o ataque. TransicaoCombo amostra as poses entre o fim da janela ativa e o começo da próxima. Avatar aplica a curva ao tronco e ao cabo comum ou aos punhos alternados. Terreno.Treino controla a mistura conforme repetição e reserva. Laboratorio amostra a mesma transição pela posição na série. CorteEspada mantém a autoridade sobre contato e dano.

## F.5 · Blocos 5.6 e 5.7

Combo solicita a cadência de ciclo de PerfilCombate. Avatar.Fio seleciona o gume dianteiro do Battleaxe. CorteEspada estende o contato para dentro em até 0,95 bloco nas armas pesadas de machado, preservando o fio real para trilha e testes de obstrução. A consulta das adagas mantém a seleção do alvo mais próximo.

## F.6 · Bloco 6

PainelArtes compartilha os símbolos e as descrições de grau entre HUD, ficha e laboratório. LaboratorioProgressao.tscn cria duas reservas independentes e calcula valores a partir dos mesmos perfis do jogo. Não instancia Terreno nem lê ou grava Partida.

## Fase G

Contratos planejados para [G.1–G.6](../ROTEIRO-IA.md#blocos-da-fase-g).

- O catálogo descreve o modelo. A instância guarda identidade, nível, raridade, modificadores e efeito sorteado. Usar chaves estáveis, independentes de nome traduzido, índice visual e ordem do catálogo.
- Manter uma única origem de posse por exemplar. Mãos ocupadas em conjunto apontam para a mesma arma. Uma troca valida os destinos e o espaço antes de alterar mochila ou equipamento.
- Calcular atributos efetivos a partir da base da F, pontos investidos e peças equipadas. A prévia usa o mesmo cálculo sem alterar a partida. Persistir as fontes dos bônus para evitar reaplicação cumulativa.
- Gerar tabelas e posições de baús sem depender de cenas. Distinguir a origem de cada baú e cada derrota elegível, inclusive reaparecimentos. Gravar resultados pendentes e estado de coleta para impedir novos sorteios ao recarregar.
- Isolar empréstimos do arsenal e simulações F6 da posse real. Preservar mochila, pet, missão, habilidades, saldos e grupos do formato atual na migração.

### G.1 · Contrato v7

[Acervo](../jogo/Exploracao/Acervo.cs) resolve as chaves estáveis dos 23 modelos visuais e valida cada exemplar. O campo Itens da partida guarda ID, chave, nível de origem, raridade, bônus e localização. O ID é único dentro da partida. Cada adaga tem o próprio ID. A espada grande, o Battleaxe e o arco ocupam as duas mãos a partir da principal. Os espaços de armadura e acessórios estão reservados até G.4.

Equipado continua como resumo de compatibilidade para o combate e deve concordar com as mãos do acervo. Inventario copia os bônus ao restaurar e ao capturar. Terreno salva o que pertence à bolsa, sem ler o equipamento temporário do avatar. Na migração, o ID da partida e a mão identificam cada item inicial mesmo se o jogador sair sem salvar. Itens ausentes em v7 são erro de leitura.

Futuras melhorias devem preservar o ID do exemplar. A fabricação poderá criar um novo ID. Sorteios, aplicação de bônus e efeitos exclusivos ficam para as próximas entregas.

### G.2 · Organização da mochila

[Inventario.Equipar](../jogo/Exploracao/Inventario.Equipar.cs) prepara a troca numa cópia e valida o conjunto antes de substituir os itens. Há 28 células para equipamentos e uma faixa separada para pilhas de recursos. O item deslocado recebe primeiro a célula liberada. A segunda peça procura outra vaga. Arrastar uma peça guardada sobre outra troca suas posições. A prévia e o jogador usam o mesmo método Vestir. O equipamento persistido independe da classe no formato v8.

[Terreno.Mochila](../jogo/Terreno.Mochila.cs) usa os perfis atuais para comparar dano base e bloqueio frontal. Capacete, peitoral, luvas, calças, botas e colar reservam espaço para G.4. Os dois encaixes de anel aceitam as peças de teste.

### G.3 · Cálculo de armas

[Armas.cs](../jogo/Exploracao/Armas.cs) concentra geração de modificadores, perfil das mãos, resolução de dano e escolha de habilidades sem classe. Inventario recompõe o perfil a partir dos exemplares em cada troca ou restauração. Prever executa a mesma troca numa cópia. O bônus nunca é gravado nos atributos investidos. O efeito é derivado da categoria e raridade.

O contato corpo a corpo básico resolve o dano por alvo. Disparos fixam dano e crítico ao sair e seguem com a velocidade e o alcance originais. Habilidades ofensivas compartilham uma rolagem por emissão entre os impactos. Somente ataques básicos geram os efeitos ofensivos lendários. Ondas e disparos adicionais recebem dano já calculado e não voltam ao ponto de ativação. A guarda arcana verifica o bloqueio frontal. O HUD, a aba Habilidades e a execução consultam ClasseAtiva.

## G.4 · Equipamento modular

`Inventario.ComTraje` deriva a ficha efetiva dos pontos e exemplares vestidos. `Aparato` projeta apenas o visual. `Avatar.TrocarTraje` usa o Modelo D da aparência original para substituir as malhas nos nós existentes. Preserva ossos, pivôs, colisão e encaixes. Ocultar o capacete restaura o cabelo e as orelhas sem remover a peça da ficha.

## G.5 · Recompensas

`Exploracao/Saque.cs` mantém tabelas, sorteios, baús abertos e exemplares pendentes fora da cena. `TabelaSaque` permite reutilizar pesos por origem. `RegistrarDerrota` só sorteia após a aceitação pelo registro de XP. O nível vem do inimigo ou da região do baú.

`Terreno.Saque.cs` mantém os nós dos setores ativos e sinais de itens residentes num raio de 48 blocos. A interação revalida distância e linha livre. A mochila recebe o exemplar antes da remoção do mundo. A identidade do baú é o setor dentro da partida, com no máximo um por setor.

## G.6 · Laboratório isolado

LaboratorioProgressao.tscn abre Equipamentos, Saque e Habilidades sem carregar Terreno ou Partida. Comparacao.Medir usa os perfis de combate, Armas.Criar, Armas.Calcular e um inventário temporário com os trajes do kit. TabelaSaque.Faixa é comum à geração e à simulação. A simulação só conta categorias com um Random local, sem gerar exemplares nem avançar o contador de derrotas do mundo.

## Fase H · Contratos planejados

**Cartografia.** Compartilhar a projeção entre terreno, jogador, PINs e entradas. Converter as coordenadas horizontais da simulação em células por Escalas.BlocosPorCelula e aplicar a mesma transformação de zoom e deslocamento ao desenho e ao clique inverso. Testar orientação nos quatro quadrantes. Usar a posição real do jogador, independente da órbita da câmera. Registrar células próximas ao percurso, sem revelar pela janela de renderização, por teleporte entre dois pontos ou por consulta ao mapa completo.

**Persistência.** Separar máscara de visita, entradas descobertas e PINs por partida. Um PIN tem identidade, posição e nome. Validar limites e separar partidas que compartilham seed. A futura migração de saves deve preservar o acervo v11, sem inferir regiões visitadas a partir dos setores carregados.

**Instâncias.** Gerar sítios e grafos de salas em C# independente de cena. Separar seed, versão do gerador e identidade da entrada da identidade da tentativa. Isolar a descoberta das salas do histórico exterior. Manter o ponto de retorno seguro e conciliar estado, inventário e saque em uma mesma gravação. Uma vitória, chave ou recompensa deve ter identidade estável durante a tentativa. Reusar tabelas de saque da G e manter o laboratório independente do save real.

## H.1 · Mapa e entradas

Povoado.Ruinas.cs planeja sítios globais antes da geração dos setores. As reservas, pisos e estruturas seguem o mesmo caminho de colisão da vila. Cada uma das 16 regiões de 256 × 256 blocos admite uma entrada identificada pelo índice regional. A busca considera floresta, taiga ou selva, distância do povoado e dos outros sítios, relevo, altura, água e aproximação sem degraus acima de um bloco na faixa central.

Cartografia mantém uma máscara de 256 × 256 bits, IDs descobertos e PINs da partida. Terreno registra posições reais. MapaAventura usa textura base reaproveitada e cria a versão com névoa ao abrir. A apresentação usa Y crescente para cima, a orientação do avatar em terceira pessoa e a direção da câmera em primeira. Os controles de mapa passam por projeção e inversa comuns. TesteContinentes continua independente pelo F6.

## H.2 · Instância de ruínas

`WorldGen/Ruinas.cs` usa seed, ID de entrada e versão para montar uma árvore de salas em grade de 5 × 5, espaçadas por 24 blocos. Cada sala liga seu centro a uma anterior. A primeira ligação sobe três degraus e as demais admitem três blocos de desnível em cada direção. O planejador tenta até oito arranjos antes da planta de reserva. A validação exige três blocos de largura, cinco de altura e piso contínuo nos eixos das ligações.

`Terreno.Ruinas.cs` mantém o recorte externo em memória, suspende o fluxo de setores e troca a grade de colisão, as malhas, o ambiente da câmera e o corpo do seguidor. A instância reutiliza os controles, o avatar e a ficha do jogador. A máscara interna em `Expedicoes` é distinta da cartografia exterior. Cada entrada tem registro próprio de saque, usando o baú comum da G.5. O mapa revela a sala ao entrar e indica as saídas adjacentes.

O deslocamento acumulado em `Esquiva.cs` combina avanço linear e curva cúbica conforme a velocidade de entrada. A saída da pose acontece no último trecho do giro. O botão pressionado durante a esquiva é verificado pela física e o comando pendente é cancelado ao soltar.

### H.2 · Ornamentos

Os oito arquivos de `jogo/Assets/Ruins` usam o importador VOX da vila a 16 voxels por bloco. `Terreno.Cantaria.cs` compartilha as malhas e agrupa repetições por modelo no interior com MultiMesh. A colisão continua na grade de blocos. O arco externo acompanha a residência do setor. `Limiar.gdshader` anima a superfície do portal e `Cantaria.gdshader` aplica o acabamento à malha interna.

## H.3 · Guarnições

`Exploracao/Guarnicao.cs` especializa o agente Cascardo por papel. A planta define território e postos. O passo consulta a grade sólida, a ocupação e o piso adjacente. Em obstrução, uma busca local limitada a 360 células escolhe o próximo desvio. Perder a visão mantém a última posição por 1,6 s. A janela compartilhada de ataque inclui preparo e golpe. Apenas o jogador é alvo. `VigiaVisual` lê a simulação e fica sob a raiz da instância. A saída limpa a lista antes de restabelecer a simulação externa.

## H.4 · Mecanismos

Expedicoes cria Mecanismos para a planta atual. As grades ocupam vãos de 3 × 6 na grade de colisão após a extração da malha estática. A representação móvel fica sob a raiz interna. Abrir remove as células e oculta o modelo. Cada armadilha usa tempo da simulação. O alcance da placa é 1,85 bloco. O dano usa duas vezes o dano regional com defesa, barreira e proteção da esquiva. A morte segue o mesmo fluxo dos encontros.

## H.5 · Arena

A simulação em Exploracao/Raizes.cs compartilha o agente de combate e a grade de colisão. O personagem, a lâmina e os projéteis consultam as dimensões do agente. O ponto de contato altera o dano uma vez. A apresentação em Figuras/GuardiaoVisual.cs usa os mesmos tempos, direções e centros da simulação. Terreno.Chefe.cs mantém uma invocação por vez e libera os nós e o HUD ao terminar. A câmera usa distância adicional durante a luta sem alterar o zoom escolhido.

## H.6 · Ciclo da instância

`Expedicoes` registra a tentativa por entrada em `Visita`. A troca exige instância inativa. `Terreno.Tentativa` controla confirmação, retorno após derrota e telemetria. `Terreno.Saque` exibe uma pendência de resgate por vez. `LaboratorioRuinas` usa Ruinas, Expedicoes, Guarnicao, Comparacao e Saque em memória sem instanciar Terreno ou ler Partida.

## H.7.4 · Instância ampliada

Ruinas separa a versão espacial da topologia. A construção escreve nas grades de 32³ apenas nas seções necessárias, antes da primeira extração de malha. As trancas continuam usando Secoes.Editar depois da geração. M e o laboratório usam Ruinas.Lado. Expedicoes migra cada visita ao entrar e Terreno.Saque distingue a recompensa pelo identificador do modelo.

## I.1 · Rede continental

WorldGen/Povoado.Rede.cs amplia a planta global depois das ruínas, antes de gerar chunks. Nucleos guarda centros e portes. Estradas guarda o eixo, as cotas e as travessias. A planta usa os mesmos pisos, blocos, objetos e reservas de vegetação da vila inicial. MapaAventura grava as vias na imagem base e usa a máscara da Cartografia para exibir os ícones.

## I.2 · Arquitetura modular

Povoado.Rede distribui usos, portas, ruas e materiais. Povoado.Casa e MontarCasa combinam o casco e o mobiliário no referencial da porta. O código 112 reserva colisão sem duplicar a geometria do modelo. Os lotes usam o agrupamento por chunk existente. A silhueta distante deriva das colunas e das mesmas fileiras de cobertura. Para regenerar os oito módulos de Architecture a 16 voxels por bloco, execute python ferramentas/assentamentos.py na raiz e reimporte no Godot .NET.

## I.3 · Habitantes

Exploracao/Habitante.cs gera fichas e percursos locais a partir da planta. Terreno.Habitantes.cs mantém a rotina separada dos avatares. Materializa no máximo um por quadro em área carregada a menos de 34 blocos e libera ao ultrapassar 42 blocos ou descarregar a seção. O HUD usa o sistema de rótulos e a interação E existente. Nara mantém o fluxo dedicado da missão.

## Galeria I.3.3

Galeria.tscn usa C# [Tool] e Engine.IsEditorHint(). As alterações do Inspetor são agrupadas numa chamada adiada. A prévia usa Avatar, Aparencia, Terreno.VisualNara e Habitante.Identidade. O ramo interno sem Owner é substituído a cada atualização e não é serializado. Sem simulação, entradas, geração do continente ou acesso a partidas. [Referência Godot 4.6](https://docs.godotengine.org/en/4.6/tutorials/plugins/running_code_in_the_editor.html).

Casas e objetos podem ser avaliados depois com um lote isolado. O continente completo teria custo maior por geração e carregamento de seções e está fora destes blocos.

## I.3.1 · Moradoras

Habitante.Gerar combina o catálogo explícito de nomes e perfis com a espécie e as cores do endereço. FichaLocal.Montar aplica o penteado e a paleta ao Modelo D dos moradores. O valor padrão Original mantém a montagem anterior para Nara, jogador e demais avatares. Os penteados locais não integram o catálogo de criação do jogador.

## I.3.1.1 · Placas

Terreno.Rotulos.cs reserva o espaço do HUD, inimigos e pet antes de distribuir moradores visíveis. A prioridade considera interlocutor, proximidade da mira, missão e distância. O encaixe inclui a seta e aceita deslocamento de até 44 px para cima. Sem espaço, oculta a placa de prioridade inferior e suaviza sua reaparição. Medidas do texto são reutilizadas por nome e tamanho.

## I.3.2 · Aparência do jogador

Aparencia.Inicial define os valores de partida dos modelos. Aparencia.Montar traduz a ficha explícita para o Modelo D da prévia, do jogo e do inventário. Os detalhes do rosto e da roupa usam EstiloVisual e o cabelo usa Corte de forma independente. FichaLocal mantém o catálogo dos moradores. TrocarTraje substitui as malhas temporárias mantendo os pivôs e a ficha.

I.4 — Inventario em Exploracao/Comercio.cs administra moedas e bancas. Partida grava Economia junto com os itens. Terreno.Comercio usa a janela da mochila e o foco de interação dos moradores. A negociação transfere o exemplar por ID e só altera saldo após a transferência.

I.4.1 — Terreno.Comercio abre uma janela independente. O bloqueio de entrada é compartilhado com a mochila. SubViewports isolados desenham o morador e a peça sob demanda. Inventario.SimularEquipamento usa cópia descartável e a mesma regra de equipar do inventário.

I.5 — Companheiros é um valor da partida independente das instâncias do cenário. Brumelo compartilha o controlador terrestre entre espécies. Terreno.Brumelo gerencia um seguidor e um visitante temporário. Trocas de mundo recriam o corpo local sem reiniciar a trilha. A distância contabilizada exclui o reposicionamento.

I.6 — Inventario guarda o estado do pedido junto ao saldo. Terreno.Vila resolve o destino pela profissão. Terreno.Pets reaproveita a prévia 3D da loja e mantém um seguidor por vez. Cascardo usa memória do último avistamento, sem revelar alvos invisíveis.

## Fase J

J.1 separa os dados no arquivo de perfil. A seleção de outros mundos fica para J.2. A partida interna continua v18 com gerador 7.

- Personagem — identidade, aparência, classe, experiência, atributos, habilidades, mochila, equipamentos, saldo e vínculos dos pets.
- Mundo — identidade, semente e versão do gerador. A geração continua independente das cenas.
- Par personagem e mundo — posição, mapa, PINs, estoques, baús, ruínas e missões. Uma recompensa local atualiza o registro de entrega e o saldo do personagem na mesma operação recuperável.
- Catálogo — referências aos perfis e à última partida válida. O modo desenvolvedor usará armazenamento separado.

Migrar o legado uma vez, preservando o original até validar a leitura. Definir a versão do novo formato na implementação.

Inicio reconstrói a lista em user://perfis pelo GUID de cada arquivo e ordena pela última abertura ou gravação. O envelope VersaoPerfil 1 agrupa Personagem e Local. Perfis recompõe a partida antes das validações existentes. Moedas acompanham o personagem e bancas ficam em Local. A seleção de um perfil fornece a partida validada a Terreno. Criacao reaproveita o editor existente e inicia Terreno como raiz de cena na jornada. O laboratório F6 mantém seu fluxo próprio.

J.2 — Inicio.Mundos monta o catálogo a partir dos perfis legíveis e das cópias recuperáveis. MundoSalvo identifica uma instância por GUID e registra seed e gerador. O envelope v2 guarda o identificador atual e os demais ProgressoLocal em Viagens. A partida ativa conserva o formato v18. Cada gravação inclui o conjunto do perfil na mesma substituição atômica. O custo de leitura e o tamanho do arquivo crescem com o número de mundos visitados.

J.3 — Inicio abre a jornada com UsaPerfil ou o treino com Desenvolvedor em depuração. A criação consulta Inventario.Iniciar e Habilidade.Buscar para a prévia. combateAtivo permite que golpes, projéteis, efeitos e encontros independam da presença do boneco. A jornada usa AjusteGolpe.Padrao e mantém a classe escolhida. O treino conserva o Aventureiro versátil e o painel de ajustes.
