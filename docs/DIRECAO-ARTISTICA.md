# Cubetuzas · Direção artística do personagem

Estudos da [fase B.1](etapas/B.1.md) · 19/12/2026

## Intenção inicial de 11a

O personagem deve parecer atento mesmo em repouso. De frente, o olhar aberto e uma boca relaxada sugerem curiosidade. De costas, uma mecha deslocada para um lado, o recorte da nuca e uma gola turquesa clara identificam a figura na floresta. De perfil, a testa, a ponta do nariz e a ponta do pé indicam para onde ela olha e anda.

Do Veloren, o projeto aproveita os princípios de proporção cartunesca, volumes modulares e cor por material descritos no [roteiro](../ROTEIRO-IA.md). O desenho parte das peças originais do Cubetuzas. A combinação de cabelo ameixa, gola em degraus e fecho dourado será a assinatura da figura-base.

## O que as referências mostram

As imagens abaixo são registros da figura atual, anteriores ao refinamento. O ponto de comparação é a primeira paleta, com franja e sem barba.

| Referência examinada | Preservar | Refinar |
|---|---|---|
| [Frente e perfil com régua, primeiro par superior](../jogo/testes/etapa-6b/paleta-1.png) | Cabeça grande, orelhas salientes, mangas curtas e vão entre as pernas. | A cabeça encontra os ombros quase sem transição. Abrir espaço para a gola e marcar a cintura. De perfil, projetar a ponta do pé à frente da perna. |
| [Rosto de frente](../jogo/testes/etapa-6a/base-frente.png) e [perfil](../jogo/testes/etapa-6a/base-perfil.png) | Íris clara, brilho, nariz em relevo e orelha com interior sombreado. | Os dois cantos baixos da boca sugerem preocupação. Relaxar a linha e deixar mais espaço entre sobrancelha e franja. |
| [Ciclo de caminhada](../jogo/testes/etapa-7/ciclo.png) | Balanço alternado dos braços e abertura visível da passada. | Nos passos mais largos, a calça afina até formar diagonais estreitas. Verificar o encaixe no quadril em 11b e revisar a deformação em 11d. |
| [Floresta](../jogo/testes/etapa-11/retorno.png) e [margem](../jogo/testes/etapa-11/margem.png), semente 42 | O cabelo escuro se destaca nos dois cenários. O cinto separa túnica e calça. | A massa de cabelo domina a vista traseira. Abrir a nuca ao centro e deixar uma faixa clara na gola, especialmente onde o turquesa se aproxima da cor da água. |

## Estudos de proporção em 11a.1

A cabeça da figura atual ocupa 14 dos 25 voxels de altura (56%). O primeiro estudo de 11a propunha 13 voxels de altura e até 18 de largura com cabelo e orelhas. A revisão testa reduções mais perceptíveis na altura e na largura. Todos os modelos usam 25 voxels da sola ao topo do cabelo, cerca de 2,27 blocos, e ombros com largura de referência de 18 voxels.

| Modelo | Altura da cabeça | Fração da altura total | Largura máxima da cabeça | Tronco e gola | Pernas | Pés |
|---|---:|---:|---:|---:|---:|---:|
| A | 12 | 48% | 15 | 6 | 5 | 2 |
| B | 11 | 44% | 14 | 7 | 5 | 2 |
| C | 10 | 40% | 13 | 7 | 6 | 2 |

As dimensões são em voxels. A largura inclui cabelo e orelhas. As alturas são faixas visíveis da silhueta, com encaixes permitidos entre as peças. As larguras de A e C são valores iniciais para o estudo. Em B, testar profundidade de 11 a 12 voxels e usar as vistas laterais para dimensionar a nuca dos três. B é a hipótese inicial, sujeita à comparação.

Na prancha, repetir a franja, a roupa e a primeira paleta sem barba. Fixar a pose, a escala e o enquadramento em cada vista. Usar a figura atual como referência de frente, perfil, costas e na perspectiva da exploração. Conferir se os ombros emolduram a cabeça, se a gola aparece sob o cabelo, se o rosto mantém a expressão e se mãos e pés são legíveis. Usar a prancha como referência para 11a.2.

### Resultado visual de 11a.1

[Prancha comparativa](../jogo/testes/etapa-11a.1/comparacao.png) em ordem de frente, perfil, costas e exploração. O [estudo isolado](../jogo/testes/etapa-11a.1/estudo.gd) redimensiona as malhas em memória no Godot. As profundidades da cabeça são 17, 13, 12 e 11 voxels equivalentes, respectivamente para a figura atual, A, B e C. A escala por peça alonga alguns voxels e serve para avaliar a silhueta.

Em A, o rosto ocupa mais espaço e a nuca ainda cobre parte dos ombros na exploração. Em B, a gola clara e os ombros aparecem dos dois lados, com olhos e boca bem separados. Em C, as pernas ganham presença e os ombros sobem até a linha do queixo. As mãos e os pés permanecem visíveis nas três propostas.

## 11a.2 — Modelo D com mãos flutuantes

A proposta combina a altura de cabeça de A com um perfil mais curto, ombros compactos e mãos independentes. O objetivo é deixar o olhar em destaque de frente e tornar a gola e os punhos visíveis na exploração. Usar as referências enviadas pelo autor para estudar a silhueta e desenhar peças originais do Cubetuzas.

### Medidas iniciais da prévia

| Região | Proposta em voxels | Leitura desejada |
|---|---|---|
| Cabeça com cabelo | 14 de largura, 12 de altura e 12 de profundidade | 48% da altura total. Base encaixada diretamente na gola, nuca curta e orelhas pequenas. |
| Tronco | 6 de altura, 16 de largura entre as extremidades dos ombros | Túnica levemente trapezoidal, mangas curtas ou pequenas ombreiras. Cinto em relevo e fivela central. |
| Pernas | 4 de altura | Duas pernas robustas com vão central. |
| Botas | 3 de altura | Sola, ponta e acabamento superior distinguíveis de perfil. |
| Mãos | 3 × 3 × 3 cada | Punhos junto à cintura, com polegar sugerido e um vão de 1 a 2 voxels até a manga em repouso. |

A figura mede 25 voxels da sola ao topo, cerca de 2,27 blocos. Medir a largura dos ombros excluindo os punhos. A manga termina no ombro e o espaço até a mão fica livre. O centro de cada punho orientará a empunhadura futura. Durante o movimento, o vão pode variar conforme a trajetória da mão.

### Rosto, cabelo e paleta

Usar olhos verticais de 3 × 4 voxels com íris em dois tons, um brilho branco por olho e sobrancelhas independentes. Testar bochechas levemente rosadas, nariz discreto ou ausente e expressão neutra sem boca desenhada. A figura-base usa o rosto descoberto, sem barba. Construir o cabelo com base justa ao crânio, volume superior, franja assimétrica, mechas laterais e acabamento curto na nuca.

| Região | Cores propostas |
|---|---|
| Cabelo, da sombra à luz | #48264F · #764582 · #9B66A5 |
| Pele e íris | #FFB57D · #23C6CC |
| Túnica e acabamento | #168F94 · #38BDB6 |
| Cinto e fivela | #68432D · #E9B640 |
| Calça e botas | #303950 · #75462E |

### Comparação e escolha

Criar uma prévia independente no Godot com volumes redesenhados em voxels cúbicos. Apresentar quatro pares da figura atual e D, à mesma escala, com pose e iluminação equivalentes. Usar a régua de 6b e a semente 42 para a exploração.

- **Frente** — conferir a largura relativa da cabeça e dos ombros, o olhar, a fivela e os dois vãos entre mangas e punhos.
- **Perfil** — avaliar profundidade do cabelo, posição da mão em relação ao cinto e apoio das botas.
- **Costas** — conferir se a nuca deixa a gola visível e se os punhos se distinguem da túnica.
- **Exploração** — observar a silhueta à distância normal da câmera, com as mãos vazias, na floresta e na margem.

O autor escolheu o Modelo D para 11b pela silhueta compacta e pelas mãos flutuantes. As etapas 11b a 11e seguem os [critérios da ficha B.1](etapas/B.1.md). Em 11e, usar marcadores de encaixe para preparar os equipamentos. Na [fase D](etapas/D.md), os seis modelos editáveis de 18a usam as proporções do Modelo D. A interface de 18b permite combinar qualquer visual com qualquer classe de 18c.

### Prévia 11a.2 revisada

[Aventureiro](../jogo/testes/etapa-11a.2/aventureiro.png) e [comparação](../jogo/testes/etapa-11a.2/comparacao.png). A segunda versão usa duas unidades de desenho por voxel de figura, franja irregular, mãos inclinadas, mochila e espada de demonstração. As mangas se aproximam das mãos na câmera traseira. Escolha registrada em 11b.

Abra [EstudoD.tscn](../jogo/testes/etapa-11a.2/EstudoD.tscn) e use F6. Ajuste os valores do nó raiz no Inspetor antes de executar. Setas laterais giram, E alterna a espada e M alterna a mochila. Em [ModeloD.cs](../jogo/Figuras/ModeloD.cs), Pintar recebe X, Y, Z, largura, profundidade, altura, cor e corte opcional dos cantos. Para reproduzir a comparação com o ambiente de PROJETO.md, execute em jogo.

```powershell
& $godot --resolution 900x600 --log-file "$PWD/testes/etapa-11a.2/estudo.log" --quit-after 300 res://testes/etapa-11a.2/EstudoD.tscn -- --capturar
```

### Revisão do cabelo de 11a.2

[Topo e nuca](../jogo/testes/etapa-11a.2/cabelo.png). A função Mecha desenha curvas com pontas afiladas, risca lateral e diferentes comprimentos na nuca. A prévia passou a ser a cena principal durante o estudo. Desde 11b, F5 abre Terreno com D e F6 abre a prévia na cena EstudoD. [Teste de inicialização](../jogo/testes/etapa-11a.2/play.log).

### Resultado de 11c

[Frente, perfil e costas](../jogo/testes/etapa-11c/regua.png). Olhos de 3 × 4 voxels, reflexos brancos e sobrancelhas tingidas pelo cabelo. A franja desce entre as sobrancelhas. O contorno das orelhas acompanha a pele. A nuca sobe no centro e revela a gola turquesa acima da mochila. A crista é uma alternativa do estúdio.

### Resultado de 11d

No [ciclo](../jogo/testes/etapa-11d/ciclo.png), o punho avança com a perna oposta e sobe nas extremidades do arco. A calça mantém a cintura ligada às botas, ainda com diagonais estreitas na abertura máxima. Na [parada](../jogo/testes/etapa-11d/parada.png), as mãos retomam a respiração. O [painel de poses](../jogo/testes/etapa-11d/degraus-salto.png) mostra acima o instante anterior ao primeiro degrau e as três subidas. Abaixo, os punhos recuam na impulsão, avançam na subida, abrem na queda e baixam no pouso.

### 11d.1 — Referência restaurada

A [régua da 11b](../jogo/testes/etapa-11b/regua.png) orienta o rosto e a silhueta. Recuperar os olhos de 3 × 3 voxels de figura (6 × 6 células), a posição das sobrancelhas e as pontas irregulares da franja. Esta medida substitui a de 3 × 4 para o rosto padrão a partir da correção. Manter os brilhos livres, a nuca aberta, a gola turquesa e as orelhas sombreadas da [11c](../jogo/testes/etapa-11c/regua.png). Preservar os pivôs e os arcos das [mãos da 11d](../jogo/testes/etapa-11d/ciclo.png).

A [régua corrigida](../jogo/testes/etapa-11d.1/regua.png) recupera a expressão e a franja. A coloração das sobrancelhas e das bochechas continua ligada às paletas. O perfil mantém o interior sombreado da orelha e as costas conservam a nuca aberta. Compare a margem [antes](../jogo/testes/etapa-11d.1/antes/lago-frente.png) e [depois](../jogo/testes/etapa-11d.1/lago-frente.png). A projeção varia com a posição da câmera. Não houve alteração de escala ou câmera.

### 11e — Controle anterior aos refinamentos

Manter o [Modelo D da régua](../jogo/testes/etapa-11e/regua.png) com 25 voxels de altura, cabeça de 14 × 12 × 12, franja roxa assimétrica, olhos turquesa de 3 × 3, sem barba, túnica turquesa, botas, mochila e punhos flutuantes livres. Conferir a [floresta](../jogo/testes/etapa-11e/exploracao.png) e a [margem](../jogo/testes/etapa-11e/lago-frente.png) na semente 42. O [painel de encaixes](../jogo/testes/etapa-11e/encaixes.png) usa laranja na mão direita, ciano na esquerda e verde nas costas. Essas marcas são exclusivas do teste.

### 11e.1 — Silhueta facial

Comparar o [controle da 11e](../jogo/testes/etapa-11e/regua.png) com a [proposta de frente, perfil e costas](../jogo/testes/etapa-11e.1/regua.png). As referências enviadas mostram as orelhas entre as costeletas e a nuca, com pele aparente abaixo delas. Recuamos as mechas junto às bochechas e encurtamos a nuca. A franja cruza uma sobrancelha e sobe na diagonal, deixando a outra visível. Uma mecha curta quebra o contorno superior. A boca é uma linha de quatro células por uma, tingida pela pele.

O crânio e os olhos continuam nas posições da 11e. A largura máxima inclui as orelhas. Avaliar a distribuição do cabelo na [floresta](../jogo/testes/etapa-11e.1/exploracao-frente.png) e na [margem](../jogo/testes/etapa-11e.1/lago-frente.png) antes de decidir sobre outro ajuste.

### 11e.2 — Escultura manual

Usar a silhueta das referências enviadas como guia. Manter duas células por voxel de figura. Organizar o cabelo em degraus legíveis, com topo abaulado, franja em diagonal, espaço sobre a orelha e camadas concêntricas atrás. Preservar a expressão da 11e.1 e avaliar o resultado com a câmera atual.

### 11e.3 — Equilíbrio da silhueta

Comparar uma mudança de cada vez com a 11e.2. Hipóteses iniciais incluem estreitar o cabelo em 8 a 12% e o crânio em 4 a 6%, elevar o topo em um voxel visual e ampliar os ombros em 5 a 8%. Avaliar orelhas e punhos com menos chanfro. Registrar o efeito real da grade nas medidas. As faixas são experimentais. Avaliar distância e campo de visão somente depois de escolher a silhueta.

[Estudo com oito figuras](../jogo/testes/etapa-11e.3/variantes.png), da esquerda para a direita. Acima aparecem o controle, o cabelo mais estreito, o crânio menor e o topo elevado. Abaixo aparecem as mangas mais largas, as orelhas realçadas, os punhos sem chanfro e a combinação proposta.

Comparar a [11e.2](../jogo/testes/etapa-11e.2/regua.png) com a [11e.3](../jogo/testes/etapa-11e.3/regua.png). O cabelo passa de 26 para 24 células de largura e as mangas ganham uma célula externa de cada lado. A borda das orelhas avança meia unidade de figura e os punhos mantêm o polegar e o recorte de cor. O crânio de 20 células deixava pouca margem para os olhos. O topo alto levava a figura a 26 voxels. A proposta mantém o crânio de 22 células, a altura de 25 voxels e a câmera de exploração original. O autor aprovou a 11e.3 como referência visual para a fase C.

## 18a — Variações visuais

Vareli mantém a referência do Modelo D. Silvane tem queixo estreito, pescoço discreto, pernas alongadas e orelhas afiladas acima do crânio. Brumor tem crânio largo e baixo, mandíbula maior e pernas curtas. O corpo robusto amplia o tronco e a distância entre os ombros. Os dois corpos mantêm os punhos flutuantes.

[Seis propostas](../jogo/testes/etapa-18a/modelos.png) em ordem de leitura. Aventureiro e Ladino usam Vareli, Patrulheiro e Mago usam Silvane, Guerreiro e Paladino usam Brumor. Essas associações são valores iniciais editáveis. As roupas não atribuem classe ou equipamento.

## 18b.1 — Silvane

A cabeça repousa uma célula acima do tronco. O pescoço de dez células de largura recebe sombra derivada da pele. A gola sobe nas laterais e atrás. O cabelo longo afunila na nuca para evitar uma faixa sob o queixo. Preservar o contorno facial e as orelhas. Em 18b.2 e 18b.3, manter as mãos flutuantes e a estabilidade da cabeça durante o movimento.

## 18b.2 — Caminhada

Conferir o contato do calcanhar, o apoio da planta e a saída pela ponta. Nas passagens de 25% e 75%, a bota livre fica elevada atrás da perna de apoio. Ombros e mãos flutuantes acompanham a perna oposta. A referência comparativa é o Patrulheiro de perfil em Laboratorio.tscn.

## 18b.3 — Corrida

Na vista lateral do laboratório, observar a inclinação do peito, os braços em oposição às pernas e o intervalo com as duas botas fora do chão. Personagens de pernas curtas usam ciclos menores e mais frequentes para acompanhar a mesma velocidade. O modo Transições permite conferir a aceleração e o retorno ao repouso.

## Ambiente · proposta para a [fase D.1](etapas/D.1.md)

Usar o Modelo D como referência de proporção. Na 24a, comparar 8 e 16 voxels por aresta de um bloco para móveis e partir de 8 para vegetação pequena e 16 para decoração. Manter um bloco como unidade do terreno e das paredes. Escolher a menor resolução que preserve a silhueta na câmera de exploração.

- **Cama** com pés, estrutura de madeira, cabeceira, colchão, travesseiro e cobertor de cor legível. Preservar o espaço de três blocos de comprimento e a passagem ao lado.
- **Arbusto** com galhos, folhagem irregular em poucos tons e frutas contrastantes. Remover só os frutos após a coleta.
- **Povoado** com materiais coerentes entre fachadas, móveis e detalhes. Manter a identificação da casa de Nara pelo telhado azul.

## 24a — Escala do ambiente

[Conjunto](../jogo/testes/etapa-24a/conjunto.png) · [Frente](../jogo/testes/etapa-24a/frente.png) · [Perfil](../jogo/testes/etapa-24a/perfil.png) · [Distância de jogo](../jogo/testes/etapa-24a/distancia.png)

O Modelo D de referência tem 25 unidades a 1/11 de bloco, cerca de 2,27 blocos. Usar o mesmo chão e a mesma escala para os três elementos. A distância de observação é 4,6 blocos, alvo a 1,25 e campo vertical de 75°. O cenário isolado permite comparar formas sem alterar o F5.

| Estudo | Grade local X × Y × Z | Voxels por bloco | Largura × profundidade × altura em blocos |
|---|---|---:|---|
| Cama simples | 16 × 24 × 10 | 8 | 2 × 3 × 1,25 |
| Cama bordada | 32 × 48 × 20 | 16 | 2 × 3 × 1,25 |
| Arbusto, nos dois estados | 16 × 14 × 13 | 8 | 2 × 1,75 × 1,625 |

### Paleta de referência

Cores sRGB antes da iluminação por face e da oclusão. Conservar áreas grandes de cor lisa e concentrar contraste nas partes interativas.

| Material | Cores do escuro ao claro |
|---|---|
| Madeira | `#653D31` `#995739` `#C07A46` `#E3A45A` |
| Lençol e travesseiro | `#DBC3AA` `#FFF0CB` |
| Colcha e bordado | `#13727B` `#22A5A2` `#5AD1BB` · `#F5B449` `#FFD779` |
| Folhas | `#215644` `#287349` `#489B51` `#76BD53` `#ABD85C` |
| Frutas | `#B8314A` `#F75449` `#FF9670` |

### Encaixe e circulação propostos para a produção

- Coordenadas locais em blocos. +X aponta à direita, +Y vai dos pés à cabeceira e +Z sobe. Na vista frontal olha-se para +Y. A conversão para Godot é (X, Z, −Y). Girar em quartos de volta pelo eixo vertical.
- Pivô no centro da base, no piso. Em coordenadas de borda de célula, usar (8, 12, 0) ou (16, 24, 0) na cama e (8, 7, 0) no arbusto. Ancorar a cama na divisa entre os dois blocos da fileira intermediária e o arbusto no centro da raiz.
- Cama com colisão proposta de 2 × 3 × 1 blocos. Na menor casa (5 × 6 internos), ampliar para dentro a partir da parede. As duas colunas junto à parede ficam ocupadas e sobram três junto à cama, com o eixo central livre. Estimativa pela planta da 24, a validar no mundo na 24f. Reservar 1,25 de altura visual e deixar uma lateral longa com pelo menos 1 bloco livre. A largura física de 0,68 do jogador deixa 0,32 de folga total em linha reta. Preferir 1,5 para circulação com o pet.
- Arbusto com núcleo proposto de 1 × 1 × 1,5 e seleção abrangendo a copa inteira. Reservar o volume visual fora de caminhos. Conferir a compatibilidade com os blocos laterais 72 e a fonte 73 antes de alterar colisões na 24f. A fruta compartilha o pivô da planta. Removê-la mantém a chave de coleta e o apoio.
- Nomear por tipo, material ou espécie e variante de dois dígitos, por exemplo `Bed_Wood_01.vox` e `Bush_Berry_01.vox`. Usar `Fruit` para o grupo removível. Manter o identificador da variante ao trocar de estado. São convenções para a produção futura.

### Recomendação da 24a para avaliação do autor

A [comparação das larguras](../jogo/testes/etapa-24a/largura.png) apresenta a revisão de 1 para 2 blocos com dois travesseiros e o bordado centralizado. Na [comparação das camas](../jogo/testes/etapa-24a/camas.png), preferir 16 voxels por bloco para o móvel principal. O relevo do travesseiro, a barra e o losango dourado continuam visíveis na vista de exploração. A versão de 8 mantém a leitura geral e custa menos faces. Para o [arbusto](../jogo/testes/etapa-24a/coleta.png), manter 8. O vermelho destaca os cachos contra a folhagem em degraus, e retirar as frutas preserva a forma da planta. O autor aprovou a 24a com a cama de 2 × 3 blocos.

## 24c · Mobília

Dois conjuntos de quatro volumes originais a 16 voxels por bloco. O acabamento 01 usa madeira cor de mel e tecido turquesa. O 02 usa madeira escura e tecido vermelho. As cores de destaque douradas, os pés com base escura e o bordado em losango unem as peças. A estante alterna cores, ordem e altura dos livros. Os links mostram as peças ao lado do Modelo D.

| Peça | Grade XYZ | Tamanho em blocos, largura × profundidade × altura | Acabamentos |
|---|---|---|---|
| Cama | 32 × 48 × 20 | 2 × 3 × 1,25 | [01](../jogo/testes/etapa-24c/Bed_Wood_01.png) · [02](../jogo/testes/etapa-24c/Bed_Wood_02.png) |
| Cadeira | 16 × 16 × 28 | 1 × 1 × 1,75 | [01](../jogo/testes/etapa-24c/Chair_Wood_01.png) · [02](../jogo/testes/etapa-24c/Chair_Wood_02.png) |
| Mesa | 36 × 22 × 19 | 2,25 × 1,375 × 1,1875 | [01](../jogo/testes/etapa-24c/Table_Wood_01.png) · [02](../jogo/testes/etapa-24c/Table_Wood_02.png) |
| Estante | 32 × 14 × 40 | 2 × 0,875 × 2,5 | [01](../jogo/testes/etapa-24c/Bookshelf_Wood_01.png) · [02](../jogo/testes/etapa-24c/Bookshelf_Wood_02.png) |

Pivô central no piso. A caixa da cama tem 1 bloco de altura e a cabeceira sobe mais 0,25. Nas outras três peças a caixa acompanha os limites ocupados. Reservar 3 × 2 blocos para a mesa em grade inteira. O assento chega a 13/16 e o tampo de madeira a 18/16 de bloco. A passagem da casa menor foi testada com a cama ampliada e a mobília fixa da planta anterior. A distribuição da coleção completa pertence à 24f.

## 24d · Natureza

Modelos originais em [Assets/Nature](../jogo/Assets/Nature/) a 8 voxels por bloco. Cada par usa o mesmo pivô no centro da base. A vegetação conserva a silhueta em degraus. A variação 01 usa verdes mais quentes e a 02 usa verdes azulados.

| Família | Variante 01 | Variante 02 | Leitura |
|---|---|---|---|
| Arbusto | [Frutas vermelhas](../jogo/testes/etapa-24d/Bush_Berry_01.png) | [Frutas alaranjadas](../jogo/testes/etapa-24d/Bush_Berry_02.png) | Copa de 2 × 1,75 × 1,625 blocos. Ao colher, só os frutos somem. |
| Erva | [Broto lima](../jogo/testes/etapa-24d/Herb_Sprig_01.png) | [Broto turquesa](../jogo/testes/etapa-24d/Herb_Sprig_02.png) | Três hastes com pontas claras. Depois da coleta fica a base folhosa. |
| Flores | [Marfim](../jogo/testes/etapa-24d/Flower_Meadow_01.png) | [Lilás](../jogo/testes/etapa-24d/Flower_Meadow_02.png) | Pétalas em cruz e miolos dourados. |
| Cogumelos | [Vermelhos](../jogo/testes/etapa-24d/Mushroom_Grove_01.png) | [Violetas](../jogo/testes/etapa-24d/Mushroom_Grove_02.png) | Pares de alturas diferentes com pintas claras. |
| Pedras | [Com musgo](../jogo/testes/etapa-24d/Rock_Field_01.png) | [Cinza](../jogo/testes/etapa-24d/Rock_Field_02.png) | Maciços escalonados com bases escuras. |

## D.2 · direção visual escolhida

Na [24h](etapas/D.2.md), o autor escolheu **B · Vibrante**. Buscar luz dourada nas áreas claras, tons azulados nos planos escuros e contraste suficiente para destacar frutos, roupa e caminhos. Manter o recorte voxel, o rosto do Modelo D, o telhado azul e os cachos visíveis a quatro blocos. Reservar brilho para superfícies luminosas. Usar céu e névoa para separar planos distantes. Na [prancha](../jogo/testes/etapa-24h/comparacao.png), a coluna A reproduz a 24g, B mostra a proposta escolhida e C suaviza o contraste. A grama iluminada de B tende ao amarelo. Usar o tom de pele e o verde da coluna C como controle ao avaliar excessos. O estudo simula a separação entre luz e sombra pelas cores da imagem. Na 24i, o F5 passou a abrir em B com sombras solares.

## 24e · Kit de fachada

Os [14 volumes editáveis](../jogo/Assets/Architecture/) usam 16 voxels por bloco. Cada família tem variantes 01 e 02. Madeira quente, ferragens escuras, tons de mel e detalhes turquesa ligam o kit à mobília. A cobertura azul distingue a referência da casa de Nara. Os dois acabamentos compartilham medidas.

| Família | Grade XYZ | Variações e encaixe |
|---|---|---|
| Door_Oak | 24 × 6 × 62 | Uma folha de 1,5 bloco, losango ou cruz. Duas folhas abertas flanqueiam a entrada. |
| Window_Oak | 16 × 8 × 32 | Caixilho aberto ou floreira. Ocupa a janela de 1 × 2 a um bloco do piso. |
| Roof_Tile | 16 × 32 × 22 | Telha terracota ou azul. Avança um bloco e sobe um a cada módulo, com dois blocos de profundidade. |
| Roof_Ridge | 16 × 32 × 9 | Cumeeira central nas mesmas cores. |
| Fence_Oak | 32 × 6 × 22 | Cerca com diagonal ou ripas verticais. |
| Sign_Road | 28 × 7 × 32 | Seta dourada ou símbolo de casa. |
| Lantern_Amber | 12 × 12 × 22 | Lanterna com cantos de ferro ou grade cruzada. |

Comparar [7 blocos](../jogo/testes/etapa-24e/fachada-7.png), [9 blocos](../jogo/testes/etapa-24e/fachada-9.png) e [11 blocos](../jogo/testes/etapa-24e/fachada-11.png). A iluminação é local ao estudo.

## 24i · Sol e sombras

O sol quente destaca superfícies expostas enquanto a luz azulada preserva detalhe sob árvores, nas fachadas e no rosto. No [estudo de alcance](../jogo/testes/etapa-24i/comparacao.png), todas as colunas usam a direção B. A primeira desliga a projeção solar, a segunda usa 24 blocos e a terceira usa 48. A sombra deve partir da base das botas e dos objetos ao sol. Dentro de casa, conferir os pés dos móveis, a cor da roupa e a leitura das paredes sob luz ambiente. O teto bloqueia a incidência direta. As luminárias locais continuam com a iluminação da 24f. Na 24j, o contato complementa a iluminação desses móveis.

## 24j · Oclusão e apoio

Abrir os meios-tons nas quinas para distinguir os degraus do terreno e os espaços entre as folhas sob o sol da 24i. Usar um escurecimento curto e difuso sob botas, pés de móveis, pedras e plantas. Preservar as cores iluminadas, a leitura dos frutos e os contornos contra o céu. Comparar [cadeira sem contato](../jogo/testes/etapa-24j/quarto-A.png) e [com contato](../jogo/testes/etapa-24j/quarto-B.png).

## 24k · Movimento ambiente

Na direção B, manter o fundo visível na margem e reflexos curtos sobre o azul-turquesa. O vento atravessa as copas na mesma direção que flores, ervas e arbustos. A base deve permanecer sobre a sombra de contato e a fruta deve continuar fácil de mirar.

## 24l · Céu e profundidade

Céu azul com horizonte claro e nuvens estáticas em degraus, com base azulada. A névoa começa após 18 blocos e aproxima os tons do relevo distante da cor do horizonte. A paisagem simplificada mantém as cores dos biomas. Comparar o [mirante a 96 blocos](../jogo/testes/etapa-24l/mirante96.png) com [192 blocos](../jogo/testes/etapa-24l/mirante192.png).

## 24l.1 · Silhuetas à distância

Preservar a copa inteira no intervalo em que aparecia o pontilhado. Na paisagem distante, usar camadas afuniladas nos pinheiros, copas largas nos carvalhos e galhos expostos nas árvores secas. Reforçar os patamares do relevo com variação tonal. As formas simplificadas preservam a leitura geral da floresta e podem mudar de contorno na troca de seção.

## 24m · Cor e brilho

Na direção Vibrante, reduzir o ganho de saturação nos vermelhos e nas cores próximas do limite de exposição. Manter sombras azuladas com detalhe nas folhas e calor moderado nos meios-tons. O brilho acompanha reflexos e lanternas com alcance curto. Preservar o contraste da interface e reduzir a intensidade do tratamento durante a imersão.

## 24n · Contornos

Manter legíveis as mechas, os degraus da folhagem e os recortes das telhas durante giros de câmera. MSAA atua nas bordas geométricas. Conferir [telhado sem AA](../jogo/testes/etapa-24n/telhado0.png) e [com 2×](../jogo/testes/etapa-24n/telhado1.png).

## 24o · Continuidade a distância

As capturas do autor mostram telhados sem paredes e mudança abrupta de cor na água. Para uma revisão, observar a vila a 84 blocos e a aproximação pela margem. Conferir a sustentação dos telhados, a continuidade das fachadas e a transição da água em ângulos rasantes, inclusive no Ultra. Pendências registradas na [ficha D.2](etapas/D.2.md#24o--validação).

## Referências para D.3 e D.4

Na [D.3](etapas/D.3.md), preservar a leitura da casa de telhado azul entre as demais construções e o encontro da fachada com o solo. Manter a mesma identidade da água em ângulos rasantes. Variações por profundidade e iluminação são desejáveis. Uma linha reta de mudança de cor na fronteira de um chunk é uma falha.

Na [D.4](etapas/D.4.md), comparar contato e passagem de perfil e por trás. Conferir o apoio das botas, a oposição das mãos e a estabilidade da mochila, sem alongar as pernas para ganhar velocidade. Em E, o alcance percebido deve acompanhar a trajetória da lâmina.

## 24p e 24q · Referência visual

A [vista lateral](../jogo/testes/etapa-24pq/lado.png) mostra as fachadas com vigas e vãos livres. Conferir a [costa antes](../jogo/testes/etapa-24pq/agua2-a.png) e [depois](../jogo/testes/etapa-24pq/agua2-b.png) da troca de seção. Os reflexos variam com o ângulo de observação e a transparência diminui gradualmente.

## E.7 · HUD

[Espécime tipográfico](arte/cedro-pixel.png). Cedro Pixel usa uma grade de sete linhas nas maiúsculas, acentos em português e algarismos tabulares. O manifesto pt-BR do Veloren associa Alkhemikal e HaxrCorp a papéis tipográficos, com escala por idioma. O código de barras e rótulos sobre personagens usa a segunda fonte. Aetherwild utiliza desenho próprio, sem importar esses arquivos. HUD transparente aprovado com contorno escuro nos textos e ícones. Coração vermelho e raio amarelo diferenciam os indicadores sem depender da cor do preenchimento.

## E.7 · Bloco 10

Menus com Cedro Pixel, títulos âmbar, textos marfim e verde para seleção e ação principal. Painéis em carvão e cantos pixelados. O HUD de exploração continua transparente.

## Porte D aprovado

Corpo a 75%, mãos a 80% e armas a 100% da referência A. A cabeça recebe adicionalmente o fator linear ∛0,5 em cada eixo em relação a B. Preservar as diferenças entre espécies. Usar EscalaMundo.tscn para comparar com NPC, pet, inimigo e móveis.

## Ajuste de escala do mundo

Brumelo a 75% em todos os eixos. Cadeira e mesa a 75% da altura, cama e estante a 80%. Largura e profundidade preservadas.

## Fase F · Interface planejada

Manter Cedro Pixel, HUD transparente, vida vermelha e stamina verde. Integrar mana azul, nível e XP com hierarquia discreta. Usar ícones originais e indicar recarga e indisponibilidade também por forma ou texto. Conferir que efeitos de evolução e habilidades preservam a leitura dos ataques, do personagem compacto e dos nomes no mundo.

## F.1 · Experiência

Faixa âmbar abaixo da stamina com nível e progresso. No teto, preencher a barra e indicar XP máximo. Ganhos sobem e desaparecem. A evolução ganha destaque e um efeito sonoro curto. Exibir nível junto ao nome dos inimigos naturais, preservando a barra individual de vida.

## F.2 · Ficha de atributos

A ficha ao lado do inventário usa o tema Cedro. Destacar pontos livres e incrementos em prévia, separar a confirmação da gravação e identificar mana e stamina como capacidades. O HUD de exploração continua compacto.


## F.3 · HUD de recursos

Centro inferior com vida em vermelho profundo, mana azul logo abaixo e filetes de bronze, sem ícones. Três espaços visuais à direita e barra fina de XP em ouro escuro com dez divisões na base. Stamina em semicírculo à direita do personagem, verde ou âmbar na exaustão, oculto quando cheio. Em primeira pessoa usar a lateral da mira. Mochila (I) e personagem (C) usam painéis grafite com cantos em bronze, ícones em pixel art e destaque da seleção. Preservar os espaços vazios da grade e separar os oito bônus em caixas.

## Fase G

Planejamento visual para o [inventário](etapas/G.2.md) e as [armaduras](etapas/G.4.md). Usar a identidade Cedro com figura 3D central, dez espaços ao redor, grade de itens e comparação com sinais e cores. Exibir também o nome da raridade. Repetir a cor da raridade nos feixes discretos de recompensa.

| Família | Leitura visual e afinidade sugerida |
|---|---|
| Leve | Silhueta ágil, mobilidade e destreza para Ladino e Patrulheiro |
| Média | Proteção equilibrada para Aventureiro |
| Pesada | Placas volumosas, defesa e vitalidade para Guerreiro e Paladino |
| Variante mística da leve | Detalhes de conjuração, mana e inteligência para Mago |

Manter o porte D, os encaixes das mãos e a leitura das animações nos seis visuais. Permitir ocultar o capacete sem perder bônus. Conferir cabelo, orelhas e mochila de frente, perfil e costas.

## Fase H · Direção prevista

O mapa de aventura prioriza silhueta da costa, água, caminhos e referências descobertas. Destacar a seta do jogador com contorno e pulso curto. Diferenciar PIN pessoal, entrada descoberta e jogador por forma e cor. A névoa deve ocultar o terreno desconhecido sem esconder o marcador do jogador. Usar a tipografia do HUD e legenda compacta.

Ruínas da Floresta combina pedra antiga, raízes, musgo e luz de cristais. Reservar cores distintas para sinalizar caminhos, mecanismos e perigo. A arena precisa manter os avisos de chão visíveis na câmera do Modelo D. O Guardião das Raízes terá pontos fracos legíveis pela forma e pela luz. As cinco silhuetas dos inimigos devem sugerir distância de ataque e comportamento.

## H.1 · Mapa e portão

A seta branca com pulso dourado representa o jogador. PINs são azuis e entradas descobertas usam losangos dourados. A névoa é azul escura. O arco escalonado de pedra e musgo tem detalhes turquesa e portão fechado. Validar contraste, recorte da câmera e leitura das cores no F5.

## H.2 · Interiores

Pedra alternada, molduras de musgo e pilares de madeira. A faixa turquesa marca o caminho principal. O dourado identifica a saída e o desvio de tesouro, o verde marca salas secretas e o violeta identifica a arena vazia. Luz local acompanha o jogador nas escadas. O mapa esquemático revela apenas salas visitadas e indica os corredores de cada sala.

### Acabamento das Ruínas da Floresta

Portal de entrada em turquesa e saída em âmbar com espiral animada, losangos centrais e partículas. O arco usa aduelas, friso de bronze, cristais e trepadeiras. Colunas têm base, fuste e capitel. Painéis de parede e vergas dos corredores repetem os motivos do portal. A cantaria usa juntas desencontradas e variações de musgo. Mosaicos marcam apenas pontos do percurso para evitar o efeito de tabuleiro.

## Seres voxel

Aplica-se a H.7, I e futuros seres. Construir silhuetas originais em camadas menores que o bloco do terreno. Preferir módulos MagicaVoxel com pivôs nas juntas. Compartilhar malhas e materiais, eliminar faces internas e simplificar à distância mantendo os traços de identificação. Proibido usar BoxMesh para compor o corpo ou equipamento integrado à figura. Preservar colisão independente e comparar frente, perfil e costas com o Modelo D na câmera de jogo.

Pranchas conceituais para avaliação. As bases servem à apresentação. As proporções devem respeitar o alcance em jogo.

### Mapa

![Três estudos de carapaça](conceitos/H.7/mapa.png)

Cascardo com placas foliares e mandíbulas móveis. Corredor e Couraçado aprovados como variantes na H.7.1. O primeiro tem casco alongado e antenas laranja. O segundo usa placas de ardósia, musgo e chifre de marfim.

### Vigias

![Cinco funções da guarnição](conceitos/H.7/vigias.png)

Máscaras e bronze unem a família. Espada, escudo, arco, manto e postura baixa distinguem os papéis até em escala de cinza. Elites ganham cristas e placas extras.

### Guardião das Raízes

![Vigília e fúria](conceitos/H.7/guardiao.png)

Máscara de pedra, chifres de galhos, placas sobrepostas, dedos segmentados e coração em losango. Na fúria, abrir as raízes e acender fissuras âmbar. Reservar um sinal distinto para a janela de vulnerabilidade.

## H.7.2 · Aplicação nas ruínas

A [prancha dos vigias](conceitos/H.7/vigias.png) orienta os módulos em `jogo/Assets/Vigias`. O visor muda de cor no preparo. A coroa e as ombreiras distinguem as elites mesmo sem cor. Preservar a leitura da área do Conjurador e da linha de investida do Espreitador.

## H.7.3 · Vigília e Fúria

A [prancha](conceitos/H.7/guardiao.png) orienta os módulos de `jogo/Assets/Guardiao`. Na Fúria, trocar tronco, galhos e punhos por versões fissuradas, afastar as raízes e acender olhos e joia em âmbar. Reservar o branco-dourado do coração para a recuperação. Galhos e folhas são ornamentais. A coroa concentra o alvo alto.

## H.7.4 · Cantaria e baús

Manter a escala dos relevos e dos pilares. LintelWide prolonga o arco central. BauCarvalho usa madeira, cintas de ferro e fechadura de latão. BauGuardiao combina placas azul-petróleo, filetes de ouro, galhos e cristais de jade em um corpo maior. Os três arquivos ficam em `jogo/Assets/Ruins`.

## Propostas femininas

Três conceitos aprovados. A prancha é uma ilustração de referência. I.3.1 aplicada aos NPCs gerados, avaliação visual pendente.

![A Vareli com coque alto, B Silvane com trança lateral e C Brumor com tranças curtas](referencias/I.3-femininas.png)

| Espécie | Proposta | Conferir no Modelo D |
|---|---|---|
| A · Vareli | Coque alto com presilha, franja lateral, túnica turquesa com barra dourada. Variação com rabo alto. | Manter a pele, a espécie e o ofício da moradora existente. Conferir o volume do coque com elmo. |
| B · Silvane | Trança dourada sobre um ombro, túnica verde, queixo estreito e pernas alongadas. | Orelhas visíveis e pescoço discreto. Lia do Vale mantém o cabelo roxo com trança lateral. |
| C · Brumor | Duas tranças curtas cor de cobre, maxilar largo, pernas curtas, avental índigo. | Preservar o porte compacto e a largura característica, inclusive com armadura. |

A imagem orienta cabelo, rosto, cor e roupa. Conservar a escala, as mãos flutuantes, o rig e as proporções de jogo. Cores, acessórios e roupas são exemplos editáveis. Manter Nara como referência independente. Sem vínculo obrigatório entre estilo, classe e profissão.

## I.3.2 · Estilos do jogador

Os dois estilos compartilham os penteados e os três corpos. O esbelto estreita visualmente o tronco sem deslocar as mãos. A leitura feminina usa sobrancelhas, acabamento e barra da túnica. O avental da Brumor acompanha o traje de couro. O jogador conserva a escolha de roupa e paleta do modelo. A galeria do editor continua planejada para I.3.3.

I.5 — Luneco usa malha voxel de orelhas compridas, pontas claras, interiores dourados, marca de lua, ancas arredondadas em degraus e cauda curta. As patas dianteiras e traseiras saltam em pares. O lenço identifica a amizade.
