# Cubetuzas · etapas 0 a 11e.3

Pasta `jogo/`. Ambiente validado em Windows x64 com Godot 4.6.1.stable.mono.official.14d19694e, Godot.NET.Sdk 4.6.1, .NET SDK 8.0.206 e alvo net8.0. Sessão local de desktop para diagnóstico. As hipóteses de gameplay permanecem abertas.

## Visualização no Godot

**F5** abre a exploração com o Modelo D. Para o estúdio, abra [EstudoD.tscn](testes/etapa-11a.2/EstudoD.tscn) e pressione F6. Terreno.tscn abre em terceira pessoa com o personagem animado. V alterna entre terceira e primeira pessoa. Clique na janela para capturar o mouse se necessário. Use **5** para ir à margem do lago e **R** para retornar ao início. Use WASD para andar, mouse para olhar, Espaço para pular, R para voltar ao início e Esc para liberar o cursor. F8 encerra. Com a janela em foco, use **1** para panorama, **2** para vista superior e **3** para lateral e **4** para retomar a exploração. Para outra formação, altere Semente no nó raiz da cena, salve e execute novamente. A referência usa 42. A janela acompanha o jogador automaticamente. Para sair do recorte inicial, siga em direção ao interior do mapa, por exemplo andando para trás com S a partir da orientação inicial. A solução Cubetuzas.sln inclui o projeto C#.

## Reprodução em PowerShell a partir da raiz (ambiente e etapa 0)

`NuGet.Config` usa apenas os pacotes distribuídos com a instalação local do Godot em Desktop/Godot. Para outra instalação, ajuste a fonte e o executável. Execute os comandos dentro de jogo para aplicar o global.json.

```powershell
Set-Location jogo
$env:DOTNET_CLI_HOME = "$PWD\.local"
$env:NUGET_PACKAGES = "$PWD\.local\packages"
$env:DOTNET_CLI_TELEMETRY_OPTOUT = "1"
$godot = "$HOME\Desktop\Godot\Godot_v4.6.1-stable_mono_win64_console.exe"
$dir = "$PWD\testes\etapa-0"
New-Item -ItemType Directory -Force -Path $dir | Out-Null
dotnet build
if ($LASTEXITCODE -ne 0) { throw "Falha de compilação" }
& $godot --headless --log-file "$dir\teste.log" --quit-after 120 res://Diagnostico.tscn -- --teste
if ($LASTEXITCODE -ne 0 -or !(Select-String -Path "$dir\teste.log" -Pattern 'PASS C# escalas' -SimpleMatch -Quiet)) { throw "Falha de escalas" }
& $godot --resolution 480x270 --quit-after 120 --log-file "$dir\captura.log" res://Diagnostico.tscn
if ($LASTEXITCODE -ne 0 -or !(Select-String -Path "$dir\captura.log" -Pattern 'PASS PNG' -SimpleMatch -Quiet)) { throw "Falha de captura" }
```

## Estrutura e verificação

- `project.godot` e `Cubetuzas.csproj` configuram a cena principal e o assembly C#. As pastas .godot e .local são caches ignorados pelo Git.
- `Diagnostico.tscn` e `Diagnostico.cs` executam o teste de escalas sem janela ou, por padrão, desenham dois retângulos, aguardam FramePostDraw e encerram após salvar e reler o [PNG](testes/etapa-0/diagnostico.png). O limite de quadros é uma proteção. Exigir também a mensagem de sucesso no log.
- A imagem deve medir 480×270. Cada linha contém 240 pixels #16324F e 240 pixels #40E0B0, nessa ordem e com opacidade total. Abrir a imagem após o teste e conferir a divisão vertical. Não há semente nesta etapa.
- `Escalas.cs` centraliza mapa 256², célula 4² blocos, janela 128², seção 32³, 160 níveis de 0 a 159 e mar em 48. Voxel de figura de 1/11 de bloco, humanoide de 25 voxels, tronco de carvalho de 11 blocos e altura total de 15 a 22. São parâmetros para etapas futuras.
- [Medições](../docs/DESEMPENHO.md) e [estado](../docs/ESTADO-ATUAL.md).

## Etapa 1 — Grade e malha

Após o bloco acima, ainda em `jogo/`, rode a cena de testes separada. O diagnóstico da etapa 0 permanece disponível.

```powershell
$dir = "$PWD\testes\etapa-1"
New-Item -ItemType Directory -Force -Path $dir | Out-Null
& $godot --headless --log-file "$dir\teste.log" --quit-after 120 res://TesteGrade.tscn -- --teste
if ($LASTEXITCODE -ne 0 -or !(Select-String -Path "$dir\teste.log" -Pattern 'PASS amostra determinística' -Quiet)) { throw "Falha na grade" }
& $godot --resolution 800x600 --log-file "$dir\captura.log" --quit-after 120 res://TesteGrade.tscn
if ($LASTEXITCODE -ne 0 -or !(Select-String -Path "$dir\captura.log" -Pattern 'PASS tunel' -Quiet)) { throw "Falha na captura" }
```

[Voxels/Grade.cs](Voxels/Grade.cs) contém o núcleo C# independente da cena. O índice de paleta ocupa um byte, com zero para ar. A grade isolada considera o exterior vazio. Cada face exposta gera quatro vértices e dois triângulos, sem fusão. A cor combina o tom da direção com quatro níveis de oclusão por vértice.

[TesteGrade.cs](TesteGrade.cs) cria os casos fixos sem semente, converte (x,y,z) para (x,z,−y) e envia os buffers para uma ArrayMesh por volume. Abrir a [quina](testes/etapa-1/quina.png) para conferir o poço e o escurecimento do recorte e o [túnel](testes/etapa-1/tunel.png) para confirmar a passagem até o outro lado.

## Etapa 2 — Seções de 32³

Após configurar o ambiente e compilar conforme a etapa 0, execute em jogo com as mesmas variáveis do PowerShell. Para repetir a compilação com dependências já restauradas, use `dotnet build --no-restore`.

```powershell
$dir="$PWD\testes\etapa-2"
New-Item -ItemType Directory -Force -Path $dir | Out-Null
foreach ($scene in 'Diagnostico','TesteGrade','TesteSecoes') {
    & $godot --headless --log-file "$dir\$scene.log" --quit-after 120 "res://$scene.tscn" -- --teste
    if ($LASTEXITCODE -ne 0) { throw $scene }
}
if (!(Select-String -Path "$dir\TesteSecoes.log" -Pattern 'PASS invalidação local' -Quiet)) { throw "Teste incompleto" }
& $godot --resolution 960x640 --log-file "$dir\captura.log" --quit-after 120 res://TesteSecoes.tscn
if ($LASTEXITCODE -ne 0 -or !(Select-String -Path "$dir\captura.log" -Pattern 'PASS duas malhas' -Quiet)) { throw "Captura incompleta" }
```

[Secoes.cs](Voxels/Secoes.cs) mantém grades por coordenada inteira. A leitura fora da grade consulta os dados da seção vizinha, inclusive diagonal, ou retorna ar se ausente. Adicionar dados invalida vizinhos já presentes. Editar um bloco marca apenas as seções existentes cuja margem de uma célula inclui a alteração. Atualizar devolve as malhas locais reconstruídas e limpa as pendências.

[TesteSecoes.cs](TesteSecoes.cs) compara triângulos em coordenadas globais nas ordens A→B e B→A. O controle é uma grade única de 64×32×32. Abrir a [união](testes/etapa-2/uniao.png) e o [detalhe da edição](testes/etapa-2/edicao.png). A cor identifica cada seção. A retirada de (31,15,31) revela a parede da seção B. Sem semente, ruído ou terreno.

## Etapa 3 — Terreno provisório

[Relevo.cs](WorldGen/Relevo.cs) implementa IFonteColunas em C# puro. A versão provisória 1 combina ruído de valor global em escalas 42, 19 e 8 (domínios 101 a 103). O domínio 104 varia a cor da superfície. A janela usa x e y de 0 a 127, com 16 chunks e seções verticais conforme a altura. A etapa 16a poderá trocar a fonte mantendo o preenchimento. [Terreno.cs](Terreno.cs) usa o adaptador compartilhado MalhaGodot e câmeras de observação fixas. A coloração por altura é provisória.

Em jogo, após configurar o ambiente e compilar acima, use `& $godot` para a cena permanente. Para validar separadamente, execute o bloco abaixo com a semente padrão restaurada.

```powershell
$dir="$PWD\testes\etapa-3"
New-Item -ItemType Directory -Force -Path $dir | Out-Null
foreach ($scene in 'Diagnostico','TesteGrade','TesteSecoes','TesteTerreno') {
    & $godot --headless --log-file "$dir\$scene.log" --quit-after 120 "res://$scene.tscn" -- --teste
    if ($LASTEXITCODE -ne 0) { throw $scene }
}
if (!(Select-String -Path "$dir\TesteTerreno.log" -Pattern 'PASS dados 4x4' -Quiet)) { throw "Dados incompletos" }
& $godot --max-fps 30 --quit-after 150 --log-file "$dir\principal.log"
& $godot --log-file "$dir\captura.log" --quit-after 120 res://TesteTerreno.tscn
if ($LASTEXITCODE -ne 0 -or !(Select-String -Path "$dir\captura.log" -Pattern 'PASS capturas' -Quiet)) { throw "Captura incompleta" }
```

Inspecionar [panorama](testes/etapa-3/panorama.png), [topo](testes/etapa-3/topo.png) e [lateral](testes/etapa-3/lateral.png). Os limites de quadros acima pertencem aos testes.

## Etapa 4 — Exploração

[Corpo.cs](Exploracao/Corpo.cs) consulta os voxels sólidos com caixa de 0,68 × 0,68 × 25/11 blocos e pés como origem. Velocidade de 6 blocos/s, gravidade de 22 blocos/s², salto de 10 blocos/s e queda limitada a 32 blocos/s. Subpassos de até 0,25 bloco e subida automática de um bloco. Na etapa 4 a janela era fixa. A etapa 5 bloqueia apenas regiões sem dados residentes e os limites do mapa. [Terreno.cs](Terreno.cs) coloca a câmera a 1,93 bloco dos pés, suaviza degraus e suspende a simulação ao liberar o mouse ou inspecionar o mapa. Sem modelo visível.

Com o ambiente configurado acima, em jogo, execute os testes com a semente de referência 42.

```powershell
$dir="$PWD\testes\etapa-4"
New-Item -ItemType Directory -Force -Path $dir | Out-Null
dotnet build --no-restore
if ($LASTEXITCODE -ne 0) { throw "Compilação" }
foreach ($scene in 'Diagnostico','TesteGrade','TesteSecoes','TesteTerreno','TesteExploracao') {
    & $godot --headless --log-file "$dir\$scene.log" --quit-after 300 "res://$scene.tscn" -- --teste
    if ($LASTEXITCODE -ne 0) { throw $scene }
}
if (!(Select-String -Path "$dir\TesteExploracao.log" -Pattern 'PASS cena' -Quiet)) { throw "Teste incompleto" }
& $godot --resolution 720x480 --log-file "$dir\captura.log" --quit-after 300 res://TesteExploracao.tscn
if ($LASTEXITCODE -ne 0 -or !(Select-String -Path "$dir\captura.log" -Pattern 'PASS cena' -Quiet)) { throw "Captura incompleta" }
```

[Percurso](testes/etapa-4/TesteExploracao.log) e vistas de [início](testes/etapa-4/vista-0.png), [salto](testes/etapa-4/vista-32.png) e [descida](testes/etapa-4/vista-100.png). A cena de teste injeta comandos de deslocamento a 60 Hz. O teste de câmera alterna vistas por código.

## Etapa 5 — Janela móvel e desempenho

**F5** mantém a exploração. A etapa 7 acrescenta a câmera externa. Os controles estão no início deste documento. A janela de 4×4 chunks permanece dentro dos 1.024×1.024 blocos do mapa de teste. O jogador começa perto do limite oeste. As vistas 1 a 3 acompanham o centro da janela e 4 retorna à exploração. A abertura e a reposição em R montam os chunks iniciais ausentes de forma síncrona.

[Fluxo.cs](WorldGen/Fluxo.cs) gera grades e malhas independentes a partir do relevo provisório. Cada tarefa usa uma margem de uma coluna em todas as direções para calcular faces e oclusão. Um deslocamento troca a versão dos pedidos, preserva os chunks que se sobrepõem e retira os demais. O limite é de 16 pedidos na fila mais dois em execução. O Godot verifica a versão antes de integrar no máximo um chunk por quadro durante a caminhada. Até a integração, o corpo não entra em colunas ausentes.

### Reproduzir os testes

Após configurar o ambiente na etapa 0, dentro de jogo, feche outras execuções do projeto. O ensaio rápido verifica lógica, sem medir FPS reais. A série com janela leva pouco mais de três minutos. O limitador de 120 FPS se aplica somente ao teste.

```powershell
$dir="$PWD\testes\etapa-5"
New-Item -ItemType Directory -Force -Path $dir | Out-Null
dotnet build --no-restore -p:UseSharedCompilation=false
if ($LASTEXITCODE -ne 0) { throw "Compilação" }
foreach ($scene in 'Diagnostico','TesteGrade','TesteSecoes','TesteTerreno','TesteExploracao') {
    & $godot --headless --log-file "$dir\$scene.log" --quit-after 300 "res://$scene.tscn" -- --teste
    if ($LASTEXITCODE -ne 0) { throw $scene }
}
& $godot --headless --log-file "$dir\rapido.log" --quit-after 5000 res://TesteFluxo.tscn -- --rapido
if ($LASTEXITCODE -ne 0 -or !(Select-String -Path "$dir\rapido.log" -Pattern 'PASS fluxo' -Quiet)) { throw "Ensaio rápido" }
& $godot --log-file "$dir\inicio.log" --quit-after 300 res://TesteFluxo.tscn -- --inicio
if ($LASTEXITCODE -ne 0 -or !(Select-String -Path "$dir\inicio.log" -Pattern 'PASS seis' -Quiet)) { throw "Inicializações incompletas" }
& $godot --max-fps 120 --log-file "$dir\serie.log" --quit-after 35000 res://TesteFluxo.tscn
if ($LASTEXITCODE -ne 0 -or !(Select-String -Path "$dir\serie.log" -Pattern 'PASS fluxo' -Quiet)) { throw "Série incompleta" }
```

[TesteFluxo.cs](TesteFluxo.cs) usa semente 42, orientação fixa, 60 passos de movimento por segundo e três voltas de 60 s entre X=75,5 e X≈243,5 em Y=40,5. Cada trecho dura 30 s, incluindo parada ao atingir o alvo. Depois espera pelo menos 2 s e pela fila vazia. Compara a posição, faces, seções e SHA-256 das coordenadas de seção e seus bytes de material em ordem X/Y/Z. O primeiro hash é comparado também com a geração integral da etapa 3 com a bacia artificial e o recorte integral da floresta da etapa 11. A câmera permanece voltada para oeste. [Resultados](../docs/DESEMPENHO.md), [série](testes/etapa-5/serie.log) e [vista do retorno](testes/etapa-5/retorno.png).

## Etapa 6a — Cabeça

**F5** mantém a exploração em Terreno.tscn. Para a prévia independente, abra [TesteCabeca.tscn](TesteCabeca.tscn) e use **F6**. Use 1 para frente, 2 para perfil, 3 para três quartos, P para alternar pele e C para cabelo e sobrancelhas. F8 encerra. O modo interativo não salva imagens.

[Cabeca.cs](Figuras/Cabeca.cs) lê três peças originais em ordem de união, [crânio](Figuras/cranio.txt), [olhos](Figuras/olhos.txt) e [cabelo](Figuras/cabelo.txt). Cabeçalho com largura, profundidade, altura, deslocamentos X/Y/Z e RGB hexadecimal opcional para c. Cada camada horizontal avança no eixo Y da frente para trás, com Z crescente entre camadas. À legenda do roteiro somam-se H e a para luz e sombra do cabelo. ! representa pele protegida, g recebe a cor do cabelo pelo cinza 178. A grade combinada usa 18³ células e a escala de 1/11 de bloco por voxel. Uma cabeça, um penteado e nenhuma barba.

Em jogo, após configurar as variáveis da etapa 0 e restaurar os pacotes, execute em PowerShell.

```powershell
$dir="$PWD\testes\etapa-6a"
New-Item -ItemType Directory -Force -Path $dir | Out-Null
dotnet build --no-restore -p:UseSharedCompilation=false
if ($LASTEXITCODE -ne 0) { throw "Compilação" }
& $godot --headless --log-file "$dir\dados.log" --quit-after 300 res://TesteCabeca.tscn -- --teste
if ($LASTEXITCODE -ne 0 -or !(Select-String -Path "$dir\dados.log" -Pattern 'PASS malha determinística' -Quiet)) { throw "Teste de dados" }
& $godot --resolution 420x420 --log-file "$dir\captura.log" --quit-after 300 res://TesteCabeca.tscn -- --capturar
if ($LASTEXITCODE -ne 0 -or !(Select-String -Path "$dir\captura.log" -Pattern 'PASS cabelo-perfil' -Quiet)) { throw "Capturas incompletas" }
```

Abrir os seis PNGs de [evidências](testes/etapa-6a/). Em cada vista, comparar base (0,0), pele (1,0) e cabelo (1,1) nessa ordem. Os índices são pele e cabelo. As regressões seguem o bloco da etapa 5 até o ensaio rápido, alterando a pasta de saída para etapa-6a.

## Etapa 6b — Corpo inicial

F5 continua em Terreno.tscn. Abra [TesteFigura.tscn](TesteFigura.tscn) e pressione **F6** para a prévia estática. 1, 2 e 3 selecionam frente, perfil e três quartos. C alterna franja e crista, B alterna a barba curta, P percorre três paletas. A régua tem marcas no chão e a 11, 22 e 25 voxels. Cada bloco equivale a 11 voxels.

[Figura.cs](Figuras/Figura.cs) monta nove volumes com origem e pivô por peça. A cabeça da prévia 6a conserva suas 18 camadas. Para a figura completa, a montagem seleciona 14 delas, mantendo olhos, nariz e boca em relevo. Do chão ao topo são 25 voxels (2,27 blocos). As peças ASCII ficam em Figuras/. As letras t e T representam tecido e acabamento, b e B representam couro e detalhe de punho, p representa calça e Q representa metal. A túnica é unida ao peito antes de gerar a malha. Membros opostos usam espelhamento. Uma única espécie e um corpo, sem animação.

Em jogo, após configurar as variáveis da etapa 0 e restaurar os pacotes, use PowerShell.

```powershell
$dir="$PWD\testes\etapa-6b"
New-Item -ItemType Directory -Force -Path $dir | Out-Null
dotnet build --no-restore -p:UseSharedCompilation=false
if ($LASTEXITCODE -ne 0) { throw "Compilação" }
& $godot --headless --log-file "$dir\dados.log" --quit-after 300 res://TesteFigura.tscn -- --teste
if ($LASTEXITCODE -ne 0 -or !(Select-String -Path "$dir\dados.log" -Pattern 'PASS 12 combinações' -Quiet)) { throw "Dados incompletos" }
& $godot --resolution 960x640 --log-file "$dir\captura.log" --quit-after 300 res://TesteFigura.tscn -- --capturar
if ($LASTEXITCODE -ne 0 -or !(Select-String -Path "$dir\captura.log" -Pattern 'PASS prancha 3' -Quiet)) { throw "Captura incompleta" }
```

Abrir as pranchas [1](testes/etapa-6b/paleta-1.png), [2](testes/etapa-6b/paleta-2.png) e [3](testes/etapa-6b/paleta-3.png). Cada uma mostra quatro pares de frente e perfil. A primeira linha usa franja e a segunda usa crista. À esquerda sem barba e à direita com barba. Para regressões, executar os testes de dados das etapas 0–4 e 6a e o fluxo rápido de 5.

## Etapa 7 — Repouso e caminhada

Use F5 para explorar em terceira pessoa. WASD move a figura, o mouse orienta a câmera, V alterna a perspectiva e R retorna ao ponto inicial. As vistas 1–3 continuam disponíveis, com 4 para retomar o jogo. A prévia de 6b permanece estática. A exploração usa a primeira paleta, franja e nenhuma barba.

[Avatar.cs](Figuras/Avatar.cs) cria as nove malhas uma vez. [Passada.cs](Figuras/Passada.cs) usa a distância horizontal efetivamente percorrida no solo. O ciclo mede 24 voxels de figura, com pés em oposição, e a mistura entre estados leva 0,18 s. A respiração leva 3 s por ciclo. As mãos acompanham os pivôs dos ombros. [Calca.gdshader](Figuras/Calca.gdshader) liga a barra aos pés e a cintura ao tronco. No ar, a caminhada perde peso. O salto continua sob controle da física existente.

A câmera testa o caminho até o personagem e a linha de visão até os pés. Pode subir bastante em encostas ou passar temporariamente à visão interna se faltar espaço. O apoio é calculado no plano da base do corpo. Não há ajuste independente dos pés à altura de cada degrau.

Em jogo, com as variáveis da etapa 0 e os pacotes restaurados, execute em PowerShell.

```powershell
$dir="$PWD\testes\etapa-7"
New-Item -ItemType Directory -Force -Path $dir | Out-Null
dotnet build --no-restore -p:UseSharedCompilation=false
if ($LASTEXITCODE -ne 0) { throw "Compilação" }
& $godot --headless --log-file "$dir\dados.log" --quit-after 300 res://TesteAnimacao.tscn -- --teste
if ($LASTEXITCODE -ne 0 -or !(Select-String -Path "$dir\dados.log" -Pattern 'PASS integração' -Quiet)) { throw "Dados incompletos" }
& $godot --resolution 800x500 --log-file "$dir\captura.log" --quit-after 300 res://TesteAnimacao.tscn -- --capturar
if ($LASTEXITCODE -ne 0 -or !(Select-String -Path "$dir\captura.log" -Pattern 'PASS integração' -Quiet)) { throw "Captura incompleta" }
& $godot --log-file "$dir\principal.log" --max-fps 60 --quit-after 120
```

[TesteAnimacao.cs](TesteAnimacao.cs) mostra oito instantes de cada sequência em ordem de leitura. Abrir [ciclo](testes/etapa-7/ciclo.png), [parada](testes/etapa-7/parada.png), [início](testes/etapa-7/exploracao.png) e [deslocamento](testes/etapa-7/caminhada.png). Regressões conforme 6b, incluindo TesteFigura e o fluxo rápido.

## Etapa 8 — Carvalho

F5 mantém o personagem e os controles da etapa 7. Um carvalho de teste fica em (64, 32), à frente e à esquerda da posição inicial da semente 42. A tecla 1 mostra o panorama e 4 retorna à exploração. Para comparar os dois exemplares, abra [TesteCarvalho.tscn](TesteCarvalho.tscn) e pressione F6. Use 1 para a dupla, 2 para um corte que oculta as folhas dianteiras e 3 para a vista superior. O corte só afeta a prévia.

[Arvore.cs](WorldGen/Arvore.cs) calcula uma única estrutura global por semente e raiz. A escala e o tom usam a posição horizontal, e cada ramo usa um identificador derivado do pai. Quatro raízes, tronco afilado e quatro níveis de galhos. Apenas ramos terminais recebem folhas. A cor combina 80% do tom da árvore e 20% de variação local. A madeira prevalece sobre as folhas. A grade preserva o solo. O carvalho é fixo para diagnóstico, sem distribuição de floresta.

[Fluxo.cs](WorldGen/Fluxo.cs) recorta os blocos de cada chunk e consulta a mesma árvore na margem de oclusão. O conteúdo é compartilhado para leitura pelas tarefas da janela. A árvore participa da malha e das colisões do terreno. O teste de fronteira usa um volume de referência de 64³. Compara todos os voxels e os triângulos internos, excluindo da comparação geométrica duas células junto ao perímetro externo, onde o controle não possui vizinhos. Todas as emendas internas entram na comparação.

Em jogo, com o ambiente definido na etapa 0, execute em PowerShell.

```powershell
$dir="$PWD\testes\etapa-8"
New-Item -ItemType Directory -Force -Path $dir | Out-Null
dotnet build --no-restore -p:UseSharedCompilation=false
if ($LASTEXITCODE -ne 0) { throw "Compilação" }
& $godot --headless --log-file "$dir\dados.log" --quit-after 300 res://TesteCarvalho.tscn -- --teste
if ($LASTEXITCODE -ne 0 -or !(Select-String -Path "$dir\dados.log" -Pattern 'PASS carvalho' -Quiet)) { throw "Dados incompletos" }
& $godot --resolution 900x540 --log-file "$dir\captura.log" --quit-after 300 res://TesteCarvalho.tscn -- --capturar
if ($LASTEXITCODE -ne 0 -or !(Select-String -Path "$dir\captura.log" -Pattern 'PASS exploração' -Quiet)) { throw "Capturas incompletas" }
```

Abrir [comparação](testes/etapa-8/comparacao.png), [corte](testes/etapa-8/corte.png), [topo](testes/etapa-8/topo.png) e [exploração](testes/etapa-8/exploracao.png). A dupla usa terreno plano, com 42 à esquerda e 73 à direita. Regressões de dados até 7 e fluxo rápido conforme etapas anteriores.

## Etapa 9 — Pinheiro e árvore morta

Na etapa 9, a demonstração usava três posições fixas, hoje preservadas no teste de captura de TesteArvores. Na semente 42, a partir do início olhando a oeste, considere estas posições. O carvalho fica em (64, 32), o pinheiro mais adiante em (36, 41) e a árvore morta à direita em (55, 56). São três exemplos fixos.

Em [TesteArvores.tscn](TesteArvores.tscn), use F6 para comparar carvalho, pinheiro e árvore morta da esquerda para a direita na mesma escala. Use 1 para a semente 42, 2 para 73 e 3 para alternar frente e perfil.

[Arvore.cs](WorldGen/Arvore.cs) distribui os galhos do pinheiro em espiral ao redor do tronco, reduzindo o comprimento e a folhagem com a altura. A árvore morta bifurca os galhos em três níveis sem produzir folhas. [TesteArvores.cs](TesteArvores.cs) verifica as formas, a repetibilidade e a integração com o terreno.

Em jogo, com o ambiente definido na etapa 0, execute em PowerShell.

```powershell
$dir="$PWD\testes\etapa-9"
New-Item -ItemType Directory -Force -Path $dir | Out-Null
dotnet build --no-restore -p:UseSharedCompilation=false
if ($LASTEXITCODE -ne 0) { throw "Compilação" }
& $godot --headless --log-file "$dir\dados.log" --quit-after 300 res://TesteArvores.tscn -- --teste
if ($LASTEXITCODE -ne 0 -or !(Select-String -Path "$dir\dados.log" -Pattern 'PASS três topologias' -Quiet)) { throw "Dados incompletos" }
& $godot --resolution 800x520 --log-file "$dir\captura.log" --quit-after 300 res://TesteArvores.tscn -- --capturar
if ($LASTEXITCODE -ne 0 -or !(Select-String -Path "$dir\captura.log" -Pattern 'PASS exploração' -Quiet)) { throw "Capturas incompletas" }
```

Compare a semente 42 de [frente](testes/etapa-9/42-frente.png) e [perfil](testes/etapa-9/42-perfil.png) com 73 de [frente](testes/etapa-9/73-frente.png) e [perfil](testes/etapa-9/73-perfil.png). Confira a [exploração](testes/etapa-9/exploracao.png) e as [medições](../docs/DESEMPENHO.md).

## Etapa 10 — Floresta de teste

F5 abre [Terreno.tscn](Terreno.tscn) na floresta. Use 1 para panorama, 2 para conferir a distribuição por cima e 4 para voltar ao personagem. Para atravessar várias divisas, siga para leste com S a partir da orientação inicial. R volta ao início. O mostruário das três espécies continua disponível com F6 em TesteArvores.tscn.

[Floresta.cs](WorldGen/Floresta.cs) v1 reutiliza o ruído de [Relevo.cs](WorldGen/Relevo.cs) sem mudar as alturas. Um candidato por célula global de 14×14 recebe deslocamentos de 2 a 11 nos domínios 201–202. Raízes ficam a pelo menos 14 blocos da borda. A umidade sintética controla a densidade. Frio, umidade e ruído largo por espécie ponderam a escolha local (203–209). Rejeitar desnível maior que três em dois blocos, distância da água menor que oito, distância do caminho menor que doze ou presença de túnel. O disco em (100,92) de raio 9, o túnel e os percursos de 4 e 5 são máscaras de teste, sem geometria própria. Os domínios 210–212 distribuem pedras, tufos e arbustos sólidos, com materiais 69–73. O mapa climático fica para 16c.

[Fluxo.cs](WorldGen/Fluxo.cs) consulta as raízes até 24 blocos além do recorte com margem de um bloco. Ordem de prioridade do solo à decoração, com madeira antes da folhagem e desempate por X e Y da raiz. O cache por janela compartilha árvores entre tarefas e é limpo ao iniciar uma consulta com mais de 192 entradas. A janela só exibe os blocos residentes. Uma copa pode entrar pela borda externa antes que o tronco esteja visível. Ao carregar o vizinho, as duas partes devem coincidir com a árvore integral.

Em jogo com o ambiente da etapa 0, execute os testes de [floresta](TesteFloresta.cs) e [retorno](TesteFluxo.cs).

```powershell
$dir="$PWD\testes\etapa-10"
New-Item -ItemType Directory -Force -Path $dir | Out-Null
dotnet build --no-restore -p:UseSharedCompilation=false
if ($LASTEXITCODE -ne 0) { throw "Compilação" }
& $godot --headless --log-file "$dir\dados.log" --quit-after 300 res://TesteFloresta.tscn -- --teste
& $godot --resolution 960x640 --log-file "$dir\captura.log" --quit-after 300 res://TesteFloresta.tscn -- --capturar
& $godot --log-file "$dir\principal.log" --max-fps 60 --quit-after 120
& $godot --max-fps 120 --log-file "$dir\serie.log" --quit-after 35000 res://TesteFluxo.tscn -- --floresta
& $godot --log-file "$dir\inicio.log" --quit-after 300 res://TesteFluxo.tscn -- --inicio
foreach ($scene in 'Diagnostico','TesteGrade','TesteSecoes','TesteTerreno','TesteExploracao','TesteCabeca','TesteFigura','TesteAnimacao','TesteCarvalho','TesteArvores') {
    & $godot --headless --log-file "$dir\$scene.log" --quit-after 120 "res://$scene.tscn" -- --teste
    if ($LASTEXITCODE -ne 0) { throw $scene }
}
& $godot --headless --log-file "$dir\rapido.log" --quit-after 5000 res://TesteFluxo.tscn -- --rapido
```

Conferir PASS floresta, PASS exploração, PASS seis inicializações e PASS fluxo nas duas rotas. Abrir [panorama](testes/etapa-10/panorama.png), [topo](testes/etapa-10/topo.png), [exploração](testes/etapa-10/exploracao.png) e [retorno](testes/etapa-10/retorno.png). Consultar as [medições](../docs/DESEMPENHO.md).

## Etapa 11 — Água e atmosfera

**F5** preserva o início na floresta. Pressione **5** para ir à margem norte em (100,102), olhando para o lago. V alterna a câmera. R retorna ao ponto inicial. A água permite caminhar sobre o fundo, sem simulação de natação. As vistas 1 a 3 desligam a névoa para inspeção a distância. A tecla 4 restaura a perspectiva.

[Lago.cs](WorldGen/Lago.cs) v1 adapta o relevo provisório em torno de (100,92). O disco de raio 9 contém de um a quatro blocos de água por coluna, até Z=32 inclusive. O topo visível está em Z=33. A areia usa índices 74 a 76 e domínio 301. A margem se conecta ao relevo até o raio 17. [Floresta.cs](WorldGen/Floresta.cs) consulta a altura adaptada e evita detalhes no lago. A fonte seca continua disponível nos testes anteriores.

[Grade.cs](Voxels/Grade.cs) separa o material 77 quando [Fluxo.cs](WorldGen/Fluxo.cs) pede a malha de água. O vizinho líquido expõe o sólido e não escurece seus cantos. A água só emite faces contra ar. [MalhaGodot.cs](MalhaGodot.cs) envia as superfícies para um único ArrayMesh por seção. [Agua.gdshader](Agua.gdshader) usa coordenadas globais para manter os brilhos contínuos e ajusta a transparência pelo ângulo. [Terreno.cs](Terreno.cs) configura luz direcional quente, ambiente frio, céu procedural e névoa. [Corpo.cs](Exploracao/Corpo.cs) usa apenas blocos sólidos na colisão.

Em jogo com o ambiente da etapa 0, reproduza [TesteAgua](TesteAgua.cs) e [TesteFluxo](TesteFluxo.cs).

```powershell
$dir="$PWD\testes\etapa-11"
New-Item -ItemType Directory -Force -Path $dir | Out-Null
dotnet build --no-restore -p:UseSharedCompilation=false
if ($LASTEXITCODE -ne 0){exit 1}
& $godot --headless --log-file "$dir\dados.log" --quit-after 300 res://TesteAgua.tscn -- --teste
& $godot --resolution 900x600 --log-file "$dir\captura.log" --quit-after 300 res://TesteAgua.tscn -- --capturar
& $godot --max-fps 120 --log-file "$dir\margem.log" --quit-after 1500 res://TesteAgua.tscn -- --medir
& $godot --log-file "$dir\principal.log" --max-fps 60 --quit-after 120
& $godot --log-file "$dir\inicio.log" --quit-after 300 res://TesteFluxo.tscn -- --inicio
& $godot --max-fps 120 --log-file "$dir\serie.log" --quit-after 35000 res://TesteFluxo.tscn -- --agua
foreach ($scene in 'Diagnostico','TesteGrade','TesteSecoes','TesteTerreno','TesteExploracao','TesteCabeca','TesteFigura','TesteAnimacao','TesteCarvalho','TesteArvores','TesteFloresta') {
    & $godot --headless --log-file "$dir\$scene.log" --quit-after 300 "res://$scene.tscn" -- --teste
    if ($LASTEXITCODE -ne 0) { throw $scene }
}
& $godot --headless --log-file "$dir\rapido.log" --quit-after 5000 res://TesteFluxo.tscn -- --rapido
```

Confirme PASS água, as três capturas, a medição da margem, seis inicializações e PASS fluxo nos dois percursos. Confira [margem](testes/etapa-11/margem.png), [diagonal](testes/etapa-11/diagonal.png), [controle sem transparência visível](testes/etapa-11/fundo.png), [retorno](testes/etapa-11/retorno.png) e [medições](../docs/DESEMPENHO.md).

## Etapa 11b — Anatomia compacta

[ModeloD.cs](Figuras/ModeloD.cs) contém os volumes compartilhados entre o estúdio e a exploração, com duas células por voxel da figura. [Avatar.cs](Figuras/Avatar.cs) vincula cabeça, roupa, mochila, mangas, punhos, calça e botas aos nove pivôs. [Calca.gdshader](Figuras/Calca.gdshader) acompanha as botas e a cintura nessa resolução. A espada é uma opção visual do estúdio. O modelo antigo permanece disponível como controle em 11a.2.

## Etapa 11c — Rosto e cabelo

F5 usa a franja de ModeloD.cs. Para ver a alternativa, marque Crista no nó raiz de EstudoD.tscn e execute com F6. O teste verifica as duas variantes com as paletas de pele e cabelo. As imagens de 11b permanecem como referência.

## Etapa 11d — Mãos independentes

No F5, caminhe com WASD, pare e pule com Espaço. Passada.cs calcula os arcos e suaviza as transições com o deslocamento vertical e o contato com o chão. Avatar.cs aplica a rotação de cada punho ao redor do centro da peça. A física permanece em Corpo.cs.

## Etapa 11d.1 — Rosto restaurado

O F5 mantém Terreno.tscn. Pressione 5 para visitar a margem e ande em direção à câmera com S. A comparação automática gira a figura parada para a câmera e mede os vértices projetados em 900 × 600. A pasta antes guarda o controle da 11d.

## Etapa 11e — Peças e encaixes

[ModeloD](Figuras/ModeloD.cs) monta cabeça, roupa, pernas, mangas, mãos e mochila. [PaletaD](Figuras/PaletaD.cs) fornece as cores. [Passada](Figuras/Passada.cs) calcula o movimento e [Avatar](Figuras/Avatar.cs) o aplica aos nove pivôs. As variantes de teste usam três paletas, franja ou crista e presença ou ausência de barba curta. O F5 mantém a figura padrão. Consulte as [convenções dos encaixes](../docs/ARQUITETURA.md).

## Etapa 11e.1 — Silhueta facial

Na branch refino/11e.1, F5 abre a proposta com as orelhas expostas. Use 5 e caminhe com S para ver o rosto na margem. A 11e.1 usava curvas recortadas ao redor das orelhas. O teste confere a linha de visão para as orelhas com os dois penteados. A régua da 11e permanece como controle.

## Etapa 11e.2 — Cabelo em camadas

F5 mantém Terreno.tscn. Para editar o cabelo, abra Figuras/ModeloD.cs e procure Cabeca. Faixa define a base horizontal, Pintar desenha os níveis da nuca e as mechas da franja, Lateral espelha as têmporas. Z indica a altura em células de meio voxel. A crista alternativa continua disponível no estúdio. A captura inclui topo.png para conferir a profundidade sem alterar a câmera jogável.

## Etapa 11e.3 — Equilíbrio da silhueta

F5 usa a aparência aprovada na 11e.3, identificada por AjusteD.Proposta em Figuras/ModeloD.cs. Para comparar a 11e.2 em teste, use AjusteD.Controle. TesteAnimacao gera variantes.png com os ajustes isolados, além de recuo.png e recuo-68.png com câmeras experimentais. A exploração mantém a câmera original. As duas medições rápidas usam o mesmo comando, com logs rapido.log e repeticao.log.

Com o ambiente da etapa 0 em jogo, reproduza [TesteAnimacao](TesteAnimacao.cs). A captura atual grava em etapa-11e.3 e as imagens de 7 são históricas.

```powershell
$dir="$PWD\testes\etapa-11e.3"
New-Item -ItemType Directory -Force -Path $dir | Out-Null
dotnet build --no-restore -p:UseSharedCompilation=false
if($LASTEXITCODE -ne 0){exit 1}
& $godot --headless --log-file "$dir/dados.log" --quit-after 300 res://TesteAnimacao.tscn -- --teste
& $godot --resolution 900x600 --log-file "$dir/captura.log" --quit-after 400 res://TesteAnimacao.tscn -- --capturar
& $godot --log-file "$dir/principal.log" --max-fps 60 --quit-after 100
foreach ($scene in 'Diagnostico','TesteGrade','TesteSecoes','TesteTerreno','TesteExploracao','TesteCabeca','TesteFigura','TesteCarvalho','TesteArvores','TesteFloresta','TesteAgua') {
    & $godot --headless --log-file "$dir\$scene.log" --quit-after 300 "res://$scene.tscn" -- --teste
    if ($LASTEXITCODE -ne 0) { throw $scene }
}
& $godot --headless --log-file "$dir\rapido.log" --quit-after 5000 res://TesteFluxo.tscn -- --rapido
```

Conferir PASS altura, integração e fluxo. [Resultados e imagens](../docs/DESEMPENHO.md).
