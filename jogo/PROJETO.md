# Cubetuzas · etapas 0 a 18b.3

Pasta `jogo/`. Ambiente validado em Windows x64 com Godot 4.6.1.stable.mono.official.14d19694e, Godot.NET.Sdk 4.6.1, .NET SDK 8.0.206 e alvo net8.0. Sessão local de desktop para diagnóstico. As hipóteses de gameplay permanecem abertas.

F5 abre a seleção de [perfis](#j1--perfis) e [mundos](#j2--mundos). Os atalhos abaixo se aplicam durante a exploração.

## Atalhos atuais do F5

Os guias históricos abaixo também descrevem testes antigos. Esta tabela tem prioridade.

| Uso | Teclas |
|---|---|
| Habilidades | 1 e 2 habilidades da classe, 3 especial |
| Aventura | I mochila, C personagem, M mapa, Tab missão, P salvar, E interagir, F colher, G oferecer |
| Combate | Clique esquerdo atacar, direito guarda ou mira, Q esquivar |
| Controles e opções | V câmera, F1 ajuda, F3 gráficos, L efeitos, Y assistência, Esc cursor |
| Somente desenvolvimento | X arsenal, T treino, U encontro, Shift+U grupo, Shift+F1 medição |
| Somente desenvolvimento | Alt + 1/2/3 vistas, 4 voltar, 5 costa, 6 rio, R início |
| Somente desenvolvimento | 7 dash, 8 proteção, 9 arsenal duplicado, 0 golpe manual, Z ajustes |
| Somente desenvolvimento | F4 escala, F7 bandos, N diagnóstico, H/O/K/B/J gráficos rápidos |

No Godot, use F5 → Desenvolvedor para abrir o treino separado. A cena Terreno.tscn por F6 é uma sessão avulsa sem gravação normal. As validações `--validar-*` também habilitam os atalhos. Laboratórios F6 mantêm seus controles locais.

## Visualização no Godot

**F5** abre o terreno continental com o Modelo D. **M** abre o mapa da mesma semente e suspende o movimento. Pressione M de novo para voltar. Para o estúdio, abra [EstudoD.tscn](testes/etapa-11a.2/EstudoD.tscn) e pressione F6. Terreno.tscn abre em terceira pessoa com o personagem animado. V alterna entre terceira e primeira pessoa. Na terceira pessoa use a roda do mouse para aproximar e afastar. Clique na janela para capturar o mouse se necessário. Use WASD para andar, Shift para correr, Espaço para pular e Esc para liberar o cursor. F8 encerra. Para outra formação, altere Semente no nó raiz da cena, salve e execute novamente. A referência usa 42. A janela acompanha o jogador automaticamente. Para sair do recorte inicial, siga em direção ao interior do mapa, por exemplo andando para trás com S a partir da orientação inicial. A solução Cubetuzas.sln inclui o projeto C#.

**F6** executa a cena aberta no editor. Abra [TesteContinentes.tscn](TesteContinentes.tscn) para consultar o mapa sem limite de tempo. A seta direita ou Espaço avança uma vista e a seta esquerda volta. A e B identificam os recortes inicial e costeiro em biomas, altitude e litoral. F8 encerra. Outras cenas de teste podem avançar e fechar automaticamente.

As instruções das etapas passadas descrevem as versões da época. A partir da 16a o lago e a floresta de ensaio ficam nas regressões históricas. A etapa 16b preenche oceano, lagos e canais. Desde 16b.3 o personagem anda no raso e flutua em água profunda. Segure Ctrl para mergulhar e Espaço para subir ou sair pela margem. Desde 16c, o continente tem vegetação e pedras.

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

## Etapa 12a — Continentes

Abra [TesteContinentes.tscn](TesteContinentes.tscn) e pressione F6. Use Espaço oito vezes para exibir a altitude. Para outro mapa, altere Semente no nó raiz. O gráfico mostra altitude contínua, com Y crescente para cima. A marca de 48 blocos é uma referência de altura. As cores não classificam água ou biomas. O F5 mantém a exploração provisória até a integração da 16a.

## Etapa 12b — Oceano e costa

Na vista de litoral, consulte o [litoral](testes/etapa-12b/litoral-42.png). Espaço alterna com a [altitude](testes/etapa-12b/altitude-42.png). Azul indica oceano, amarelo indica costa terrestre, verde indica interior e rosa indica depressão isolada abaixo do nível 48. A porcentagem de costa mede área, não comprimento. F5 mantém Terreno.tscn.

## Etapa 13a — Lagos e saídas

Abra TesteContinentes.tscn com F6. Use Espaço seis vezes para chegar aos lagos. Nessa vista, S alterna entre o [mapa com saídas](testes/etapa-13a/lagos-42.png) e as [superfícies](testes/etapa-13a/superficie-42.png). Turquesa indica lago e laranja indica o ponto por onde a água transborda. Lagos distintos podem compartilhar a mesma saída. O litoral continua mostrando as depressões abaixo de 48. A vista de lagos também inclui depressões em terrenos altos. Na época desta etapa, o F5 usava o terreno provisório.

## Etapa 13b — Drenagem

Na época desta etapa, o F5 usava o terreno provisório. Abra TesteContinentes.tscn com F6. Espaço percorre biomas, temperatura, umidade, rios, [fluxo acumulado](testes/etapa-13b/fluxo-42.png), [direções](testes/etapa-13b/direcoes-42.png), lagos, litoral e altitude. A escala logarítmica representa quantas células contribuem em cada ponto. As cores da vista de direções representam cada célula e as setas mostram uma amostra a cada oito células. Cada célula fora do oceano contribui uma unidade. Os traços de fluxo ainda não representam canais de rios.

## Etapa 13c — Rios

Abra [TesteContinentes.tscn](TesteContinentes.tscn) e pressione **F6**. O [mapa de rios](testes/etapa-13c/rios-42.png) mostra canais em azul, pontos de confluência e lagos em turquesa. **R** alterna o destaque do percurso da nascente até o lago ou oceano. **Espaço** percorre biomas, temperatura, umidade, rios, fluxo, direções, lagos, litoral e altitude. Em lagos, **S** alterna as saídas. O F5 passou a usar o relevo continental na 16a. Os canais estão nos dados globais e no mapa.

[Rios.cs](WorldGen/Rios.cs) usa por padrão 48 células contribuintes para iniciar um canal. [TesteContinentes.Rios.cs](TesteContinentes.Rios.cs) verifica o perfil de cada trecho e o encontro dos afluentes.

## Etapa 14 — Clima

Abra [TesteContinentes.tscn](TesteContinentes.tscn) e pressione **F6** e depois **Espaço** para ver a [temperatura final](testes/etapa-14/temperatura-42.png). Pressione **Espaço** uma vez para ver a [umidade final](testes/etapa-14/umidade-42.png). Continue para rios, fluxo, direções, lagos, litoral, altitude e retorno aos biomas. O F5 passou a usar o relevo continental na 16a.

Nas duas vistas climáticas, **C** percorre o resultado, o ruído de base, o posto desse ruído e dois campos auxiliares. Para temperatura, são o posto da altitude e o ruído de rocha. Para umidade, são o posto do fluxo e a umidade antes da evaporação. O azul escuro do oceano fica fora do cálculo. A escala é fixa e o painel informa os extremos observados. São índices sem unidade física, de −1 a 1 para temperatura final e de 0 a 1 para os demais campos.

Consulte [Clima.cs](WorldGen/Clima.cs) e [os testes](TesteContinentes.Clima.cs).

## Etapa 15 — Biomas

Abra [TesteContinentes.tscn](TesteContinentes.tscn) e pressione **F6**. O [painel](testes/etapa-15/vista-painel-42.png) mostra as contagens por classe ao lado de altitude, temperatura e umidade. A faixa clara da costa sobrepõe a cor do bioma sem mudar sua contagem. Para comparar sementes, altere Semente no nó raiz.

**Espaço** percorre biomas, temperatura, umidade, rios, fluxo, direções, lagos, litoral e altitude. **C** alterna campos climáticos, **R** destaca o percurso na vista de rios e **S** alterna saídas na vista de lagos. O F5 passou a usar o relevo continental na 16a. A [classificação](WorldGen/Biomas.cs) e as afinidades de árvores ficam no mapa global.

Com o ambiente da etapa 0 configurado em jogo, execute os comandos abaixo. O [gerador](WorldGen/Continentes.cs) mantém os campos em memória e o [diagnóstico](TesteContinentes.cs) grava a prancha na captura.

```powershell
$dir="$PWD\testes\etapa-16b"
New-Item -ItemType Directory -Force $dir | Out-Null
dotnet build --no-restore -p:UseSharedCompilation=false
if ($LASTEXITCODE) { throw "Compilação" }
foreach ($semente in 0,1,2,42) {
    & $godot --headless --log-file "$dir/seed-$semente.log" --quit-after 300 res://TesteContinentes.tscn -- --teste --hidrografia "--seed=$semente"
    if ($LASTEXITCODE) { throw $semente }
    & $godot --resolution 1080x768 --log-file "$dir/captura-$semente.log" --quit-after 300 res://TesteContinentes.tscn -- --capturar --painel "--seed=$semente"
    if ($LASTEXITCODE) { throw $semente }
}
foreach ($scene in 'Diagnostico','TesteTerreno','TesteExploracao','TesteAgua') {
    & $godot --headless --log-file "$dir/$scene.log" --quit-after 300 "res://$scene.tscn" -- --teste
    if ($LASTEXITCODE) { throw $scene }
}
```

Comparar separadamente os hashes do relevo, do litoral, dos lagos, da drenagem, dos rios, do clima e dos biomas entre seed-N.log e captura-N.log para cada semente N. [Resultados](../docs/DESEMPENHO.md).

## Etapa 16a — Relevo continental

A [fonte de colunas](WorldGen/TerrenoContinental.cs) lê o mesmo gerador do [mapa](testes/etapa-16a/mapa.png). Com a semente 42, caminhe com S para seguir o percurso de teste rumo a leste. Use 1 para ver a [janela A](testes/etapa-16a/janela-A.png), 4 para voltar, 5 para ir à [janela B](testes/etapa-16a/janela-B.png) e R durante a exploração para retornar. O mapa independente usa a semente do próprio nó. Com M a semente acompanha Terreno.tscn.

## Etapa 16b — Água continental

Com a semente 42, use F5 e 5 para ver a [costa](testes/etapa-16b/costa.png). A tecla 6 leva a uma margem seca no terço final do [rio](testes/etapa-16b/rio.png) destacado no mapa, quando disponível. Use 2 para a [vista superior](testes/etapa-16b/rio-superior.png) e 4 para retomar a exploração. O mapa abre com M ou pelo F6 em TesteContinentes.tscn. Avance três vistas a partir dos biomas para consultar os rios. R alterna o destaque nessa vista.

O [teste da rede](Terreno.Hidrografia.cs) usa a opção --hidrografia nos comandos de sementes acima. As capturas do mapa e do terreno vão para testes/etapa-16b. Os resultados da 16a são históricos.

Para reproduzir, use o ambiente da etapa 0 e execute em jogo. O modo de validação automatiza as teclas e encerra. O modo normal permanece aberto.

```powershell
$dir="$PWD\testes\etapa-16b"
New-Item -ItemType Directory -Force $dir | Out-Null
dotnet build --no-restore -p:UseSharedCompilation=false
if ($LASTEXITCODE) { throw "Compilação" }
& $godot --resolution 1152x768 --log-file "$dir/principal.log" -- --validar-16b
& $godot --headless --log-file "$dir/rapido.log" --quit-after 5000 res://TesteFluxo.tscn -- --rapido --continental
& $godot --resolution 1152x768 --disable-vsync --log-file "$dir/percurso.log" res://TesteFluxo.tscn -- --continental
```

## Etapa 16b.1 — Locomoção

No F5, use WASD para caminhar, segure Shift para acelerar e solte Shift para voltar à caminhada. Espaço conserva a direção e a velocidade horizontal do instante de saída até pousar, sujeito às colisões. Para comparar as animações, observe as botas de perfil na [caminhada](testes/etapa-16b.1/caminhada.png) e na [corrida](testes/etapa-16b.1/corrida.png). O mapa segue em M ou F6 com TesteContinentes.tscn.

Ajustes de velocidade ficam em [Corpo.cs](Exploracao/Corpo.cs) e [Terreno.cs](Terreno.cs). A trajetória dos pés e mãos fica em [Passada.cs](Figuras/Passada.cs), a postura em [Avatar.cs](Figuras/Avatar.cs) e a flexão visual da calça em [Calca.gdshader](Figuras/Calca.gdshader). As cenas de regressão da fase B usam a velocidade histórica de 6 blocos/s para conservar as posições e os instantes de referência.

Com o ambiente da etapa 0 na pasta jogo, execute os testes da cena principal, animação, colisão e percurso.

```powershell
$dir="$PWD\testes\etapa-16b.1"
New-Item -ItemType Directory -Force $dir | Out-Null
dotnet build --no-restore -p:UseSharedCompilation=false
if ($LASTEXITCODE) { throw "Compilação" }
& $godot --resolution 1152x768 --log-file "$dir/principal.log" -- --validar-locomocao
foreach ($scene in 'TesteAnimacao','TesteExploracao','TesteAgua') {
    & $godot --headless --log-file "$dir/$scene.log" "res://$scene.tscn" -- --teste
    if ($LASTEXITCODE) { throw $scene }
}
& $godot --headless --log-file "$dir/rapido.log" --quit-after 5000 res://TesteFluxo.tscn -- --rapido --continental
& $godot --resolution 1152x768 --disable-vsync --log-file "$dir/percurso.log" res://TesteFluxo.tscn -- --continental
```

## Etapa 16b.2 — Câmera

No F5, mova o mouse para girar. A câmera pode ficar [baixa](testes/etapa-16b.2/baixa.png) ou [quase vertical](testes/etapa-16b.2/superior.png). A roda aproxima ou afasta em passos de meio bloco, entre 2,4 e 9 blocos. O padrão é 4,6. A distância escolhida permanece ao alternar V e ao correr. Em espaços apertados a câmera se aproxima sem girar sozinha. A figura é ocultada quando a câmera está muito perto. Ao sair, a distância volta gradualmente.

Acompanhe o desnível caminhando e correndo com Shift. M abre o mapa, F6 continua disponível em TesteContinentes.tscn. A física aquática entrou em 16b.3. A animação e a visão aquáticas entraram em 16b.4.

Com o ambiente da etapa 0 configurado em jogo, use os comandos abaixo. O primeiro teste simula movimentos do mouse, roda e V na cena principal e grava imagens. A execução normal pelo F5 continua aberta.

```powershell
$dir="$PWD\testes\etapa-16b.2"
New-Item -ItemType Directory -Force $dir | Out-Null
dotnet build --no-restore -p:UseSharedCompilation=false
if ($LASTEXITCODE) { throw "Compilação" }
& $godot --resolution 1152x768 --log-file "$dir/principal.log" -- --validar-camera
foreach ($scene in 'TesteAnimacao','TesteExploracao','TesteAgua') {
    & $godot --headless --log-file "$dir/$scene.log" "res://$scene.tscn" -- --teste
    if ($LASTEXITCODE) { throw $scene }
}
& $godot --resolution 1152x768 --disable-vsync --log-file "$dir/percurso.log" res://TesteFluxo.tscn -- --continental
```

## Etapa 16b.3 — Física aquática

No F5, pressione 5 para visitar a costa ou 6 para ir à margem do rio destacado. Entre na água com WASD. Com um bloco de profundidade, o personagem anda mais devagar. Com dois ou mais, ele começa a nadar ao afundar 0,35 bloco. A ajuda muda quando a natação começa.

- WASD controla o deslocamento horizontal. Shift acelera.
- Segure Ctrl para mergulhar. Solte para flutuar automaticamente, mesmo depois de tocar o fundo.
- Segure Espaço para subir mais rápido. Na superfície, mova-se para a margem com Espaço para vencer um degrau de até um bloco acima da água. Procure uma margem mais baixa se houver penhasco ou teto.
- M abre o mapa e R retorna ao início. V continua alternando a câmera.

A [física](Exploracao/Corpo.cs) mantém a caixa de colisão em pé. A pose de nado e o tratamento da câmera submersa são da 16b.4. Para reproduzir os [testes](Terreno.Nado.cs) com a semente 42, execute na pasta jogo com o ambiente da etapa 0.

```powershell
$dir="$PWD\testes\etapa-16b.4"
New-Item -ItemType Directory -Force $dir | Out-Null
dotnet build --no-restore -p:UseSharedCompilation=false
if ($LASTEXITCODE) { throw "Compilação" }
& $godot --resolution 1152x768 --log-file "$dir/principal.log" -- --validar-nado
foreach ($scene in 'TesteAnimacao','TesteExploracao','TesteAgua','TesteContinentes') {
    & $godot --headless --log-file "$dir/$scene.log" "res://$scene.tscn" -- --teste
    if ($LASTEXITCODE) { throw $scene }
}
& $godot --headless --log-file "$dir/rapido.log" --quit-after 5000 res://TesteFluxo.tscn -- --rapido --continental
& $godot --resolution 1152x768 --disable-vsync --log-file "$dir/percurso.log" res://TesteFluxo.tscn -- --continental
```

## Etapa 16b.4 — Animação e visão aquática

No F5, use 5 ou 6 para chegar à margem. Entre em água profunda, pare para flutuar e nade com WASD. Shift acelera as braçadas. Segure Ctrl para mergulhar e use Espaço para subir. Compare as perspectivas com V. A câmera em terceira pessoa se aproxima no mergulho e recupera o zoom ao subir. Se estiver acima da superfície, a imagem permanece sem filtro subaquático mesmo com a figura submersa.

[Nado.cs](Figuras/Nado.cs) controla ritmo e postura. [Avatar.cs](Figuras/Avatar.cs) aplica a pose ao Modelo D sem mudar o volume físico. [Visão aquática](Terreno.VisaoAquatica.cs) combina névoa, luz ambiente e [filtro](VisaoAquatica.gdshader) atrás dos controles. Os comandos de teste da 16b.3 acima incluem as validações visuais e salvam em testes/etapa-16b.4.

## Etapa 16c — Bosques e detalhes naturais

Na semente 42, use F5 e gire a câmera para o interior da clareira. Use 6 para ver o bosque ribeirinho, 5 para a costa e R para voltar. M abre o mapa com os recortes A e B. Para o mapa independente, abra TesteContinentes.tscn e pressione F6. As setas mudam a camada manualmente.

[Floresta](WorldGen/Floresta.cs) distribui carvalhos, pinheiros, árvores mortas, pedras, tufos e arbustos. [Validação](Terreno.Bosque.cs) percorre colunas secas com a física de caminhada. Os registros das etapas passadas são históricos. Os comandos atuais de captura gravam em testes/etapa-16c.

~~~powershell
# Na pasta jogo, com $godot apontando para o executável .NET
$dir="$PWD\testes\etapa-16c"
New-Item -ItemType Directory -Force $dir | Out-Null
dotnet build
& $godot --resolution 1152x768 --log-file "$dir/principal.log" -- --validar-16c
& $godot --resolution 1080x768 --log-file "$dir/captura-42.log" res://TesteContinentes.tscn -- --capturar --painel
& $godot --resolution 1152x768 --log-file "$dir/inicio.log" res://TesteFluxo.tscn -- --inicio --continental
& $godot --resolution 1152x768 --disable-vsync --log-file "$dir/percurso.log" res://TesteFluxo.tscn -- --continental
~~~

Para regressões da cena principal, substitua --validar-16c por --validar-camera, --validar-locomocao ou --validar-nado, usando logs próprios.

## Etapa 17 — Lote e diagnóstico de quadros

Na pasta jogo, com $godot definido como acima, execute em sequência para não disputar recursos com a medição gráfica.

~~~powershell
$dir="$PWD\testes\etapa-17"
New-Item -ItemType Directory -Force $dir | Out-Null
dotnet build
& $godot --headless --log-file "$dir/direto.log" res://TesteContinentes.tscn -- --lote
& $godot --headless --log-file "$dir/inverso.log" res://TesteContinentes.tscn -- --lote --inverso
& $godot --resolution 1152x768 --log-file "$dir/inicio.log" res://TesteFluxo.tscn -- --inicio --continental
& $godot --resolution 1152x768 --disable-vsync --log-file "$dir/percurso.log" res://TesteFluxo.tscn -- --continental
~~~

[TesteContinentes.Lote.cs](TesteContinentes.Lote.cs) percorre 0 a 29 em cada processo. A segunda execução gera a janela na ordem inversa de chunks e compara os registros com direto.csv. O SHA-256 do mapa inclui relevo, litoral, lagos, drenagem, canais, clima, biomas e afinidades em ordem fixa. O segundo hash cobre os voxels instalados. As medições ficam fora da comparação. A janela do lote inclui geração das malhas e colisão na CPU. A carga gráfica é medida separadamente na semente 42.

No [painel](testes/etapa-17/painel.png), leia seis mapas por linha, da esquerda para a direita, começando em 0. As frações água e terra usam o mapa inteiro. Água reúne oceano, lago e rio. As colunas pct usam somente terra. Cada nascente inicia um trajeto até o primeiro lago, oceano ou borda, excluídos emissários. Comprimentos em células incluem trechos compartilhados por nascente. A coluna canais conta cada trecho uma vez. Áreas dos lagos em células e altitudes em blocos.

[TesteFluxo.cs](TesteFluxo.cs) guarda intervalos acima de 16,67 ms em memória e imprime após cada volta. Simulação mede o trabalho do teste antes de aguardar o sinal ProcessFrame. Espera inclui o processamento do motor entre sinais. Forçar mede a chamada extra de desenho quando necessária. Pausas do GC e envio de malhas podem estar contidos nessas parcelas e não devem ser somados ao total.

## Etapa 18a — Galeria de aparência

Abra [TesteAparencia.tscn](TesteAparencia.tscn) e pressione F6. A última página reúne os seis visuais. Use ← e → para percorrer as seis páginas estruturais. Cada linha mostra um corte. Os pares de frente e perfil mostram, da esquerda para a direita, nenhuma barba, curta e cheia. F5 continua na exploração original. A galeria não altera o personagem em jogo.

[Aparencia.cs](Figuras/Aparencia.cs) contém os modelos e as paletas por espécie. [ModeloD.cs](Figuras/ModeloD.cs) define os volumes. Para reproduzir as verificações na pasta jogo, use o executável Godot .NET em $godot.

~~~powershell
$dir="$PWD\testes\etapa-18a"
New-Item -ItemType Directory -Force $dir | Out-Null
dotnet build
& $godot --resolution 1152x768 --log-file "$dir/grade.log" res://TesteAparencia.tscn -- --teste
foreach($scene in "TesteAnimacao","TesteExploracao","TesteAgua","TesteContinentes"){
    & $godot --headless --log-file "$dir/$scene.log" "res://$scene.tscn" -- --teste
}
~~~

## Etapa 18b — Criar e testar um personagem

Abra [Criacao.tscn](Criacao.tscn) no Godot e pressione F6. A tela fica aberta até você encerrar. Selecione Manual ou um dos seis modelos. Trocar de base substitui as edições visuais e preserva o nome. As setas alteram espécie, corpo, corte, barba, olhar e vestuário. Clique nas cores para escolher pele, cabelo e íris.

Arraste o personagem para girar e use a roda para aproximar. Perfil mostra a lateral. Frente restaura o ângulo e o zoom. Digite um nome e clique em **Escolher classe**. Confira os itens e clique em **Confirmar e explorar**. Pressione **F2** para voltar à criação com as escolhas intactas. Cada teste abre uma nova exploração. Ao encerrar a cena, as escolhas são descartadas. F5 mantém a exploração original.

Apenas para o teste automatizado, que captura as telas e encerra, use na pasta jogo com $godot definido como acima.

~~~powershell
$dir="$PWD\testes\etapa-18c.1"
New-Item -ItemType Directory -Force $dir | Out-Null
dotnet build
& $godot --resolution 1152x768 --log-file "$dir/criacao.log" res://Criacao.tscn -- --validar-18c
~~~

## 18b.1 — Conferir a Silvane

Abra Criacao.tscn com F6. Selecione Patrulheiro para o corpo regular com cabelo longo e Mago para o robusto com barba cheia. Use Frente, Perfil e arraste para conferir a nuca. A alteração de ModeloD.cs vale também para a criação manual. O pivô da cabeça já acompanha a medida Pescoco. F5 continua abrindo a exploração original.

Para repetir o teste de Criacao.Teste.cs, use o comando atualizado da 18b com --validar-18c. A subpasta antes guarda as referências anteriores à mudança. A revisão da corrida é descrita em 18b.3.

## 18b.2 — Laboratório de animações

Abra [Laboratorio.tscn](Laboratorio.tscn) e pressione F6. A cena permanece aberta e começa com o Patrulheiro de perfil a 0,5×. À esquerda fica a caminhada anterior e à direita a nova. Escolha modelo, vista, movimento e velocidade nos menus. Na 18b.2 a corrida era a mesma nos dois lados. A 18b.3 passou a comparar também a corrida.

Espaço pausa ou continua. As setas percorrem intervalos de 1/60 s. Arraste a barra ou clique em 0%, 25%, 50% e 75% para examinar os contatos e passagens. F5 mantém a exploração com a nova caminhada. A criação pelo F6 em Criacao.tscn também usa a nova caminhada ao testar no mundo.

Testes automáticos na pasta jogo, com $godot definido como acima.

~~~powershell
$dir="$PWD\testes\etapa-18b.2"
New-Item -ItemType Directory -Force $dir | Out-Null
dotnet build
& $godot --resolution 1152x768 --log-file "$dir/lab.log" res://Laboratorio.tscn -- --validar-18b3
& $godot --resolution 1152x768 --log-file "$dir/f5.log" -- --validar-locomocao
& $godot --headless --log-file "$dir/TesteAnimacao.log" res://TesteAnimacao.tscn -- --teste
~~~

## 18b.3 — Corrida e transições

No F5, caminhe com WASD e mantenha Shift para correr. Solte apenas Shift para voltar à caminhada. No F6, abra [Laboratorio.tscn](Laboratorio.tscn). O laboratório inicia na corrida do Patrulheiro de perfil a 0,5×. À esquerda fica a animação original, à direita a atual. Os ciclos isolados usam a mesma fase nos dois lados para facilitar a comparação. O modo Transições simula quatro segundos com os mesmos comandos, permitindo que cada lado avance no próprio ritmo. Pause com Espaço e use as setas para inspecionar a troca de velocidade.

Para testar cada visual no mundo, abra Criacao.tscn pelo F6, dê um nome, escolha o visual e selecione a classe e confirme a exploração. F2 volta à criação.

Na pasta jogo, com o executável .NET em $godot, execute os testes em sequência.

~~~powershell
$dir="$PWD\testes\etapa-18b.3"
New-Item -ItemType Directory -Force $dir | Out-Null
dotnet build
& $godot --resolution 1152x768 --log-file "$dir/lab.log" res://Laboratorio.tscn -- --validar-18b3
foreach($tipo in "locomocao","camera","nado"){
    & $godot --resolution 1152x768 --log-file "$dir/$tipo.log" -- "--validar-$tipo"
}
& $godot --resolution 1152x768 --disable-vsync --log-file "$dir/percurso.log" res://TesteFluxo.tscn -- --continental
~~~

## 18c — Classe e equipamento

Abra Criacao.tscn com F6. Escolha um modelo ou use Manual, dê um nome e avance em **Escolher classe**. Aventureiro vem selecionado na primeira vez. Experimente o modelo Mago com a classe Patrulheiro para ver o arco sobre o manto roxo. **Voltar à aparência** mantém a classe. **Confirmar e explorar** usa o conjunto exibido. F2 retorna à seleção de classe. F5 continua abrindo a exploração original.

O comando de teste da 18b com --validar-18c verifica os 36 pares e três entradas no mundo. As evidências originais ficam em testes/etapa-18c.

## 18c.1 — Repouso

Abra Criacao.tscn pelo F6, informe o nome e avance para a classe. Compare Frente e Perfil e arraste para observar o cabo em perspectiva. No Ladino, confira a diferença de altura entre as adagas. No Paladino, observe o escudo à frente. O teste --validar-18c grava em testes/etapa-18c.1 e confere os encaixes e a distância das malhas ao chão em repouso. A comparação com equipamento está na 18c.2.

## 18c.2 — Equipamentos em movimento

Abra Laboratorio.tscn com F6. A aparência inicial é Patrulheiro, com classe Ladino. Escolha aparência e classe independentemente. À esquerda estão as mãos livres e à direita o conjunto escolhido. Sem equipamento recupera a comparação antiga nos modos terrestres da 18b.3.

Use Perfil para conferir o balanço e Mochila para acompanhar a guarda dos itens na natação. Experimente 0,1×, Espaço para pausar, setas para avançar ou voltar e a barra para rever a entrada e a saída. O salto é uma demonstração de pose com elevação simulada. Para explorar com equipamento use Criacao.tscn pelo F6. F5 mantém a exploração direta.

Testes automáticos na pasta jogo com $godot definido acima.

~~~powershell
$dir="$PWD\testes\etapa-18c.2"
New-Item -ItemType Directory -Force $dir | Out-Null
dotnet build
& $godot --resolution 1152x768 --log-file "$dir/lab.log" res://Laboratorio.tscn -- --validar-18c2
& $godot --resolution 1152x768 --log-file "$dir/criacao.log" res://Criacao.tscn -- --validar-18c --validar-18c2
~~~

## 19 — Examinar

Abra a exploração com F5 ou confirme um personagem em Criacao.tscn pelo F6. Na semente 42, avance alguns passos em direção ao arbusto à frente. Mire com o mouse. O ponto fica à direita do personagem em terceira pessoa e no centro em primeira (V). Quando o ponto ficar dourado e aparecer o nome, pressione E. A leitura exibe tipo, X, Y e altitude do bloco por 2,5 segundos. Sem alvo, E orienta a se aproximar. Mapa, vistas de inspeção e cursor livre suspendem a interação. A roda continua ajustando o zoom.

Teste automático na pasta jogo com a variável $godot definida acima.

~~~powershell
$dir="$PWD\testes\etapa-19"
New-Item -ItemType Directory -Force $dir | Out-Null
dotnet build
& $godot --resolution 1152x768 --log-file "$dir/interacao.log" -- --validar-19
~~~

## 20 — Inventário e coleta

No F5, caminhe alguns passos em direção ao arbusto inicial da semente 42. Mire na planta até aparecer F Coletar. F colhe uma fruta do arbusto ou uma erva de um tufo de grama. E mantém o exame. A planta continua na paisagem com a indicação Já colhida. Cada fonte rende uma unidade por exploração. Ao chegar a 20 do mesmo recurso, consuma uma unidade antes de tentar novamente.

I abre o inventário e suspende o movimento. Clique em Consumir 1 para remover uma unidade da pilha. O consumo ainda não concede atributos. I, Esc ou Voltar à exploração fecham a janela. R reposiciona o personagem e mantém o conteúdo.

Sem partida salva, o F5 começa com mãos livres. Para conferir itens equipados, abra Criacao.tscn pelo F6, confirme uma classe e use I. Ladino mostra duas adagas. Paladino mostra espada e escudo. Voltar por F2 e confirmar outra exploração cria uma nova sessão. A partir da etapa 23 use P para salvar antes de voltar.

Testes na pasta jogo com $godot definido acima.

~~~powershell
$dir="$PWD\testes\etapa-20"
New-Item -ItemType Directory -Force $dir | Out-Null
dotnet build
& $godot --resolution 1152x768 --log-file "$dir/inventario.log" -- --validar-20
& $godot --resolution 1152x768 --log-file "$dir/criacao.log" res://Criacao.tscn -- --validar-18c --validar-18c2 --validar-itens
~~~

## 21 — Brumelo

Pressione F5 com a semente 42. Olhe para a direita do personagem, um bloco abaixo da clareira inicial. Aguarde dois segundos para observar o passeio. Aproxime-se a menos de 3,1 blocos para ver o Brumelo erguer as orelhas, olhar para você e tentar fugir. Afaste-se para vê-lo retomar a rota. V ajuda a observar de perto. Antes do vínculo, R restaura a posição inicial de ambos. Mapa e inventário suspendem a simulação.

Existe um exemplar perto da partida quando há trecho seco e plano disponível. Ele evita água e desníveis. O contato com o jogador é lateral. A criatura não oferece itens ou combate.

Testes na pasta jogo, com $godot definido acima.

~~~powershell
$dir="$PWD\testes\etapa-21"
New-Item -ItemType Directory -Force $dir | Out-Null
dotnet build
& $godot --resolution 1152x768 --log-file "$dir/brumelo.log" -- --validar-21
& $godot --resolution 1152x768 --log-file "$dir/inventario.log" -- --validar-20 --regressao-21
~~~

## 22 — Um amigo na floresta

No F5 com semente 42, caminhe até o Brumelo à direita. Quando descobrir que ele gosta de frutas, mire em um arbusto próximo com o mouse e pressione F. A câmera em primeira pessoa (V) pode facilitar a mira. Guarde a fruta para o Brumelo. Volte a até 3,2 blocos dele, sem barreira, e pressione G. Também vale colher antes de encontrá-lo. O pet recebe um lenço e acompanha você. Use P para manter o vínculo ao reabrir o jogo.

Teste na pasta jogo com $godot definido acima.

~~~powershell
$dir="$PWD\testes\etapa-22"
New-Item -ItemType Directory -Force $dir | Out-Null
dotnet build
& $godot --resolution 1152x768 --log-file "$dir/amizade.log" -- --validar-22
~~~

## 23 — Salvar e continuar

1. Abra o projeto pelo F5. Se não houver gravação, a exploração começa na semente configurada (42 por padrão). Para criar outro personagem, abra Criacao.tscn pelo F6 e confirme a aparência e a classe.
2. Pressione P enquanto explora ou clique em Salvar partida no inventário (I). Espere a mensagem Partida salva antes de encerrar. O salvamento é manual. R apenas reposiciona o jogador.
3. Encerre e pressione F5. A cena principal retoma a última gravação. Confira o nome, a classe e os itens com I. F2 permanece exclusivo da cena de criação.
4. Há um espaço local em user://partida.json. No editor, abra a pasta de dados do usuário pelo menu Projeto. Ao salvar outra partida, confirme com P em até quatro segundos para substituir a anterior. Para manter ambas, copie a anterior para outro local antes.
5. Versões incompatíveis e arquivos inválidos produzem aviso e ficam protegidos. Para iniciar de novo sem perder o original, feche o jogo e mova o arquivo para uma pasta de backup.

Testes isolados em testes/etapa-23. Use dois processos consecutivos na pasta jogo, com $godot definido acima.

~~~powershell
$dir="$PWD\testes\etapa-23"
New-Item -ItemType Directory -Force $dir | Out-Null
dotnet build
& $godot --resolution 1152x768 --log-file "$dir/gravar.log" res://Criacao.tscn -- --gravar-23
& $godot --resolution 1152x768 --log-file "$dir/carregar.log" -- --carregar-23
$json=Get-Content "$dir/partida.json" -Raw -Encoding utf8
foreach($caso in 'Gerador','Formato','Corrompido'){
$alterado=if($caso -eq 'Corrompido'){'{'}else{$json -replace ('"{0}": [0-9]+' -f $caso),('"{0}": 999' -f $caso)}
[IO.File]::WriteAllText("$dir/incompativel.json",$alterado)
& $godot --resolution 1152x768 --log-file "$dir/$caso.log" -- --incompativel-23
if($LASTEXITCODE){exit 1}
}
~~~

O primeiro processo completa a missão pelo fluxo de criação e acrescenta uma erva de controle para comparar quantidades. O segundo verifica a restauração na cena principal. Os demais comparam os bytes antes e depois de duas tentativas de gravar sobre o arquivo incompatível.

## 24 · Primeiro povoado

F5 abre a exploração ou retoma a partida. R retorna à clareira. Gire até a seta apontar para cima e siga a estrada até a praça. Na semente 42 são 35 blocos até a praça da Vila Cedro. Entre pela porta aberta sob o telhado azul e olhe para Nara junto ao balcão. E conversa, V facilita a visão interna, P salva. As quatro casas laterais também permitem entrar e sair. Nara orienta conforme a fruta e o vínculo do Brumelo. A conversa não concede nem consome itens.

Na etapa 24, gerador 2. Partidas do gerador 1 recebem o povoado ao carregar e uma cópia .v1.bak ao salvar. Posições antigas sobre a área reservada são transferidas para a praça. Para reproduzir os testes na pasta jogo, o modo legado requer a gravação original da etapa 23.

~~~powershell
$dir="$PWD\testes\etapa-24"
New-Item -ItemType Directory -Force $dir | Out-Null
dotnet build
& $godot --resolution 1152x768 --log-file "$dir/vila.log" -- --validar-24
& $godot --resolution 1152x768 --log-file "$dir/retorno.log" -- --retomar-24
& $godot --resolution 1152x768 --log-file "$dir/legado.log" -- --validar-24 --legado-24
& $godot --resolution 1152x768 --log-file "$dir/volta.log" -- --retomar-24 --legado-24
& $godot --resolution 1152x768 --log-file "$dir/missao.log" -- --validar-22 --regressao-24
& $godot --resolution 1152x768 --disable-vsync --log-file "$dir/inicio.log" res://TesteFluxo.tscn -- --continental --vila --inicio
& $godot --resolution 1152x768 --disable-vsync --log-file "$dir/fluxo.log" res://TesteFluxo.tscn -- --continental --vila
~~~

## Fase D.1 · estudos de ambiente

A [ficha de assets](../docs/etapas/D.1.md) inclui o importador de arquivos `.vox` originais e o laboratório da 24b. A integração pelo F5 está ativa desde a 24f. O projeto atual continua com os controles e requisitos da 24. Nenhuma instalação adicional é necessária nesta etapa.

### 24a · Comparação de escala

Abrir [conjunto](testes/etapa-24a/conjunto.png), [frente](testes/etapa-24a/frente.png), [perfil](testes/etapa-24a/perfil.png), [distância](testes/etapa-24a/distancia.png), [larguras](testes/etapa-24a/largura.png), [resoluções](testes/etapa-24a/camas.png) e [coleta](testes/etapa-24a/coleta.png). Para reproduzir, na pasta jogo após compilar, executar `& $godot --resolution 1152x768 res://Estudo24a.tscn`. A cena gera sete PNGs e encerra. As imagens ficam disponíveis em testes/etapa-24a.

As grades de 8 e 16 voxels por bloco pertencem somente ao estudo. F5 mantém o mundo da etapa 24. A [direção artística](../docs/DIRECAO-ARTISTICA.md#24a--escala-do-ambiente) registra dimensões, pivôs e folgas propostas.

### 24b · Laboratório voxel

1. Compile o projeto .NET. Em uma cópia nova, execute `dotnet build` na pasta jogo antes de abrir o editor. Se já estava aberto sem a DLL, reabra e confira **Projeto → Configurações do projeto → Plugins → Aetherwild VOX**.
2. Abra [LaboratorioVox.tscn](LaboratorioVox.tscn) e pressione **F6**. A cena fica aberta. F5 continua abrindo a exploração.
3. Escolha o barco ou foguete na lista ou use ← →. Arraste com o botão esquerdo para girar, use a roda para zoom e Espaço para enquadrar. G alterna a grade de um bloco e a régua verde com oito divisões. C mostra a caixa de colisão dourada do laboratório.
4. Para testar arte própria, salve um volume estático do MagicaVoxel em `res://Assets/` ou subpasta. Volte ao editor, selecione o arquivo, ajuste **Voxels por bloco** para 8 ou 16 no painel de importação e clique em **Reimportar**. Após a importação, pressione R no laboratório para reler o catálogo e o recurso. R não executa o importador. Em caso de erro, confira o painel Saída e a [lista de limites](../docs/ARQUITETURA.md#24b--importação-vox).
5. Para reutilizar a malha, carregue o caminho original, por exemplo `GD.Load<ArrayMesh>("res://Assets/Controles/Barco.vox")`. Versione o arquivo .vox e seu .import. O cache .godot fica local.

Os dois modelos de controle foram criados em código para verificar o formato. A execução normal não requer o MagicaVoxel. Para repetir a validação automática com os controles originais, use os comandos abaixo na pasta jogo. Somente o modo de teste encerra a cena após as verificações.

~~~powershell
dotnet build
& $godot --headless --import
& $godot --resolution 1152x768 res://LaboratorioVox.tscn -- --validar-24b
~~~

### 24c · Mobília

Abra [LaboratorioVox.tscn](LaboratorioVox.tscn) com F6. Selecione Furniture/Bed_Wood_01.vox para ver a cama turquesa. Use ← → ou o menu para selecionar as peças de [Furniture](Assets/Furniture/). D mostra o Modelo D na mesma escala. C mostra a caixa de colisão proposta, G a régua. A altura indicada na tela é a da malha, incluindo a cabeceira.

Os arquivos .vox são fontes editáveis originais. O código 01 corresponde ao conjunto de madeira clara e turquesa, 02 ao de madeira escura e vermelho. A cama de 2 × 3 usa a geometria aprovada na 24a. As medidas e referências estão na [direção artística](../docs/DIRECAO-ARTISTICA.md#24c--mobília). O F5 usa os modelos da 24c.

Para repetir as verificações após compilar e importar, execute na pasta jogo `& $godot --resolution 1152x768 --log-file "$PWD/testes/etapa-24c/moveis.log" res://LaboratorioVox.tscn -- --validar-24c`. O modo de teste grava as capturas e encerra. Na execução normal a janela permanece aberta.

### 24d · Natureza

Abra [LaboratorioVox.tscn](LaboratorioVox.tscn) com F6. A seleção inicial é o arbusto vermelho. Escolha os [modelos naturais](Assets/Nature/) pelo menu ou com ← →. Use F para alternar o estado dos arbustos e ervas. V fixa a vista frontal a quatro blocos. Pressione V novamente para voltar ao giro, zoom e comparação com o Modelo D (D). Trocar de peça ou atualizar com R restaura a versão disponível. Os modelos _Picked não aparecem separadamente.

O laboratório não dá itens e não acessa a partida. Na pasta jogo, após compilar e importar, o teste automatizado é `& $godot --resolution 1152x768 --log-file "$PWD/testes/etapa-24d/natureza.log" res://LaboratorioVox.tscn -- --validar-24d`. Para regressões do laboratório, use --validar-24b ou --validar-24c com --regressao-24d para separar as capturas.

A [fase D.2](../docs/etapas/D.2.md) começou pela comparação visual da 24h.

### 24e · Fachada

Após compilar e importar, abra [Fachada.tscn](Fachada.tscn) com F6. Também é possível abrir [LaboratorioVox.tscn](LaboratorioVox.tscn) e pressionar A. As duas cenas ficam abertas até sair ou alternar a vista.

| Controle da fachada | Ação |
|---|---|
| 1, 2 ou 3 | Escolher largura de 7, 9 ou 11 blocos e voltar ao ponto inicial |
| Espaço | Atravessar a entrada com o Modelo D ou inverter o sentido |
| L | Alternar as três luminárias |
| Arrastar, roda e R | Girar, aproximar e restaurar o enquadramento |
| A | Voltar ao catálogo para inspecionar as peças em Architecture |

As portas permanecem abertas. Gire a câmera para ver o outro lado depois de atravessar. O estudo não altera a vila do F5. Para reproduzir a validação automatizada, execute na pasta jogo após compilar e importar `& $godot --resolution 1152x768 --log-file "$PWD/testes/etapa-24e/fachada.log" res://LaboratorioVox.tscn -- --validar-24e`.

### 24f · Mundo procedural

Use F5 e siga a indicação do povoado. Entre pelas portas abertas e use E para conversar com Nara. Perto do início, mire nas frutas, use F para colher e P para salvar. Reabra pelo F5 e use G perto do Brumelo para oferecer a fruta. O gerador 3 lê os geradores 1 e 2 e guarda uma cópia da versão antiga ao atualizar o arquivo.

Para repetir a validação, execute a cena principal em processos sucessivos com os argumentos abaixo após o executável do Godot .NET, na pasta jogo. Cada par usa uma partida isolada em `testes/etapa-24f`. O último requer `testes/etapa-24/legado.json`.

```text
-- --24f --validar-24
-- --24f --retomar-24
-- --24f --validar-22
-- --24f --validar-22 --continuar-24f
-- --24f --retomar-24 --legado-24
-- --24f --retomar-24 --legado-24 --continuar-24f
```

### 24g · Desempenho dos assets

Compile a solução .NET e abra o projeto no editor para atualizar o cache do importador VOX v1. Se o laboratório indicar uma versão antiga, selecione os arquivos .vox em Assets e use Reimportar. No F5, siga a indicação até o povoado. Para inspecionar as peças, abra LaboratorioVox.tscn e use F6. A contagem de faces agora reflete a malha compactada.

Para reproduzir na pasta jogo com $godot apontando para o executável .NET, execute uma linha de cada vez. O teste da cena principal usa a semente 42 sem ler a partida pessoal. As séries longas levam cerca de três minutos cada. O controle compara dez segundos normais com dez segundos de desenho forçado em repouso. O modo rápido gera capturas e serve somente para conferência funcional.

```powershell
& $godot --resolution 1152x768 --disable-vsync -- --validar-24g --controle-24g
& $godot --resolution 1152x768 --disable-vsync -- --validar-24g --rapido
& $godot --resolution 1152x768 --disable-vsync -- --validar-24g
& $godot --resolution 1152x768 --disable-vsync res://TesteFluxo.tscn -- --continental --vila --24g --inicio
& $godot --resolution 1152x768 --disable-vsync res://TesteFluxo.tscn -- --continental --vila --24g
& $godot --resolution 1152x768 res://LaboratorioVox.tscn -- --validar-24g
```

Use também --24g junto dos argumentos das regressões 24b a 24f para manter as capturas e partidas em testes/etapa-24g. Para reproduzir a referência original, use uma cópia isolada do commit 17fe436 com Terreno.Perfil.cs e a chamada a PerfilVila em Terreno._Ready após Mostrar(-1). O método parcial de contagem é omitido quando o catálogo ainda não existe.

### 24h · Comparação visual

Na versão da 24h, J alternava A (referência da 24g), B (vibrante, escolhida) e C (suave). Na 24i, J continua alternando a cor, agora sobre a iluminação nova. Use V para trocar a câmera e 6 para ver a margem. M e F6 mantêm suas funções. [Comparação lado a lado](testes/etapa-24h/comparacao.png).

Para repetir a série histórica, use o commit 4e849bf na pasta jogo com Godot .NET, um processo por vez. O primeiro comando registra vistas com câmera fixa na semente 42 sem ler o save. As outras linhas repetem o percurso da 24g três vezes por opção.

```powershell
& $godot --resolution 1152x768 --disable-vsync -- --validar-24h
& $godot --resolution 1152x768 --disable-vsync -- --validar-24g
& $godot --resolution 1152x768 --disable-vsync -- --validar-24g --vibrante
& $godot --resolution 1152x768 --disable-vsync -- --validar-24g --suave
```

### 24i · Sol e sombras no F5

A exploração inicia em **B · Vibrante**. Pressione **K** para alternar o alcance das sombras solares entre 24, 48 e desligado. J mantém a comparação de cor B → C → A → B sem mudar as sombras. Para ver o contato com as botas, gire a câmera no início. Siga a indicação até o povoado, entre no quarto ou pressione 6 para observar a margem. As opções de teste duram até sair do jogo. Não alteram a partida.

Para repetir a [validação](../docs/etapas/D.2.md#24i--validação), execute na pasta jogo em processos separados. O primeiro comando usa a cena principal com a semente 42 e testa K. Os demais usam o percurso da 24g com a iluminação atual.

```powershell
& $godot --resolution 1152x768 --disable-vsync -- --validar-24i
& $godot --resolution 1152x768 --disable-vsync -- --validar-24g --sem-sombras
& $godot --resolution 1152x768 --disable-vsync -- --validar-24g
& $godot --resolution 1152x768 --disable-vsync -- --validar-24g --sol-48
```

### 24j · Oclusão ambiente e sombras de contato

No F5, pressione **O** para comparar o modo completo inicial com o modo leve. O modo leve preserva a oclusão nos vértices e as sombras solares. O completo acrescenta o contato junto ao piso. Observe as botas no início, as pedras e plantas na margem com 6 e os pés dos móveis no povoado. K controla o alcance solar e J continua alternando as cores. As escolhas duram até sair.

Para reproduzir os [testes](../docs/etapas/D.2.md#24j--validação) na pasta jogo, execute cada linha em um processo separado. O teste visual usa a cena do F5 na semente 42 com a mesma câmera nos dois modos e no ensaio isolado do SSAO nativo. Os percursos de desempenho usam três voltas de 60 segundos por modo.

```powershell
& $godot --headless res://TesteGrade.tscn -- --teste
& $godot --resolution 1152x768 --disable-vsync -- --validar-24j
& $godot --resolution 1152x768 --disable-vsync -- --validar-24g --sem-contato
& $godot --resolution 1152x768 --disable-vsync -- --validar-24g
& $godot --resolution 1152x768 --disable-vsync -- --validar-24g --ssao-24j
```

### Triagem curta de rotina

Na pasta jogo use `& $godot --resolution 1152x768 --max-fps 60 -- --validar-24g --triagem`. São 3.600 passos em 600 quadros sem capturas. Verifica o trajeto, as instâncias, a fila e o hash de retorno. Registra até cinco exemplos de pausas acima de 33,34 ms. O limite vale apenas para o teste. Reserve as séries longas acima para medições completas.

## 24k · Água e vento

No F5, tecla 6 na seed 42 para observar o rio e as copas. Entre na água, mergulhe com Ctrl e suba com Espaço. Confira o balanço dos arbustos antes e depois de colher com F.

Na cena principal, passe após `--` os argumentos `--24k --validar-nado`, depois `--24k --24f --validar-22` e repita este último com `--continuar-24f` para verificar a partida isolada em `testes/etapa-24k/`. Para a triagem curta use `--validar-24g --triagem`.

## 24l · Céu e horizonte

Os alcances da 24l foram substituídos pelos perfis da 24l.1. Use **5** para visitar a costa, **6** para o rio e **R** para retornar. Olhe acima da linha do horizonte para ver as nuvens. O alcance vale durante a sessão. A simulação mantém 16 chunks.

Na cena principal, use `-- --validar-24l` para comparar as vistas, `-- --24l --validar-nado` para conferir a névoa subaquática e `-- --validar-24g --triagem` para o percurso curto.

## 24l.1 · Níveis de detalhe

**F5** inicia em Equilibrada. **H** alterna para Alta, Ultra, Econômica e volta à Equilibrada. A partir da 24n, H salva a preferência. Distâncias em blocos para a paisagem simplificada, limitadas pela borda do mapa.

| Perfil | Terreno | Árvores | Construções | Vegetação baixa |
|---|---:|---:|---:|---:|
| Econômica | 192 | 96 | 128 | 48 |
| Equilibrada | 320 | 160 | 224 | 64 |
| Alta | 512 | 256 | 384 | 96 |
| Ultra | 768 | 384 | 512 | 128 |

Os 16 chunks instalados continuam com vegetação completa. O comando `-- --validar-24l` agora grava as vistas da 24l.1. A triagem curta continua em `-- --validar-24g --triagem`.

## 24m · Cor e brilho

F5 abre com a direção Vibrante e brilho seletivo ligado. **B** alterna só o brilho nos estilos Vibrante e Suave. **J** percorre Suave, Original e Vibrante a partir do padrão. Original exibe a cena sem o filtro de cor e brilho. O brilho diminui durante o mergulho e retorna ao sair da água. A partir da 24n, os atalhos salvam as preferências.

Na cena principal, use `-- --validar-24m` para as vistas comparativas e `-- --validar-24g --triagem` para o percurso curto.

## 24n · Configurações gráficas

Na exploração pelo F5, abra **F3**. Ajuste antisserrilhamento 3D (desligado, MSAA 2×, 4× ou 8×), sombras solares, distância, cor, brilho e contato. **Aplicar** grava e fecha. **Padrões** seleciona MSAA 2×, sombras de 24 blocos, horizonte Equilibrada, Vibrante, brilho ligado e contato completo. Confirme com Aplicar. **Cancelar**, Esc ou F3 descartam as edições. O estilo Original desativa o controle de brilho.

H, K, J, B e O continuam disponíveis e gravam imediatamente. As opções ficam em `user://graficos.cfg`, compartilhadas pelas partidas. O teste isolado usa `-- --validar-24n` e depois `-- --validar-24n --retomar-24n` em outro processo. Para comparar os giros, use `--disable-vsync` antes de `--` na primeira execução.

## 24o · Perfis gráficos

No F5, abra **F3 → Qualidade**. Escolha um perfil e clique em **Aplicar**. O estilo de cor é independente. Ajustes individuais fora das combinações abaixo aparecem como Personalizado. Padrões restaura Médio e Vibrante. O alcance é o limite do terreno simplificado. A área com todos os detalhes continua em 128 × 128 blocos.

| Perfil | MSAA | Sol | Terreno | Brilho | Contato |
|---|---|---|---|---|---|
| Baixo | Desligado | Sem sombras | 192 | Desligado | Leve |
| Médio | 2× | 24 | 320 | Ligado | Completo |
| Alto | 4× | 48 | 512 | Ligado | Completo |
| Ultra | 8× | 48 | 768 | Ligado | Completo |

`-- --validar-24o` percorre a rota curta da 24g uma vez por perfil. A repetição isolada do Baixo usa `-- --validar-24g --triagem --baixo-24o`. Depois da comparação, usar `-- --validar-22 --24f --24o` e repetir com `--continuar-24f` para testar a partida com o Ultra salvo na pasta de ensaio.

## Planejamento após a 24o

A [D.3](../docs/etapas/D.3.md) usa F5, a margem da Vila Cedro e os perfis do F3 como referência. A [D.4](../docs/etapas/D.4.md) comparará a exploração com [Laboratorio.tscn](Laboratorio.tscn) aberto pelo F6. O planejamento não acrescenta comandos, ações, perfis nem campos à partida.

## 24p e 24q · Vila e água distantes

No F5, compare Médio e Ultra pelo F3 na margem voltada para a Vila Cedro. Aproxime-se até entrar na casa do telhado azul. Use 5 para a costa e 6 para o rio. Controles e partida permanecem iguais.

Na cena principal, usar `-- --validar-24pq` para as vistas, `-- --validar-24 --24f --24pq` para o percurso da vila, `-- --validar-nado --24pq` para a água e `-- --validar-24g --triagem` para a rota curta. [Resultados](../docs/etapas/D.3.md#validação-conjunta).

## 24r e 24s · Terreno e vegetação distantes

No F5, atravesse a margem em direção à vila e alterne os alcances com H. Compare degraus, caminho e bases das árvores. Use 5 para observar a costa. Na cena principal, use `-- --validar-24rs` para vistas, `-- --validar-24pq --24rs` para a água e `-- --validar-22 --24f --24rs` para coleta. Repita o último com `--continuar-24f` para conferir a retomada. [Resultados](../docs/etapas/D.3.md#24r-e-24s).

## 24t · Detalhe e horizonte

No F5, abra F3 e aplique um perfil ou use H. O primeiro número é o raio de detalhe em blocos. O segundo é o alcance da paisagem simplificada. Aguarde o carregamento progressivo antes de comparar. O Ultra usa 224 / 768. Colisão e coleta continuam locais.

Na cena principal, use `-- --validar-24t` para a [comparação dos quatro alcances](../docs/etapas/D.3.md#24t) em configuração isolada. Para a rota curta, use `-- --validar-24g --triagem`.

## 24u · Travessias

No F5, aproxime-se da Vila Cedro e vire a câmera enquanto anda de volta. Para reproduzir a [travessia com inversões](../docs/etapas/D.3.md#24u), use `-- --validar-24u` na cena principal. Para medir separadamente os piores quadros por trecho, use `-- --validar-24g --triagem --24u`.

## 24v · Regressão da paisagem

Executar a cena do F5 com os argumentos abaixo, uma linha por processo e na ordem indicada. O sinalizador `--24v` separa configurações, partidas e imagens em `res://testes/etapa-24v/`. A comparação termina com Ultra salvo. Os testes de retomada verificam esse perfil. O último comando mede o Baixo em processo independente, sem carregar as preferências do usuário.

```text
-- --validar-24t --24v
-- --validar-24o --24u --24v
-- --retomar-24 --legado-24 --24f --24v
-- --retomar-24 --legado-24 --24f --continuar-24f --24v
-- --validar-24 --24f --24v
-- --retomar-24 --24f --24v
-- --validar-24pq --24v
-- --validar-nado --24v
-- --validar-24g --triagem --baixo-24o --24u
```

[Critérios e resultados](../docs/etapas/D.3.md#24v) e [medições](../docs/DESEMPENHO.md#24v).

## 24w

Para observar a referência, use F5 e percorra a rua central da Vila Cedro com W e depois W + Shift. Abra Laboratorio.tscn pelo F6, selecione a classe Paladino e compare mãos livres com espada e escudo em Perfil e Costas. Pause em 0%, 25% e 50%.

Para reproduzir os testes, passe `-- --validar-24w` separadamente à cena principal e a Laboratorio.tscn. Use 1152 × 768. [Relatório e limites](../docs/etapas/D.4.md#24w).

## 24x · Comparação de passadas

- F5 começa em A. Use T durante a exploração para alternar A (atual), B (moderada) e C (longa). Caminhe com W e corra com Shift. A escolha é temporária e não altera a partida.
- F6 com Laboratorio.tscn começa em A à esquerda e B à direita. Selecione Caminhada ou Corrida, Perfil ou Costas, e use T ou o botão para alternar. Em B e C, a referência usa a mesma aparência e o mesmo equipamento. Ao voltar para A, o laboratório recupera a comparação anterior com mãos livres ou caminhada antiga.
- Em reprodução, as fases avançam no mesmo intervalo de tempo. Os botões de porcentagem e a barra alinham as fases para comparar poses. Use Espaço para pausar e as setas para avançar ou retroceder. A velocidade do laboratório é a da reprodução. As métricas indicam o ritmo real a 1×.
- Para repetir os testes em 1152 × 768, passe `-- --validar-24x` à cena principal e depois ao laboratório. [Resultados](../docs/etapas/D.4.md#24x).

## 24x.1 · Corrida A e D

Registro histórico da comparação, substituída pela 24y. No F5, use W e Shift em piso seco e T para alternar entre A (8 blocos/s) e D (11 blocos/s). A sessão começa em A. A caminhada permanece em 4 blocos/s. Nenhuma escolha é gravada.

Abra Laboratorio.tscn com F6. Em Corrida, use Perfil e reprodução 1× para comparar A à esquerda e D à direita. Pause e examine a passagem e a suspensão. A câmera do laboratório é fixa, então a velocidade de deslocamento deve ser avaliada no F5. Em Caminhada as duas poses coincidem. T alterna entre a comparação e a vista original do laboratório.

Para reproduzir, passe `-- --validar-24x.1` à cena principal e ao laboratório em processos separados, a 1152 × 768. [Critérios e medições](../docs/etapas/D.4.md#24x1).

## 24y

No F5, use WASD para a caminhada A e segure Shift para a corrida D. O seletor de passadas T foi retirado da exploração. Abra Laboratorio.tscn com F6 para ver o movimento e comparar mãos livres e equipamento. A escolha não depende da classe.

Para reproduzir os [testes](../docs/etapas/D.4.md#24y), crie a pasta `res://testes/etapa-24y/` se ausente e passe separadamente à cena principal `-- --validar-locomocao --24y`, `-- --validar-camera --24y` e `-- --validar-nado --24y`. No laboratório use `-- --validar-24y`.

## 24z

[Controles e prioridades](../docs/etapas/D.4.md#24z). Para repetir a verificação com a exploração ativa no F5, use I → M → Esc, F3 → I → Esc e M → Espaço → M. O cursor deve voltar ao jogo ao fim de cada sequência. Esc libera o cursor. Abra `Laboratorio.tscn` com F6 e pressione Espaço, Espaço, → e ←. O botão deve indicar Continuar, Pausar, Continuar e Continuar.

## 24z.1

[Resultados da revisão](../docs/etapas/D.4.md#24z1). Para repetir sem substituir evidências, use uma cópia compilada e importada do projeto com pastas vazias em `testes/etapa-23` e `testes/etapa-24y`. Execute cada caso em processo separado a 1152 × 768 com `--max-fps 60`. Passe os argumentos da tabela depois de `--`.

| Cena | Argumentos |
|---|---|
| Criacao.tscn | `--gravar-23` |
| Terreno.tscn | `--carregar-23` |
| Terreno.tscn | `--validar-locomocao --24y` |
| Terreno.tscn | `--validar-camera --24y` |
| Laboratorio.tscn | `--validar-24y` |

## Bloco 1

[25a a 25f](../docs/etapas/E.1.md) em validação pelo autor. Use a execução normal sem argumentos de teste.

1. **F5.** Clique para capturar o cursor se necessário. T coloca o personagem na praça de frente para o boneco e zera a contagem. A espada é emprestada se a classe não tiver uma. R volta ao início e restaura o equipamento. Evite P durante o ensaio se quiser preservar a posição salva.
2. **Acerto e erro.** Clique esquerdo uma vez e espere o fim do golpe. O tecido deve clarear e contar um acerto. Segurar não repete. Afaste-se alguns passos e confira se o contador permanece igual. Esc e o primeiro clique de recaptura não devem atacar.
3. **Movimento.** T para reiniciar. Compare Y com e sem assistência, mirando um pouco ao lado. Ataque andando e com Shift, inclusive para trás, de lado e em diagonal. Confira o deslocamento no painel e a retomada do ritmo. No rio (6), confira que a espada é recolhida ao nadar.
4. **F6.** Abra `Laboratorio.tscn`. Em Movimento escolha Corte de espada. Use Frente ou Perfil, 0,25×, Espaço para pausar e ←/→ para um quadro. Para os ajustes atuais, ver [bloco 1.3](#bloco-13). Confira ombro, punho, direção da lâmina e retorno à caminhada.

Informe se o acerto acompanha a espada, qual mira prefere e qualquer falha observada. Não é preciso enviar capturas ou medir FPS nesta entrega.

## Bloco 1.1

- **F6**. Abra `Laboratorio.tscn`. Em Movimento escolha **Comparar espadas**. Use os dois seletores inferiores para comparar qualquer par na mesma aparência. Arraste a barra para girar ou use as setas em passos de 5°. Os percentuais medem do pomo à ponta em relação ao Modelo D padrão.
- A exposição estática continua disponível. Para atacar e avaliar os movimentos, use o bloco 1.2 com os cinco modelos.

## Bloco 1.2

Registro histórico. O bloco 1.3 substitui os tempos fixos.

**F5**. Capture o cursor e pressione T para começar com a espada A na praça. Clique para cortar. X abre o arsenal para seleção direta. T reinicia o treino e R volta ao início. Y alterna a assistência. Experimente o mesmo alvo parado, recuando e correndo. Confira um acerto por golpe e a recuperação da velocidade. No rio (6), escolha uma espada em terra e confira o recolhimento e a volta às mãos ao sair da água. No Paladino, as pesadas devem liberar a mão do escudo. A seleção de treino não altera os itens salvos.

**F6**. Abra `Laboratorio.tscn` e selecione **Corte de espada** em Movimento. Compare A e B nos seletores inferiores e depois troque o par. Observe Frente e Perfil a 0,25×. Espaço pausa e as setas avançam ou recuam um quadro. A barra percorre 1,6 s. Os dois golpes começam aos 200 ms. A e C ficam ativos de 390 a 560 ms, B, E e F de 540 a 800 ms. Observe os dois punhos no cabo, a trajetória da ponta e o retorno à caminhada. Informe a letra do modelo e o instante se notar algo estranho.

## Bloco 1.3

**F6**. Abra `Laboratorio.tscn`, selecione **Movimento → Corte de espada** e compare A e B. Pressione C para alternar os seis movimentos ou Z para escolher um golpe e ajustar os fatores. A barra permite rever a trajetória. Espaço pausa e as setas avançam ou recuam um quadro. A velocidade no topo é só para reprodução. Use 1× para avaliar o ritmo real e 0,25× para conferir o fio. O ciclo se adapta à espada mais lenta.

**F5**. Capture o cursor. T leva ao treino, X abre o arsenal, C muda o golpe manual fora de uma ação e clique esquerdo ataca. Z abre o mesmo painel. Feche com Z, Esc ou Fechar antes de atacar. Compare parado e em corrida. A mobilidade controla a fração de velocidade terrestre disponível durante o golpe.

**Ajustes**. Attack Speed de 0,5× a 2,5×. Preparação, execução e recuperação de 0,5× a 2×. Tronco de 0 a 1,5× e mobilidade de 0 a 2×. O painel mostra o tempo total para cada empunhadura. Salvar transfere o golpe e os fatores para a próxima abertura de qualquer cena. Padrão restaura os valores da sessão. Use Padrão e Salvar para desfazer um ajuste persistente.

Como referência, a preparação horizontal caiu de 190 para 120 ms com uma mão e de 340 para 210 ms com duas. O golpe horizontal completo dura 530 ou 840 ms a 1×. A 2× dura 265 ou 420 ms. Informe modelo, golpe e ajustes preferidos ou o instante em que perceber um problema.

## Bloco 1.4

**F5 · treino.** T posiciona o jogador a um bloco do alvo com a câmera normal de treino. V mantém a troca de perspectiva e R retorna ao início. Abra Z e selecione a estocada. Mire um pouco de lado e clique sem mover o mouse entre as tentativas. Y alterna Desligada, Leve e Moderada. Compare o desvio em graus mostrado após cada golpe. Em linha reta, a correção deve ser zero.

**F3 · preferências.** Ponto de interação e Assistência de mira começam desligados. Verifique E em um arbusto com o ponto oculto. Ative o ponto, aplique, reabra o projeto e confira a preferência. Use F3 para ocultá-lo novamente. Y salva o nível de assistência automaticamente.

**F5 · nitidez.** Pressione R, depois N. Mantenha a resolução e o zoom. Gire parado e corra em linha reta. Repita após alternar o brilho com B no estilo Vibrante. Se persistir, compare o mesmo trecho com antisserrilhamento desligado no F3, mantendo o restante igual. Restaure as opções originais. N fecha o diagnóstico. Informe se o borrão aparece no giro, na corrida ou em ambos, e se alguma opção fez diferença. Não é necessário enviar capturas. F6 não mudou.

## Bloco 2

Teste manual pelo F5 com uma partida de teste. P grava no arquivo da partida ativa.

1. T leva ao boneco. Com a espada, três acertos devem reduzir a vida de 90 para 72. Ao chegar a zero, o alvo volta após 2 s.
2. U leva à rua lateral do Cascardo e empresta a espada A se necessário. Confira patas, chifre, escala e contato com o chão. Espere o casco ficar vermelho e recue com S. Compare com ficar parado e com cruzar o golpe em movimento. Cada investida tira no máximo 5 de vida.
3. Atraia-o até uma parede e saia da rua. Verifique o retorno, a proteção de Nara e Brumelo e a cura longe do inimigo. Volte com U e deixe-o acertar 20 vezes a partir da vida cheia, sem cura. Confira controle, câmera, I, equipamento original, missão e pet no início.
4. Volte com U e ataque de perto. P após um acerto, aguarde a confirmação e reabra pelo F5. Confira vida e progresso antes de usar U. Derrote-o, salve e reabra. Ele deve continuar derrotado até U, que reinicia o encontro deliberadamente. A espada de empréstimo não é salva.

O F6 continua com o laboratório de animação da E.1. O encontro ocorre no mundo pelo F5.

## Bloco 3

### Onde ajustar o dano

Edite as constantes abaixo, salve e recompile antes de abrir o F5. O ajuste vale para partidas existentes e novas. Não precisa editar o JSON.

| Quem ataca | Nome para buscar com Ctrl+F | Dano | Acertos com vida cheia |
|---|---|---:|---|
| Cascardo | DanoCascardo | 5 | 20 contra 100 |
| Espada 1M | Espada | 6 | 15 contra 90 |
| Espada 2M | EspadaGrande | 9 | 10 contra 90 |
| Adagas | Adagas | 3,6 | 25 contra 90 |
| Machado 1M | Machado | 7,5 | 12 contra 90 |
| Machado 2M | Battleaxe | 12 | 8 contra 90 |
| Espada com escudo | Escudo | 6 | 15 contra 90 |

Todos ficam em [BalanceamentoCombate.cs](Exploracao/BalanceamentoCombate.cs). O primeiro número de cada perfil é a base. Multiplique por `FatorDanoArmas` (0,2) para obter o dano final. Por exemplo, base 30 dá 6. O Cascardo usa o valor direto. [Vida.cs](Exploracao/Vida.cs) mantém precisão de 0,001. Conte golpes sem cura.

### Teste de esquiva

1. Abra [Laboratorio.tscn](Laboratorio.tscn) e pressione F6. Em Movimento escolha **Esquiva × dash**. Use Perfil, 0,25×, Espaço e setas. Os dois respondem aos 0,62 s do preparo, 0,16 s antes da investida. A faixa mostra o tempo do Cascardo, sem simular dano. Compare a leitura da pose, distância e retorno ao controle.
2. F5, U e Q. Sem WASD, Q segue a frente da câmera. Mantenha W ou Shift + W ao usar Q. Ao terminar o deslocamento, a passada deve continuar sem pausa durante a recuperação. Troque W por D no meio da esquiva para conferir a saída lateral. Solte WASD para parar. Use 7 fora da ação para comparar o dash no mesmo encontro. U reposiciona o inimigo e conserva a vida restante se ele estiver vivo.
3. Compare sair da linha de ataque com usar Q contra uma parede. A tecla 8 alterna a proteção experimental. Sem ela, receber um golpe dentro do alcance continua possível. Tente Q no preparo, no corte ativo e na recuperação da espada. Repita Q para conferir a recarga.
4. Confira câmera, pés, equipamento e pet junto a uma quina, degrau, rampa, queda e margem. Ao entrar na água profunda deve começar a natação normal. Para comparar, anote qual ação pareceu mais legível e se a saída demorou demais.

| Ação | Distância livre | Movimento | Pico | Recuperação |
|---|---:|---:|---:|---:|
| Rolamento | 4 bl | até 0,34 s | variável com a entrada | 0 s |
| Dash | 3,5 bl | 0,18 s | 29,17 bl/s | 0,26 s |

Parâmetros de tempo e distância em [Exploracao/Esquiva.cs](Exploracao/Esquiva.cs). 7 e 8 são controles de comparação da sessão, sem efeito permanente nas classes.

### Onde ajustar a velocidade

Em [Exploracao/Corpo.cs](Exploracao/Corpo.cs), altere `Caminhada` e recompile. A corrida padrão usa `Caminhada × MultiplicadorCorrida`. Com 5 e 2,75, são 13,75 blocos/s. Para mudar apenas a corrida, ajuste o multiplicador. A referência histórica do laboratório continua em 8 blocos/s. A água tem base própria.

No F5, mantenha W e alterne Shift. No F6, confira Caminhada, Corrida e Transições em Laboratorio.tscn.

O salto em terra preserva a direção e a velocidade horizontal da decolagem até o pouso, mesmo soltando Shift e WASD no ar. Teste no F5 com W + Shift e depois Espaço em terreno plano. A altura do salto permanece igual. O limite de 8 blocos/s se aplica apenas à base de movimento na água.

### Salto e queda livre

No F5, pule parado e correndo, depois saia de uma borda sem usar Espaço. Observe os pés em alturas diferentes, a inclinação do tronco, o equilíbrio das mãos durante a descida e a flexão ao pousar. No F6 de Laboratorio.tscn, use Salto e Queda livre em Perfil a 0,25×. A prévia comprime a altura para caber na tela. Confira também as duas mãos segurando a espada larga.

## Bloco 4

### F5 · Combate corpo a corpo

1. Pressione **T** para o boneco ou **U** para o Cascardo. Use **9** para abrir o arsenal. O empréstimo é temporário. R restaura o conjunto original. T e U preservam a arma corpo a corpo da classe e emprestam uma espada se necessário.
2. Use cliques esquerdos separados. Clique de novo no fim do corte ou durante a recuperação. O sinal **+** indica um único comando reservado. Compare clicar cedo, repetir cliques e esperar mais de 0,33 s depois do fim. Interrompa com Q no preparo ou abra I. O próximo ataque deve voltar ao primeiro golpe.
3. Compare alcance de perto e dando um passo atrás. Aventureiro faz dois cortes e uma estocada. Ladino alterna direita, esquerda, direita e esquerda. Guerreiro usa uma diagonal e um golpe vertical. Confira a volta à corrida com Shift.
4. Paladino alterna dois cortes. Segure o botão direito de frente para a investida e confira o aviso de bloqueio e a vida. Vire o personagem de lado ou solte o botão para comparar. O arco frontal cobre 60° para cada lado. Clique esquerdo baixa o escudo e ataca. Se continuar segurando, a guarda retorna ao fim da ação.
5. **0** alterna combo e golpe manual da espada. No manual, C troca o golpe dentro de Z. X também abre o arsenal e Z ajusta os tempos. Uma espada de duas mãos ocupa o lugar do escudo.

### F6 · Inspeção visual

Abra Laboratorio.tscn e escolha **Ataques e combos**. Selecione o conjunto no campo Arsenal. Compare repouso à esquerda com o ataque à direita em Perfil e Frente. Use 0,25×, Espaço e setas. Confira as mãos no cabo do machado, a alternância das adagas e o espaço entre manga e punho do Paladino nas seis aparências. Confira também Caminhada e Corrida com escudo. O laboratório exibe poses sem aplicar dano.

## Bloco 4.1

**F5** · Pressione **9** ou **X** em terra para abrir o arsenal. Escolha um modelo, arraste a barra para girar a prévia e use **Equipar para teste**. Esc cancela sem aplicar. T leva ao boneco e U ao Cascardo mantendo sua escolha. Use **Restaurar equipamento** ou R para devolver o empréstimo. O empréstimo não é salvo.

**F6** · Abra Laboratorio.tscn, escolha **Ataques e combos** em Movimento e use o seletor **Arsenal** no lugar de Classe. Confira repouso à esquerda e sequência à direita. Use Perfil, 0,25× e setas. O modo Comparar espadas permanece disponível.

- Espadas A e C fazem dois cortes e uma estocada. B, E e F fazem um arco amplo, uma diagonal inversa e uma finalização vertical.
- Adagas Agulhas, Espinhos e Cristal alternam direita e esquerda. O terceiro ataque é ascendente e o quarto tem alcance maior.
- Machados Trilha, Corvo e Aurora usam uma mão e três diagonais. Battleaxes Eclipse, Presas e Geada usam as duas mãos em três golpes amplos. Confira o alinhamento dos punhos e o contato do fio.
- Escudos Torre, Carvalho e Sol acompanham a espada A. Teste dois cortes e a guarda frontal com o botão direito.

### Ajuste fino

Em [BalanceamentoCombate.cs](Exploracao/BalanceamentoCombate.cs), cada perfil define base, velocidade, preparo, execução, recuperação, mobilidade, abertura da fila, pausa máxima e sequência. Velocidade maior encurta o golpe. Tempos em segundos. Mobilidade de 0,85 mantém 85% da velocidade no pico. Janela de 0,55 aceita o próximo comando a partir de 55% da execução. Os controles em Z multiplicam esses ajustes. Use os valores neutros de 1× para comparar o padrão. O arsenal mostra o tempo do primeiro golpe com os ajustes ativos.

No refinamento do bloco 4.1, compare os arcos de espada e Battleaxe em Frente e Perfil. Confira se os escudos Torre, Carvalho e Sol cobrem o tronco sem atravessar a manga. A escala visual aumentou 44% em largura e altura, mantendo o cone de guarda. Os valores de dano e ritmo são provisórios até a avaliação da progressão.

## Bloco 4.2

**F5** · Em terra, abra o arsenal com 9. Para testar o padrão, deixe Mobilidade em 1× no painel Z. Mantenha W e depois Shift + W durante o combo. Compare as adagas e um Battleaxe. Os pés devem manter a passada e a velocidade deve voltar suavemente após o golpe.

| Arma | Mobilidade mínima padrão | Corrida no golpe |
|---|---:|---:|
| Adagas | 100% | 13,75 bl/s |
| Espada 1M | 90% | 12,38 bl/s |
| Machado 1M ou espada com escudo | 85% | 11,69 bl/s |
| Espada 2M | 75% | 10,31 bl/s |
| Battleaxe | 65% | 8,94 bl/s |

Equipe cada Battleaxe antes de apertar T. O treino começa a três blocos do boneco com essas armas. Compare o contato do fio perto e longe, inclusive no golpe vertical. O cabo sozinho não causa dano. Use U para experimentar contra o Cascardo.

**F6** · Abra Laboratorio.tscn, escolha Ataques e combos e pressione L para alternar repouso, caminhada e corrida. À esquerda, observe a referência sem ataque. À direita, acompanhe a velocidade e a passada durante o combo. Use Perfil e 0,25× para conferir a mão de apoio e a folga da lâmina em relação ao chão.

Eclipse, Presas e Geada medem aproximadamente 100%, 110% e 120% da altura padrão, do pomo ao topo da lâmina. Todos continuam causando 12 de dano.

## Bloco 5

**F5** · Use 9 para escolher Arco Freixo, Brasa ou Maré e T para treinar. Mire o + no boneco. Segure o esquerdo por vários segundos. A mira central fecha e fica verde ao completar a carga em 0,95 s. Solte para disparar uma única flecha. Compare com clique curto. Mantenha o direito para zoom de 75° a 45° e sensibilidade reduzida, com ou sem carga. Sem trava automática. Confira repetição mantendo o esquerdo com Cajado Prisma, Vulcão ou Boreal e uma arma corpo a corpo. Use V para conferir a mira em primeira pessoa.

- Dispare junto a uma parede e depois em campo livre. Confira se o tiro sai da arma, para no obstáculo e acerta o Cascardo em U sem atravessar o cenário.
- Interrompa o preparo com esquiva, menu e entrada na água. Confira se a carga desaparece e se um novo clique funciona ao voltar.

**F6** · Abra Laboratorio.tscn em **Ataques e combos**. N percorre os 36 pares de aparência e classe com o primeiro conjunto de cada classe. Escolha as variantes em Arsenal. L alterna repouso, caminhada e corrida. Em perfil a 0,25×, use Espaço e setas para conferir mãos, corda, flecha, gema e retorno nas proporções extremas. Confira também Natação com o seletor de classe. O voo e o impacto são avaliados no F5.

**Ajustes** · Em [BalanceamentoCombate.cs](Exploracao/BalanceamentoCombate.cs), Arco e Cajado usam o fator global de armas de 20%. Arco causa 4 a 7 por acerto conforme a carga (20 a 32 blocos/s em Terreno.Disparo.cs) a até 36 blocos, cajado 9 a até 28. São 13 acertos com carga completa e 10 com cajado no boneco de 90 PV. Modelos do mesmo tipo variam só no visual.

## Bloco 6

**F5 · L** alterna efeitos completos, reduzidos e desligados na sessão. Reduzidos mantém áudio, números e efeitos discretos, sem pausa nem vibração. Desligados mantém o HUD, as animações de combate e o recuo físico.

1. Em **T**, abra **9** e compare adagas e Battleaxe. Acerte, erre e corte perto de uma parede. Confira rastro, sons e faíscas. Só o acerto deve tirar vida. Repita o mesmo golpe com L. Interrompa com Q durante o preparo.
2. Em **U**, compare a investida com defesa frontal do Paladino (direito) e sem defesa. Veja se o aviso, a defesa e o impacto são distintos. Confira recuo perto de obstáculos e retorno da câmera. Segure o ataque com o cajado e solte no preparo do segundo tiro. Ele deve sair uma vez e a animação deve terminar sem iniciar o terceiro. Com arco ou cajado, confira som apenas no lançamento. O preparo do jogador é silencioso. Com lâminas, confira vento ao errar e apenas impacto ao acertar.
3. Em **F6**, abra Laboratorio.tscn → Ataques e combos. Use Perfil, 0,25× e Espaço. Compare o rastro ao fio no corte ativo e troque a arma. O rastro deve sumir na recuperação. Som e dano são avaliados no F5.

A pausa proposta vai de 25 a 60 ms conforme o peso em contatos a menos de quatro blocos. A vida fica arredondada. O dano exibido considera a vida restante e mantém as frações necessárias. Para ajustar, consulte Terreno.Efeitos.cs, Figuras/SonsCombate.cs e Exploracao/Cascardo.cs.

## Bloco 7

**F5 · Comparação curta**

1. Com o jogo em foco, escolha uma arma com **9** e feche o arsenal. Pressione **F7** uma vez por cenário. A ordem é zero, um e três Cascardos temporários. Aguarde a mensagem de conclusão antes de avançar. Use o mesmo perfil, resolução, posição e direção da câmera. Para uma comparação parada, mantenha o personagem imóvel nos três casos. Cada amostra leva cerca de 5,5 s a 60 FPS.
2. Na saída do Godot, procure as três linhas **30d**. Guarde mediana, p99, pico e RSS. Para comparar efeitos, use **L** antes da série seguinte. Abrir menus ou mudar o modo durante a amostra pode interrompê-la. **U** mantém o encontro individual. **R** volta ao início. O dano recebido é real.
3. Após medir, compare as seis classes pelo arsenal no cenário com três inimigos. Confira corte em dois alvos, flecha bloqueada pelo primeiro, troca de alvo, guarda frontal, Q, derrota e retorno. Em **F6**, abra Laboratorio.tscn → Ataques e combos e use N e L para revisar modelos e movimento.
4. No mundo aberto, procure Cascardos fora da zona segura. Fira um, afaste-se e volte. Confira mapa M, água, inventário I e pet. Salve com **P**, espere a confirmação e reabra com F5. Confira posição, progresso e vida. Só os encontros naturais persistem por grupo. O primeiro salvamento de uma partida antiga cria backup e converte para v3.

**Ajustes** · [Distribuição](Exploracao/Bandos.cs), [intervalo e encontro](Terreno.Encontro.cs), [dano e ritmo](Exploracao/BalanceamentoCombate.cs), [perseguição e investida](Exploracao/Cascardo.cs). Balanceamento final pendente.

## Bloco 8

No F5, confira as duas barras no alto à esquerda e a missão à direita. Use F1 para mostrar e ocultar controles, guia da vila e treino. Mire no chão e use E para conferir somente o nome do material.

1. Corra com Shift + W e use Q. Observe o gasto e a recuperação da barra verde. É uma prévia visual, sem restrição de movimento.
2. Use U, receba dano e afaste-se para testar a cura. Compare os números da vida e o preenchimento vermelho.
3. Alterne V, mapa M, inventário I e gráficos F3. Redimensione a janela. Confira acentos, legibilidade e se o HUD volta sem sobreposição.

[Tipografia](../docs/arte/cedro-pixel.png) · [Código do HUD](Terreno.Hud.cs). A missão e os identificadores estão no bloco 9. Menus ficam para o bloco 10.

## Bloco 9

1. No F5, use **Tab** para expandir e recolher a missão no centro esquerdo. Confira a distância e a redução de opacidade em combate. F1 alterna a ajuda e oculta os rótulos de jogo.
2. Com **U**, acerte o Cascardo. Confira o nome acima da barra verde e a redução proporcional a cada golpe. Com **F7**, avance até o grupo de três e confira se cada barra reflete apenas a vida do respectivo alvo. Teste paredes, distância e derrota.
3. Aproxime-se de Nara e do Brumelo. Confira nomes, marcadores e dicas de **E** para conversar, **F** para colher e **G** para oferecer a fruta. Verifique a missão depois do vínculo. Abra e feche mapa e bolsa para conferir o retorno do HUD.

## Bloco 10

Bloco 10 aprovado pelo autor. Para regressão, repetir em janela menor e maximizada, observando textos longos, acentos e foco.

- **F5 · I** — confira nome, equipamento, ícones e quantidades. Consuma o último item de uma pilha, confira o foco e volte com Esc. Teste Salvar se quiser atualizar a partida.
- **F5 · T e depois 9 ou X** — filtre as seis famílias, gire a prévia e cancele. Reabra, equipe para teste e restaure o equipamento. Confira os ajustes em Z e o retorno ao treino.
- **F5 · F3** — navegue com Tab, setas e Enter. Aplique uma preferência, reabra e confira. Feche e confirme que o controle do personagem voltou.
- **F6** — abra `Criacao.tscn` e `Laboratorio.tscn` separadamente. Confira nome longo, escolha de classe, controles de animação e ajustes de golpe.

## Experimento de escala do Modelo D

Abra `EstudoEscala.tscn` com F6 e gire com as setas esquerda e direita. A é o original, B reduz todos os eixos à metade, C preserva metade do volume original da cabeça sobre o corpo reduzido e D usa metade do volume da cabeça de B. Apenas B reduz altura e largura totais exatamente à metade. A cena é isolada do F5.

## Escala do mundo

O F5 inicia no D aprovado. Corpo a 75%, cabeça compacta, mãos a 80% e equipamentos a 100%. F4 em repouso alterna D → B → A → D somente na sessão. T e 9 permitem conferir as armas. A primeira pessoa e a interação usam os olhos a 1,24 bloco. A velocidade e a linha de flutuação do jogador foram preservadas.

Abra `EscalaMundo.tscn` pelo F6. Use 1 para os seis modelos, 2 para jogador, Nara, Brumelo e Cascardo e 3 para os móveis. Os valores são alturas visuais aproximadas do chão ao topo das caixas das malhas em repouso, incluindo cabelo, orelhas e chifre. A altura da cadeira inclui o encosto e a da cama inclui a cabeceira.

| Referência | Blocos |
|---|---|
| Aventureiro, Patrulheiro, Ladino | 1,54 · 1,64 · 1,67 |
| Mago, Guerreiro, Paladino | 1,74 · 1,22 · 1,41 |
| Nara, Brumelo, Cascardo | 1,67 · 1,11 · 1,48 |
| Cadeira, mesa, cama, estante (01) | 1,31 · 0,89 · 1,00 · 2,00 |

Ajustes aprovados pelo autor. Valores aproximados calculados pelas escalas. A caixa do jogador mede 1,55 de altura por 0,51 de largura e profundidade para todas as aparências. F4 altera apenas a apresentação. A ocupação dos móveis no mundo é arredondada para blocos inteiros.

## Ajuste de escala do mundo

No F5, atravesse um vão de dois blocos, pule sob o teto e confira V, interação e natação. Observe o Brumelo antes e depois de oferecer a fruta. Entre nas casas, contorne as cadeiras e confira o topo da estante. No F6, use EscalaMundo.tscn com 2 e 3.

## Fase F · Guia por bloco

[Planejamento aprovado](../ROTEIRO-IA.md#blocos-da-fase-f). F.1 a F.3 disponíveis. Demais blocos planejados. Os atalhos atuais continuam válidos.

| Bloco | Conferência do autor após a entrega |
|---|---|
| F.1 | Comparar XP de missão e combate, morte, retorno à região e save antigo. |
| F.2 | Distribuir pontos e conferir atributos após recarregar. |
| F.3 | Correr dentro e fora de combate, esgotar e recuperar recursos. |
| F.4 | Conferir ativação, bloqueios e lançamentos sucessivos enquanto houver mana. |
| F.5 | Experimentar três habilidades por classe com armas compatíveis. |
| F.6 | Conferir interface e progressão no F5 e comparar classes pelo laboratório F6. |

Atualizar os comandos e caminhos de balanceamento ao concluir cada bloco. Não há novo atalho disponível nesta revisão.

## F.1 · Experiência e níveis

Ajustes em [Progressao.cs](Exploracao/Progressao.cs) e [Bandos.cs](Exploracao/Bandos.cs). Nível 1 com 0/100 XP. Cada próximo patamar custa mais 25. O nível 20 fecha a barra em 6.175 XP acumulados. A morte mantém XP. A identificação N indica nível do jogador. O nível natural usa a distância do centro do setor ao início em faixas de 56 blocos e dificuldade de terreno de 1 a 3. Desde F.6, o nível também afeta o dano do Cascardo.

1. **F5** — confira a barra de XP dourada na base do HUD. Se ainda não tiver o pet, colete fruta com F e ofereça com G. Confira +100 XP, aviso e som de nível com efeitos ativos. Saves com pet mantêm o vínculo e começam sem XP retroativo.
2. Explore fora da vila. Derrote um Cascardo natural com nível visível. Espere 25 XP no nível 1 e mais 5 por nível adicional e outro ponto por nível acima de 5. T, U e F7 não rendem XP.
3. Salve com P e reabra pelo F5. Confira XP, missão e ausência do derrotado. O posto pode voltar após 120 s de simulação e a partir de 18 blocos de distância horizontal, com espaço livre. Fechar o jogo não desconta o tempo. Confira o mesmo nível no retorno e a preservação do XP ao morrer.

Verificação técnica isolada dentro de jogo após compilar — `& $godot --headless res://TesteProgressao.tscn`. Usa arquivo temporário na pasta .godot.

## F.2 · Atributos

**C** abre a ficha de atributos. **I** abre a mochila. Cada nível após o primeiro dá dois pontos livres e aumenta dois atributos da classe em um ponto cada. O atributo principal começa em 5, o secundário em 4 e os demais em 1.

| Classe | Principal | Secundário |
|---|---|---|
| Aventureiro | Vitalidade | Força |
| Guerreiro | Força | Vitalidade |
| Patrulheiro | Destreza | Força |
| Ladino | Destreza | Resistência |
| Mago | Inteligência | Destreza |
| Paladino | Resistência | Vitalidade |

Na exploração sem classe, os bônus iniciais são zero e os aumentos automáticos vão para Vitalidade e Força. A aparência e a arma de treino não mudam a classe.

**Ajustes** em [Atributos.cs](Exploracao/Atributos.cs). Cada ponto de Vitalidade acrescenta 4 de vida. Força acrescenta 2% do dano físico base, inclusive arco. Inteligência acrescenta 2% do dano de cajado e 5 de mana máxima. Acima de 10, cada ponto adicional de Força ou Inteligência acrescenta 2,5% em vez de 2% ao respectivo dano. Destreza acrescenta 0,3% ao movimento terrestre e 1% ao ritmo de ataque. O multiplicador de ataque combina com o ajuste Z e mantém os limites de [BalanceamentoCombate.cs](Exploracao/BalanceamentoCombate.cs). Resistência acrescenta 3 de stamina máxima e multiplica o dano recebido por 100 dividido por (100 + Resistência). Capacidades partem de 100. F.3 utiliza as capacidades calculadas na ficha.

1. **F5** — com ao menos um nível ganho, abra C, use +1 e confira os bônus. Desfazer prévia ou fechar descarta os pontos ainda não confirmados. A confirmação é definitiva na partida em curso. Use P para salvar e reabra pelo F5. Saves antigos recebem todo o saldo correspondente ao nível.
2. **T e 9** — compare o dano no treino antes e depois de trocar e reequipar a mesma arma. Confira a vida máxima no HUD e o ritmo de ataque com Z.
3. **F6 em Criacao.tscn** — compare duas classes na mesma aparência e a mesma classe em duas aparências. Entre no mundo e abra C. Não é preciso salvar sobre a partida principal.


## F.3 · Recursos

Parâmetros em [Recursos.cs](Exploracao/Recursos.cs). A corrida terrestre em combate custa 15 de stamina por segundo em movimento. A esquiva aceita custa 20 dentro e fora de combate. Regeneração de 20/s após 0,6 s para stamina e 12/s após 1 s para mana. Ataques básicos continuam gratuitos. A mana está disponível para habilidades futuras.

**Teste pelo F5**

1. Corra com Shift fora de combate. Use U e aproxime-se do Cascardo até a perseguição. Confira a indicação de combate e o consumo durante a corrida.
2. Combine corrida e Q. Sem saldo, o personagem continua caminhando. A corrida em combate volta com 25 de stamina. Uma esquiva recusada não cobra. Afaste-se por cinco segundos sem hostilidade e confira a corrida livre.
3. Confira vida, mana e XP no centro inferior. Com Esc, passe o cursor sobre o XP para consultar a porcentagem e clique para voltar. Os três slots à direita são apenas visuais. A stamina aparece ao gastar, acompanha o personagem ou a lateral da mira em primeira pessoa e some ao completar. Confira também I, P, retomada e renascimento. O renascimento repõe os recursos. A retomada preserva saldos e temporizadores. Saves anteriores começam com barras cheias.

## Mochila e personagem

1. **F5 · I** — confira a grade de 7 × 4. Só aparecem itens possuídos. Colete duas frutas em plantas distintas, filtre Recursos e selecione a pilha. Consuma uma e descarte a outra confirmando o segundo clique. O espaço volta a ficar vazio. Consumo apenas remove a unidade nesta etapa.
2. **Equipamento** — confira o conjunto inicial protegido. Durante um empréstimo do arsenal, use Equipar conjunto para voltar ao original. A arma emprestada fica fora da mochila.
3. **C** — gire o personagem pelo controle, confira os oito bônus e teste +1 e -1 com pontos livres. Alterne I e C. Fechar com Esc cancela a prévia. Confirme apenas se quiser aplicar os pontos e use P para salvar.
4. **F6 em Criacao.tscn** — entre como Ladino e confira as duas adagas numa pilha e a classe na ficha. No treino do F5, abra Z e use C para mudar o golpe manual.

## F.4 · Bola de fogo

1. **F5 sem classe** — abra **X**, escolha Cajados e use Equipar para teste. Pressione **T** depois de equipar para se posicionar a oito blocos. Com uma partida de outra classe, use **F6 em Criacao.tscn** e escolha Mago. O empréstimo de treino sem classe só aceita o boneco.
2. **Mire no peito do boneco e pressione 1**. Confira projétil laranja, impacto e gasto único de 40 de mana. O primeiro espaço indica o custo. Pressione 1 novamente ao fim da animação, sem recarga extra. O botão esquerdo continua gratuito.
3. **Recusas** — afaste-se além de 18 blocos, mire em uma parede ou use Q durante o preparo. Confira que a mana não cai. Com Mago, teste uma arma incompatível pelo X e depois restaure o cajado. Repita até faltar mana e confira a recusa.
4. **Evolução** — graus I, II e III nos níveis 1, 5 e 10. Multiplicadores de 2, 2,5 e 3 sobre a base do cajado com bônus mágico. Ao salvar e retomar um Mago, confira o grau anunciado.

Ajustes em [Habilidades.cs](Exploracao/Habilidades.cs). Para remapear, abra Projeto → Configurações do Projeto → Mapa de Entrada. As ações são `habilidade_1` (1), `habilidade_2` (2) e `habilidade_especial` (3). A partir da F.5 as três estão ativas. Evite atribuir teclas já usadas pelo jogo.

## F.5 · Habilidades das seis classes

No F5 sem classe, abra **X**, equipe uma arma e use **T** para testar no boneco ou **U** para enfrentar o Cascardo. Use a linha numérica **1, 2, 3** com o cursor capturado. Com classe definida, a arma emprestada não muda sua classe. Use Criacao.tscn pelo F6 para entrar com uma classe específica. O laboratório de habilidades fica para o bloco 6.

| Classe e equipamento | 1 · mana | 2 · mana | 3 · mana |
|---|---|---|---|
| Aventureiro · espada | Corte giratório 18 | Investida 24 | Tempestade de lâminas 55 |
| Guerreiro · machado | Golpe sísmico 23 | Salto esmagador 28 | Fúria 50 |
| Ladino · adagas | Ataque veloz 14 | Invisibilidade 30 | Dança das adagas 50 |
| Patrulheiro · arco | Disparo múltiplo 18 | Flecha perfurante 25 | Chuva de flechas 55 |
| Mago · cajado | Bola de fogo 40 | Teleporte 24 | Meteoro 60 |
| Paladino · espada e escudo | Impacto de escudo 18 | Cura 32 | Barreira sagrada 55 |

1. **Corpo a corpo** — compare o anel de corte, os rastros da investida e os cinco pulsos da tempestade em 1,52 s num raio de 4 blocos. No machado, confira fissuras, impacto do salto e dano aumentado durante 6 s. Use os deslocamentos em direção a uma parede. Teleporte e avanço exigem apoio. Salto esmagador também aceita ativação no ar.
2. **Defesa** — em U, teste sumir e atacar para quebrar a invisibilidade. Compare estocada com os sete cortes da dança em 0,72 s num raio de 3 blocos. Com escudo, confira impacto frontal, cura após perder vida e bloqueio temporário de dano. Repita após terminar o efeito.
3. **Distância** — use mira livre com e sem inimigo. Compare três flechas em leque, perfuração em linha e sete ondas de chuva. Confira o rastro de fogo, luz, explosão de raio 2,8 e queda do meteoro. Chuva e meteoro usam o ponto da mira, limitado pelo alcance e pelo primeiro obstáculo. Use L para comparar efeitos completos e reduzidos.
4. **Controle** — confira gasto único, interrupção por Q durante o preparo, pausa em I, rejeição por arma e mana, aliados intactos e retorno ao ataque básico. Sem recarga adicional. Custos e graus em [Habilidades.cs](Exploracao/Habilidades.cs), áreas e tempos em [Terreno.Artes.cs](Terreno.Artes.cs).

### Revisão de combate da F.5

- Em T, teste Investida junto ao boneco e saltando use 1 com espada. O giro funciona no ar. A tempestade acompanha o personagem e cobre uma região maior. A dança do Ladino concentra sete ataques ao redor do jogador em menos tempo.
- Em piso irregular, compare investida até contato, salto em arco e teleporte para o último apoio válido. Se não houver espaço à frente para o salto, ele tenta subir e descer no lugar.
- Com machado, confira o ponto de impacto à frente e o contador da Fúria. Durante 6 s, o bônus físico é de 50%, 87,5% ou 125% conforme o grau. Invisibilidade e Barreira também exibem tempo.
- Com adagas, encadeie clique, 1 e clique. Alcance de 4,5 blocos. No arco e no cajado, disparar no vazio também gasta mana. Mire no chão para escolher o centro da chuva e do meteoro.

### F.5 · Alcance e golpes aéreos

- Aventureiro — mire de lado no treino e use 2. A Investida percorre até 10 blocos e verifica os contatos durante o trajeto, com margem de 1,65 bloco para cada lado e um acerto por alvo.
- Guerreiro — pule e pressione 1. O sismo espera o pouso para cobrar mana e emitir a onda. Pule novamente e pressione 2 no ar para ganhar altura e distância até o impacto. O impulso extra só pode ser usado uma vez antes de pousar.
- Mago — em terreno aberto teste 2. Alcance de 12, 15 e 18 blocos nos graus I, II e III. Obstáculos e falta de apoio podem encurtar o trajeto.
- Contra dois inimigos juntos, teste adaga e machado. Estocada e Ataque veloz priorizam um alvo por golpe. Dança mantém a área. Machado pode atingir ambos uma vez por golpe. Ajustes em Exploracao/CorteEspada.cs.

## Gestos das habilidades

No F5 sem classe use **X**, equipe uma arma, pressione **T** e compare o clique básico com **1/2/3**, parado e correndo. Use L para habilitar efeitos completos. Confira de lado, em terceira pessoa, com a câmera afastada.

| Classe | 1 | 2 | 3 |
|---|---|---|---|
| Aventureiro | Espada estendida no giro | Corpo inclinado na investida | Espada erguida e movimento circular com cinco pulsos |
| Guerreiro | Duas mãos e descida do machado | Joelhos recolhidos, machado armado e impacto no pouso | Peito aberto, cabeça levantada e som grave |
| Ladino | Estocada curta | Recolhimento e agachamento | Sete cortes alternados |
| Patrulheiro | Arco inclinado com três flechas | Puxada firme e recuo | Flecha luminosa para o alto |
| Mago | Fogo na mão livre | Cajado recolhido e reaparição | Cajado erguido e mão comandando a queda |
| Paladino | Avanço do escudo | Oração com espada baixa | Escudo erguido e barreira |

Para Cura, perca vida antes em **U**. Compare escudo, espadas e machados grandes. Teste Q durante o preparo e outro ataque durante a parte final da Tempestade. Verifique se os pulsos continuam sem travar a movimentação. Ajustes em [GestoArte.cs](Figuras/GestoArte.cs) e [SonsCombate.cs](Figuras/SonsCombate.cs).

**Esquiva e ataque contínuo** — segure o botão esquerdo com espada ou cajado e role com Q. Confira a retomada ao fim da recuperação. Repita soltando o botão durante o rolamento e confira que nenhum novo ataque começa. O arco continua com carga manual.

**Machados** — no F5, use X e T. Compare de perfil as teclas 1 e 2 com machado de uma mão e Battleaxe. Confira a descida do fio e a origem da onda junto à lâmina em piso plano e degraus.

## Continuidade dos combos

1. **F5** — abra X, escolha espada curta ou grande, adagas, machado, Battleaxe ou espada com escudo. Use T. Segure o ataque por duas séries. Solte durante um golpe e confira a volta à guarda. Repita com cliques perto do fim dos cortes e com Q segurando o ataque.
2. **F6 em Laboratorio.tscn** — escolha Ataques e combos, Perfil e 0,25×. Espaço pausa, setas percorrem quadros e L alterna locomoção. Observe o punho seguinte das adagas, a posição do escudo e os dois punhos nas armas grandes. O laboratório mostra duas séries com repouso no fim. O F5 permite repetir sem pausa.
3. Observe se a arma atravessa o tronco ou se a troca ainda parece brusca. A trajetória está em [TransicaoCombo.cs](Figuras/TransicaoCombo.cs). Dano e tempos continuam em [BalanceamentoCombate.cs](Exploracao/BalanceamentoCombate.cs).

### Ciclos de dois golpes · 35l e 35m

No F5, teste com X e T. Com adagas, afaste-se até dois blocos e mire um pouco para cada lado. Verifique se as duas mãos acertam e cada estocada atinge só um alvo. Aproxime-se com o Battleaxe Geada e confira os dois sentidos. Com o machado curto, compare o corte diagonal e o vertical. No F6, confira a passagem do golpe 2 ao 3 em câmera lenta.

## F.6 · Evolução e laboratório

1. **F5** — com um personagem de classe definida, ganhe XP em encontros naturais ou na missão do Brumelo. Pressione C, distribua pontos, confira os valores antes e depois, desfaça e confirme. Confira a aba Habilidades, os graus automáticos nos níveis 1, 5 e 10 e o requisito de arma. I continua abrindo a mochila.
2. **Combate** — use 1, 2 e 3. Confira ícone, atalho e mana. Vermelho indica saldo insuficiente e X indica equipamento incompatível. A contagem aparece só com recarga real, atualmente zero nas 18 habilidades. Salve com P fora dos menus e reabra. Confira nível, graus, pontos, inventário, pet e missão. Em janela menor, confira legibilidade, foco e Esc.
3. **F6** — abra [LaboratorioProgressao.tscn](LaboratorioProgressao.tscn). Compare dois perfis entre os níveis 1, 10 e 20. Troque classe e arma, clique nas habilidades e na esquiva até o recurso acabar. Cada troca repõe o painel alterado. É uma simulação de custos sem efeitos, regeneração, pontos investidos ou gravação. O dano básico usa o arco totalmente carregado.

### Ajustes iniciais da F.6

| Arquivo | Ajuste |
|---|---|
| [Progressao.cs](Exploracao/Progressao.cs) | Custo de nível preservado. Prêmios naturais de 25, 75 e 135 XP nos níveis 1, 10 e 20. |
| [BalanceamentoCombate.cs](Exploracao/BalanceamentoCombate.cs) | Dano bruto regional de 5, 6,8 e 8,3 nesses níveis, antes da resistência. |
| [Atributos.cs](Exploracao/Atributos.cs) | Crescimento ofensivo acima de 10 pontos. |
| [Habilidades.cs](Exploracao/Habilidades.cs) | Salto 28 mana. Meteoro 60 mana e multiplicador inicial 4,8. |
| [Terreno.Habilidades.cs](Terreno.Habilidades.cs) | Soltura do Meteoro em 0,50 s e da Chuva em 0,38 s. |

## G.1 · Sistema de itens

[Bloco 1 da fase G](../docs/etapas/G.1.md) implementado. O formato v7 guarda cada equipamento separadamente das frutas e ervas. A G.2 acrescenta a comparação e troca de peças e atualiza a gravação para v8.

1. **F5** — abra uma partida anterior, preferencialmente de Ladino ou Paladino. Confira o conjunto em I, os atributos em C e o progresso da missão e do pet.
2. **X** — pegue uma arma de treino diferente. Volte ao jogo, salve com P e reabra a partida. Confira se o conjunto original voltou, sem duplicação de itens ou perda de recursos.

A leitura aceita v1–v7. Ao atualizar uma partida antiga, procure a cópia `partida.json.<id>.v6.bak` ao lado de `user://partida.json` para uma origem v6. A leitura por si só não altera o arquivo. O [catálogo](Figuras/ModeloArma.cs), o [acervo](Exploracao/Acervo.cs) e a [persistência](Exploracao/Partida.cs) contêm as regras. O laboratório F6 da fase F permanece disponível.

## G.2 · Mochila e kit de teste

1. **F5 → I → Receber kit de teste**. Funciona na exploração livre sem criar personagem. Reserve 13 vagas. São três espadas, escudo, duas adagas, machado, Battleaxe, arco, cajado e três anéis. A entrega é opcional e única por partida. X continua sendo empréstimo.
2. Selecione a espada A, clique em **Equipar** e faça o mesmo com o escudo. Arraste a espada B para Principal. Confira a volta das duas peças à mochila. Reordene a grade e retire uma peça para uma vaga livre. Soltar fora da grade deve cancelar. O manequim mostra o conjunto permanente.
3. Equipe dois anéis. No terceiro use **Destino** para alternar a comparação e substituir o anel escolhido. Os bônus são demonstrativos. O bloqueio frontal requer guarda ativa. Para testar o cancelamento, escolha uma peça guardada, clique em **Descartar** uma vez e pressione Esc.
4. Entre em C e volte com I. Confira foco, prévia e leitura em janela pequena. Salve com P e reabra pelo F5. Confira posições, equipamento, recursos e ausência de entrega repetida.

Gravação v8, leitura v1–v8. Sem armaduras ou efeitos novos de combate nesta entrega. Os testes técnicos usam arquivos temporários independentes da partida real.

## G.3 · Armas e raridades

**Teste no F5**

1. Entre em **I → Testar raridades** com dez vagas. A entrega opcional inclui quatro espadas A de nível 5, escudo, Battleaxe, par de adagas, arco e cajado. Só pode ser recebida uma vez por partida. O kit da G.2 fornece as peças comuns. Cores da borda indicam raridade.
2. Na exploração sem classe, equipe pela mochila e confira **1, 2, 3** e **C → Habilidades**. Espada sozinha usa Aventureiro, espada e escudo usam Paladino, machado usa Guerreiro, adagas usam Ladino, arco usa Patrulheiro e cajado usa Mago. Retirar a arma remove as habilidades temporárias. Uma classe escolhida na criação mantém as habilidades próprias e seus requisitos. X continua sendo empréstimo de treino.
3. Compare espadas no mesmo alvo com T. Confira dano variável, críticos e ritmo. Teste os gatilhos abaixo, salve com P e reabra. O formato v9 lê as versões 1–8. O mostruário não é concedido automaticamente.

| Lendário | Gatilho |
|---|---|
| Espada · Gume solar | Crítico básico causa 25% a mais. |
| Machado · Abalo | Crítico básico gera onda de 35% do dano em 2,5 blocos. |
| Adagas · Fôlego | Derrota de inimigo com estocada básica recupera 15 de stamina. |
| Arco · Flecha gêmea | Carga plena lança uma flecha extra com 45% do dano. |
| Cajado · Prisma | Disparo básico lança dois fragmentos com 25% cada. |
| Escudo · Guarda arcana | Bloqueio frontal recupera 6 de mana. |

**Ajustes** em [Armas.cs](Exploracao/Armas.cs). Cada nível de arma do 2 ao 10 soma 4,5% da base e do 11 ao 20 soma 3%. Se o mesmo bônus aparecer nas duas mãos, o menor contribui pela metade. Adagas usam o nível médio do par. A variação é de ±8% sobre o dano antes do crítico. Chance inicial de 5%, limitada a 65%, com multiplicador inicial de 1,5. A mochila compara o ataque básico sem buffs, considerando carga plena para o arco. Força ou Inteligência somam 2% por ponto ao fator ofensivo da arma. Destreza e Ritmo somam 1% por ponto ao fator de velocidade. Crítico e DanoCritico são pontos percentuais. Os modificadores das mãos não aumentam a mana máxima nem alteram pontos investidos.

Os [perfis base](Exploracao/BalanceamentoCombate.cs) permanecem separados. A raridade determina zero a quatro bônus diferentes. Os efeitos exclusivos dos lendários não se propagam recursivamente. Sem loot novo, armaduras ou aplicação dos bônus dos anéis nesta entrega.

## G.4 · Armaduras e acessórios

Clique direito ou duplo clique esquerdo equipa uma peça da mochila ou retira uma peça vestida. Clique simples seleciona para comparar. Para escolher o destino de um anel, selecione a peça, alterne o destino e use Equipar.

1. No F5, abra **I → Testar armaduras** com 21 vagas. Role a grade para ver as peças. Para os dois anéis, use **Receber kit de teste** se ainda não o recebeu.
2. Combine capacete, peitoral, luvas, calças e botas. Folha é leve, Cedro médio, Ferro pesado e Lume uma variante mística leve. Equipe o colar Aurora e os dois anéis. Em **C**, compare os bônus e a defesa. Trocar peças não deve recuperar recursos nem gastar pontos.
3. Use **Ocultar capacete**, confira cabelo e orelhas, salve com **P** e retome. O capacete deve continuar oculto e equipado com os bônus ativos.
4. Compare classes diferentes em repouso, corrida, salto, esquiva, ataque e natação. Observe o contato da mochila com o peitoral, das luvas com a arma e o escudo e das botas com as calças.

Ajuste defesa e bônus em `Exploracao/Armaduras.cs`, redução de dano em `Exploracao/Atributos.cs` e formas voxel em `Figuras/ModeloD.cs`.

## G.5 · Saque regional

1. **F5** em uma partida nova com seed 42. Na orientação inicial, vire à direita e procure o baú a cerca de 17 blocos, dois blocos para trás em relação à direção inicial. A posição pode mudar em outras seeds.
2. A menos de três blocos, pressione **E** para abrir. Observe o nome, o nível e a raridade. Salve com **P**, saia e retome. A peça deve continuar no chão. Pressione **E** de novo e confira em **I**. Salve e retome novamente. O baú não deve voltar.
3. Derrote Cascardos de bandos em exploração livre. Procure o sprite da peça sob o feixe da raridade. A conversa com Nara tem prioridade se estiver olhando para ela. Saia do setor e volte antes de recolher. Com a mochila cheia, libere espaço e tente novamente. Um novo inimigo no mesmo posto pode voltar após 120 segundos simulados e afastamento de pelo menos 18 blocos.

O setor inicial tenta posicionar um baú. Os demais têm 30% de chance de tentar. O terreno precisa ter uma área seca e livre com acesso pelos quatro lados. O treino, moradores e pets ficam fora das recompensas.

Pesos iniciais em porcentagem em `Exploracao/Saque.cs`. A faixa segue `Bandos.Dificuldade`.

| Origem | Sem item | Comum | Incomum | Raro | Épico | Lendário |
|---|---:|---:|---:|---:|---:|---:|
| Cascardo 1 |55|25|17|3|0|0|
| Cascardo 2 |45|28|18|7|2|0|
| Cascardo 3 |35|25|22|13|4|1|
| Baú 1 |0|44|35|17|4|0|
| Baú 2 |0|25|40|25|9|1|
| Baú 3 |0|12|32|35|18|3|

## G.6 · Laboratório e integração

- **F6** em [LaboratorioProgressao.tscn](LaboratorioProgressao.tscn). Em **Equipamentos**, selecione Aventureiro, espada A, personagem e arma nível 10, Cedro sem colar nos dois lados. Use seed 42 e Cascardo 10. Compare comum e raro. Espere 23,32 e 24,72 de dano/s. Troque a classe antes de escolher a arma. Escudos usam espada A, adagas usam um par. O nível e a raridade da arma valem para ambas as mãos.
- **Saque** permite de 1 a 1.000.000 tentativas. Selecione Baú, faixa 3, seed 42, 10.000 e clique em **Simular** duas vezes. Espere 306 lendários nas duas execuções. O ensaio reproduz as probabilidades, sem reproduzir a sequência de um mundo. **Habilidades** mantém o teste de custos da F.6.
- **F5** obtenha uma peça com E, compare em I, equipe com clique direito, confira C e lute com ataques e habilidades. Salve com P e retome. Confira a peça, o baú, a missão e o Brumelo se já for seu pet.

O laboratório calcula uma média de acertos diretos com críticos, arco totalmente carregado e sem pontos investidos. Não contabiliza pausas entre ataques, erros de mira, habilidades, dano em área ou projéteis adicionais. O nível do alvo só altera a análise de sobrevivência. [Parâmetros e medições](../docs/DESEMPENHO.md#g6--laboratório).

## H.1 · Mapa e entradas

1. No **F5**, ande e abra **M**. Exploração mostra um raio de aproximadamente 24 blocos ao redor das células percorridas. A seta branca indica a direção do personagem. Arraste com o botão esquerdo e use a roda para ampliar no cursor. **Centralizar** volta ao jogador. **Ver mundo** enquadra a extensão inteira.
2. Selecione **Ver completo**, consulte outra região e volte à exploração. A névoa deve continuar intacta. A consulta não concede descobertas.
3. Clique com o botão direito para criar ou editar um PIN. Digite o nome e pressione Enter ou **Salvar PIN**. Para mover, escolha **Mover** e clique no destino com o esquerdo. **Apagar** remove o PIN. Esc cancela a edição. Há até 128 PINs por partida.
4. Na seed 42, partindo do início, procure as Ruínas da Floresta 10 aproximadamente **76 blocos à direita e 10 abaixo no mapa**, com o norte para cima. Ao chegar a 16 blocos da frente do portão, confira nome e nível recomendado. Passe o cursor no losango dourado para rever. A partir da H.2, use E junto ao portão.
5. Feche o mapa com **M** ou **Esc** fora da edição. Use **P** para salvar, retome e verifique névoa, PINs e ruínas. Partidas antigas iniciam a descoberta perto da posição atual.
6. No **F6** com [TesteContinentes.tscn](TesteContinentes.tscn), as setas e Espaço continuam alternando as camadas de diagnóstico.

[Planejamento das próximas entregas](../ROTEIRO-IA.md#blocos-da-fase-h).

## H.2 · Interiores e rolamento

1. **F5** na seed 42. A partir do início, procure as Ruínas da Floresta 10 cerca de 76 blocos à direita e 10 abaixo no mapa. Aproxime-se pelo lado sul do arco, em solo firme, e pressione **E**.
2. Siga a faixa turquesa, suba a escada e pressione **M**. Verifique a revelação por sala, a câmera e o Brumelo se já for seu companheiro. Explore um desvio dourado. **E** abre o baú e outro **E** recolhe. A arena violeta está vazia.
3. Salve com **P** no interior e retome. Você volta ao salão inicial, mantendo o mapa interno e o saque. Aproxime-se do portão dourado atrás do ponto inicial e use **E** para sair. Entre novamente e confira o baú e as salas.
4. Mantenha **W**, depois **W + Shift**, e pressione **Q**. Segure o botão esquerdo durante o giro. A arma deve começar a atacar ao terminar a esquiva. Repita soltando antes do final para cancelar a intenção. Com arco, confira o carregamento e solte para disparar.

Ajustes de duração e deslocamento em [Esquiva.cs](Exploracao/Esquiva.cs). A instância está em [Ruinas.cs](WorldGen/Ruinas.cs). O interior usa a planta v3 e o save v14.

### Portal e ornamentos da H.2

No F5, aproxime-se da face do arco turquesa e pressione **E**. Dentro, vire para trás para ver o portal âmbar. Confira a indicação de interação, as colunas e os relevos laterais, as juntas do piso e as faixas de mosaicos nos corredores.

Os modelos em [Assets/Ruins](Assets/Ruins) são editáveis no MagicaVoxel a 16 voxels por bloco. [ruinas.py](../ferramentas/ruinas.py) reproduz os oito originais e sobrescreve os respectivos arquivos. Preserve edições manuais antes de regenerar.

F5 · Entre nas ruínas e siga até o saguão. Abra M e confira as três alas. Siga jade até a arena, âmbar até o tesouro e verde até o segredo. Volte ao centro após cada percurso. Gire a câmera junto às colunas para verificar cintilação e visibilidade das lanternas.

## H.3 · Vigias das ruínas

1. F5, entre nas ruínas com arma equipada e pet. No saguão, atraia a Sentinela até a passagem, saia da vista atrás de uma coluna e confira o retorno. Desvie da flecha do Arqueiro.
2. Limpe a dupla, confira o aviso e explore as três alas. Compare dano frontal e lateral no Bastião. Saia do círculo do Conjurador e esquive para o lado na investida do Espreitador. Confira nomes, barras, portas e escadas.
3. Volte ao saguão. Confira a segurança, salve com P e recarregue. Verifique XP, ausência dos mortos e eventual saque no chão. O saque é probabilístico. Os sobreviventes retornam com vida cheia.

Ajustes em `Exploracao/Guarnicao.cs` (vida, potência, defesa, tempos, duplas e deslocamento). Dano base regional em BalanceamentoCombate. O Bastião de elite guarda a arena.

## H.3.1 · Mão livre

Ajustes em `Figuras/Avatar.cs`, dentro de `Braco`. `Apoiar` orienta a manga, `EsperaAdaga` define a prontidão e `recuo` controla o contrapeso de espada e machado. O gesto do cajado acompanha a soltura. A guarda ativa continua independente.

1. **F5** · Repita o ataque da imagem de costas e de perfil, parado e correndo. Segure e solte o ataque. Confira se o punho acompanha o tronco sem abrir para o lado ou atravessar a mochila. Alterne espada, machado, escudo, adagas e cajado.
2. **F6** · Abra [Laboratorio.tscn](Laboratorio.tscn), escolha Ataques e combos, Perfil e 0,25×. Pause com Espaço e avance com as setas. Observe a troca de mão das adagas, a folga do escudo e a palma na soltura do cajado. Confira também a corda do arco e os dois punhos nas armas grandes.

H.3 · Aventureiro de testes. Com Armas.AventureiroVersatil ativo, as teclas 1–3 seguem a arma da mochila ou do arsenal. Espada simples usa Aventureiro, espada com escudo usa Paladino, machado usa Guerreiro, adagas usam Ladino, arco usa Patrulheiro e cajado usa Mago. Sem arma não há habilidades. A ficha mantém sua classe. Saves antigos em exploração livre também usam habilidades e atingem inimigos com armas emprestadas fora da área de treino. Empréstimos não persistem. Build e teste de HUD com cajado na entrada, dentro e após sair das ruínas passaram. F5 em debug sem argumentos inicia como Aventureiro em partidas novas, preservando saves existentes. Antes da versão final, decidir se a regra ou a classe será removida.

Arco · Uma nova pressão interrompe o retorno de 0,27 s. Durante o preparo mínimo, fica reservada uma próxima puxada. Uma flecha por soltura. Build e TesteProgressao passaram. No F5, solte e volte a segurar imediatamente.

## H.3.2 · Balanceamento ofensivo

- F5 · Equipe as duas adagas pela mochila. Segure o ataque e confira um alvo por estocada. O arsenal emprestado não rola críticos. Troque pelo machado ou Battleaxe e use 1 em grupo. Com 130 de mana, cabem três usos seguidos sem regeneração, restando 25.
- F6 · Em LaboratorioProgressao.tscn, compare Agulhas, espada e machado em Equipamentos com o mesmo nível, classe e traje. O DPS inclui atributos, equipamento e chance de crítico. Os 18,23 de referência são teóricos, sem bônus de ficha, críticos, pausas ou erros de contato.
- Ajustes em Exploracao/BalanceamentoCombate.cs (Adagas, BonusBasico e DanoHabilidade), Exploracao/Armas.cs (criticoBase) e Exploracao/Habilidades.cs (Arte.Sismo).

## H.4 · Mecanismos e desafios

1. Entre pelo F5 e use **E** na chave no centro do saguão. Ela pertence às ruínas e não ocupa espaço na mochila. Siga o mosaico turquesa. Salve com P antes de abrir a grade e verifique se a chave continua disponível ao carregar.
2. Contorne as placas laranja ou saia do círculo quando ficar vermelho. Também é possível saltar ou rolar no momento do disparo. A placa escurece por três segundos.
3. Use **E** no portão de jade. Derrote o guardião coroado da arena, abra o baú central com **E** e use **E** novamente para recolher a peça. A rota verde pode permanecer fechada.
4. Na ala verde, procure a alavanca lateral na última sala antes da grade. Use **E** e vença o Espreitador de elite para liberar outro baú. A ala âmbar mantém o baú comum.
5. Com mochila cheia, o item continua no piso. Saia e retorne ou salve e carregue. Confira portas abertas, inimigos derrotados e coleta única. A retomada começa no salão de entrada.

## H.6 · Tentativas

1. **F5** · Marque um PIN no mundo e entre com **E**. Limpe uma sala, ative um mecanismo e salve com **P**. Reabra a partida. Confira a planta com **M**, o pet, a mochila e a passagem aberta. A retomada começa na entrada.
2. Morra em combate. Você deve voltar à entrada com equipamento, salas limpas e mecanismos preservados. Os sobreviventes recuperam a vida. Saia e reentre com **E** para comparar.
3. Vença o chefe, deixe o machado no chão e salve. Reabra e confira que a vitória continua registrada. No portal inicial, pressione **R** e cancele com **Esc**. Recapture o mouse e repita com **Enter** em até 6 s para iniciar outra tentativa. A confirmação também funciona no portal exterior já visitado.
4. Confira os itens de **Resgate** três blocos ao lado do início. Recolha um por vez com **E**. Confira o PIN ao sair, os inimigos renovados e um único prêmio na próxima vitória. Salve com **P** para persistir o novo ciclo.
5. **F6** · Abra `LaboratorioRuinas.tscn`. Use seed 42, entrada 9 e níveis 1, 10 e 20. Clique em **Gerar** e **Simular vitória**. Confira salas, vigias, prêmio e raridade. Repetir o clique não concede outro item. A comparação usa arma comum, traje médio e ataques básicos. O laboratório ignora o save e fixa a região de saque em 2.

Na saída do F5, procure **H.6 saída** no console. Informe tempo da visita, pico de quadro, memória e classe. A referência de 10–20 minutos é para uma exploração completa.

## H.5 · Guardião das Raízes

1. **F5** · Chave no saguão, ala turquesa, portão com E. Derrote o guarda coroado da H.4. O baú central continua disponível. Vá à parede oposta à entrada e pressione **E** no Altar das Raízes. Se o guarda já morreu nessa partida, o altar aparece ao reentrar.
2. Observe a barra superior e o recuo da câmera. Saia da marca de esmagamento, recue na varredura, desvie lateralmente da investida e evite os três círculos de raízes. Pule a onda de ruptura e procure brechas entre os estilhaços. Confira a mudança de cor e de ritmo abaixo de meia vida.
3. Mire na coroa com arco, cajado ou golpe aéreo. Ao aparecer “Núcleo exposto”, ataque o peito pela frente. O bônus de 80% substitui o contato normal no mesmo golpe. Para comparar abordagens antes de vencer, saia da sala e invoque de novo. O chefe retorna com vida cheia.
4. Recolha com **E** o machado lendário **Seiva Ancestral** onde o chefe caiu. Equipe pela mochila. Cada acerto básico em inimigo fora do treino recupera 2 de vida. Se não houver vaga, salve com P e volte após liberar espaço. O portal no lugar do altar leva ao exterior. A vitória é única por tentativa em cada entrada.
5. Ajustes de tempos, dano e vida ficam em Exploracao/Raizes.cs e Exploracao/Guarnicao.cs. Modelo e marcas em Figuras/GuardiaoVisual.cs. Altar, câmera e HUD em Terreno.Chefe.cs e Terreno.cs.

## Próximos blocos planejados

[H.7](../ROTEIRO-IA.md#blocos-da-fase-h7) cobre seres voxel e dificuldade. [I](../ROTEIRO-IA.md#blocos-da-fase-i) cobre assentamentos e companheiros. As [pranchas](../docs/DIRECAO-ARTISTICA.md#seres-voxel) são referências de produção. Controles, modelos e combate seguem na H.6.

## H.7.1 · Cascardos

F5 no exterior, com o mouse capturado. **U** leva ao Cascardo individual. **Shift + U** reúne os três na rua de treino sem ativar o modo de diagnóstico.

| Variante | Perseguição em blocos/s | Aviso | Recuperação |
|---|---:|---:|---:|
| Cascardo verde | 7,5 | 0,46 s | 0,65 s |
| Corredor laranja | 9 | 0,38 s | 0,49 s |
| Couraçado com chifre | 6,2 | 0,62 s | 0,88 s |

1. Compare ataque básico parado, recuo em linha reta e deslocamento lateral ao ver o casco acender. Teste também o rolamento com Q.
2. Com o trio, confira se dá para distinguir a próxima ameaça e se sobra espaço para reagir entre investidas.
3. No mapa, observe patas, degraus, obstáculos e retorno ao posto. Compare tempo até o primeiro ataque e golpes recebidos.

Ajustes em [Cascardo.cs](Exploracao/Cascardo.cs). Modelos em [Assets/Cascardos](Assets/Cascardos) e animações em [CascardoVisual.cs](Figuras/CascardoVisual.cs).

## H.7.2 · Vigias e elites

**F5** · Entre com E nas Ruínas da Floresta. Se a tentativa já estiver limpa, R e Enter no portal reiniciam os encontros e transferem o saque pendente à entrada.

1. No saguão, recue diante da Sentinela e corra de lado diante do Arqueiro. Inverta o sentido depois do aviso vermelho. Confira se os impactos são espaçados e se há saída.
2. Nas alas, compare ataques frontais e laterais contra o Bastião. Saia do círculo do Conjurador e esquive transversalmente à linha do Espreitador após o flanco.
3. Compare a coroa e as ombreiras do Bastião da arena e do Espreitador da sala secreta com as versões comuns. Observe encaixe de armas e mantos em movimento.

Modelos em [Vigias](Assets/Vigias), poses em [VigiaVisual.cs](Figuras/VigiaVisual.cs) e parâmetros em [Guarnicao.cs](Exploracao/Guarnicao.cs).

## H.7.3 · Vigília e Fúria

1. **F5** · Se já venceu nesta tentativa, use R e Enter no portal para reiniciar. Pegue a chave, siga pela ala turquesa, derrote o Bastião da arena e use E no altar.
2. Compare combate próximo e recuo a oito blocos. Desvie após a marca, pule a onda e confira se a direção anunciada se mantém. Teste a coroa em qualquer momento e o peito pela frente enquanto o coração brilha branco-dourado.
3. Abaixo de 50% de vida, confira fissuras, galhos, braços e mudança de ritmo. Recolha a Seiva Ancestral com E. A vitória continua única por tentativa.

[Ajustes de combate](Exploracao/Raizes.cs) · [Articulações e sinais](Figuras/GuardiaoVisual.cs) · [Módulos](Assets/Guardiao)

## H.7.4 · Salas e baús

1. **F5** · Retome uma visita anterior antes de reiniciar. Confira no mapa M as salas exploradas, o estado dos portões e os itens de resgate ao lado da entrada. Salve com P para registrar a migração.
2. Corra pelo saguão e pelas três alas. Confira portas, degraus, pilares, iluminação e teto. Abra o baú de carvalho com E e recolha o item. O baú de relíquias do guarda fica na lateral da arena.
3. Vá até o altar no fundo da arena. Após a vitória, abra o baú grande de jade com E para receber a Seiva diretamente. Se a mochila estiver cheia, ele deve permanecer disponível. Para repetir uma vitória já registrada, use R e Enter no portal.
4. **F6** · Abra LaboratorioRuinas.tscn e confira o enquadramento da planta. O laboratório mostra o esquema, sem renderizar os baús em 3D.

## H.7.5 e H.7.6

1. **F5 · Cajado**. Use uma habilidade e segure o botão esquerdo durante o gesto. Confira se o disparo emenda e continua sem outro clique. Repita soltando antes do fim para cancelar a reserva. Com arco, a flecha deve carregar e só disparar ao soltar. Compare também com ataque rápido, salto, investida e rolamento.
2. **Guardião**. No portal use R e Enter se precisar renovar a tentativa. Observe a contagem de golpes no topo. Na Vigília, espere duplas. Na Fúria, espere trios e marcas âmbar. O núcleo deve ficar branco-dourado ao terminar a série. Aproveite a abertura frontal.
3. Esquive lateralmente da carga e prepare-se para a varredura. Saia do esmagamento e pule a onda. Desvie das raízes e procure brechas entre os estilhaços. Confira se as áreas e os sons coincidem com o dano.

[Ataques](Exploracao/Raizes.cs) · [Efeitos](Figuras/GuardiaoVisual.cs) · [Reserva de ataque](Terreno.Disparo.cs)

Ajuste H.7.6 · Projéteis do cajado e Bola de Fogo passam de 21 para 35 blocos/s. Dano, alcance e cadência preservados. Ajuste aprovado.

## H.7.7

No F5, equipe o cajado do Mago e use 2 durante um salto e durante uma queda. Confira se atravessa o ar na horizontal, para antes de paredes e volta a cair sem a velocidade anterior. O primeiro pouso fica marcado para isenção de futuro dano de queda. O jogo ainda não aplica esse dano.

Na ruína, aproxime-se dos vigias pelo corredor, recue e volte. Compare um duelo e um grupo, confira a leitura dos avisos e saia pelo portal. Veja na saída do Godot a linha H.6 saída com tempo, golpes e esquivas. Para consultar o DPS básico, abra LaboratorioRuinas.tscn pelo F6.

## I.1 · Civilizações

1. No F5, abra M, use Ver mundo e Ver completo. Passe o mouse sobre as casas azuis para ler nome, porte e quantidade de construções.
2. Na seed 42, procure Alta Pedra (363, 913), ao norte de Vila Cedro (397, 702). Marque um PIN com o botão direito. Volte à exploração e siga a estrada. Confira a passagem nas pontes e o acesso à rua central.
3. Abra M novamente, confira a área revelada, salve com P e retome pelo F5. Verifique o PIN, o pet e a posição. Em outras seeds a quantidade e o trajeto podem variar.

Em saves anteriores, uma posição ocupada pela nova geração pode levar o personagem à praça inicial.

### Mapa interno das ruínas

No F5, pressione M na entrada, no saguão e após explorar uma ala. Confira o enquadramento automático, o indicador branco de direção e os símbolos da legenda. As pontas douradas indicam caminhos ainda não revelados. O cabeçalho mostra o local atual ou a sala sob o cursor. M volta ao jogo.

## I.2 · Arquitetura

No F5 da seed 42, abra M e marque Alta Pedra (363, 913) ou Vale da Lua (745, 902). A Vila Cedro da missão inicial mantém a planta anterior.

1. Aproxime-se pela estrada e confira se fachadas, telhados e chaminé permanecem alinhados na troca de distância.
2. Na praça, procure a placa de caneca a sudoeste, o toldo do mercado a sudeste e a ferraria a nordeste. Entre, contorne os móveis e volte à rua.
3. Compare as residências das extremidades de Alta Pedra com um acampamento. Confira a escala da mobília, o espaço de passagem e a câmera. Não há atendimento comercial nesta etapa.

Na revisão de espaço da I.2, compare a praça de Alta Pedra e a de Vale da Lua. Corra entre os prédios e gire a câmera junto à fonte. Os centros da seed 42 permanecem nos mesmos pontos. A Vila Cedro e os acampamentos mantêm o tamanho anterior.

## I.3 · Habitantes

1. Abra o F5 na seed 42. Em Vila Cedro, procure quatro moradores nas casas laterais e na rua. Confira Nara na casa do telhado azul.
2. Aponte para um morador próximo e pressione E. Observe a pausa, converse novamente e compare as falas com uma fruta na mochila ou com o Brumelo como pet.
3. Em Alta Pedra ou Vale da Lua, compare a taverna, o mercado e a ferraria. Se o prédio estiver vazio, procure a pessoa na rua. Atravesse a porta enquanto ela passa.
4. Salve com P e reabra o F5. Confira nome, aparência e profissão. A rotina reinicia, então a pessoa pode estar em outro ponto do trajeto. As transações ficam para a I.4.

## Prévia no editor em planejamento

Hoje o laboratório monta os avatares ao executar a cena. A [I.3.3](../docs/etapas/I.3.3.md) propõe uma galeria na aba 3D com controles no Inspetor, sem precisar iniciar o jogo. A galeria ainda não existe. [Propostas visuais das três espécies](../docs/DIRECAO-ARTISTICA.md#propostas-femininas).

## I.3.1 · Moradoras

No F5 com a seed 42, procure Lia do Vale na casa a noroeste da praça de Vila Cedro, porta (389, 710), ou no trajeto até a rua. Confira a trança roxa lateral e o rosto sem barba durante a caminhada. Use E e compare com Nara na casa do telhado azul. Confira coques e rabos altos nas Vareli e tranças duplas nas Brumor. Ao retomar uma partida anterior, os NPCs recebem o visual atualizado sem recriar o mundo.

## I.3.1.1 · Nomes dos NPCs

No F5, observe a praça de Alta Pedra na seed 42. Alinhe dois ou três moradores na câmera e alterne a mira. Aproxime-se para ler o nome completo e recue para conferir a abreviação e o desaparecimento. Compare fundos claros e escuros e confira o marcador da Nara em Vila Cedro quando a missão estiver disponível.

## I.3.2 · Estilos do jogador

1. Abra Criacao.tscn e pressione F6. Compare Masculino e Feminino nos seis modelos e em Manual. Arraste a prévia e use a roda para ampliar.
2. Experimente Esbelto, tranças, barba e olhar. Escolha uma classe, alterne entre as opções e volte à aparência para conferir suas escolhas.
3. Confirme para explorar. Compare o cabelo com e sem elmo e use uma arma de duas mãos. F2 retorna à criação.
4. F5 retoma a partida salva. O teste de criação usa o mesmo espaço de salvamento. Se quiser preservar outra partida, não confirme sua substituição. A primeira atualização de uma partida antiga para v15 mantém o backup anterior.

No F6 de Criacao.tscn, escolha Guerreiro feminino (espécie Anão) com tranças curtas. Gire até o perfil e confira têmporas, orelhas e nuca. Alterne somente a espécie e compare pele, cabelo e íris com as amostras.

I.3.2.1 — F6 em Criacao.tscn. Use Aventureiro feminino, Humano regular, Longo escuro, sem barba, olhar aberto, íris âmbar e túnica. Compare frente e perfil com Médio e Franja. Confira ombros em movimento e encaixe do elmo pelo F5.

## I.3.3 — Galeria no editor

Abra res://Galeria.tscn na aba 3D, selecione a raiz Galeria e use F para centralizar. Aproxime com a roda. No Inspetor, Comparar oferece Estilos, Espécies, Jogador e morador, Três vistas, Só jogador e Só morador. Estilos mantém o mesmo cabelo e roupa. Espécies mantém o mesmo corpo. Três vistas fixa os ângulos. Selecione Morador em um dos modos com NPC. Elmo e armadura afetam apenas o jogador.

Alterne Longo, tranças, elmo e armadura. Confira orelhas, pescoço e mochila. Clique em Atualizar várias vezes e reabra a cena. Confira se a quantidade permanece estável e veja os milissegundos de montagem na Saída. A galeria é estática. Para validar movimento, use F6 em Laboratorio.tscn para andar, correr, nadar e atacar. No F5 confira moradores, portas, diálogos e retomada de partida.

## I.4 — Economia pelo F5

1. Na seed 42, procure Nilo do Vale em Vila Cedro, perto da porta (405, 694) ou no caminho à rua. Mire e pressione E. Uma partida nova ou anterior à v16 começa com 60 moedas.
2. Compre o arco por 24 e confira 36 na mochila. Venda o arco desequipado por 12. Salve com P e reabra. Confira 48 moedas e recompre o arco no mesmo comerciante.
3. Em Alta Pedra, procure Lia Pedraverde na taverna (352, 907). Com algum recurso faltando, teste infusão ou descanso. Confira o saldo e os recursos. Esc fecha a loja. Abra I ou C depois de sair.

## I.4.1 — Loja pelo F5

Na seed 42, use E com Nilo do Vale em Vila Cedro. Confira o rosto do próprio morador, o saldo e o catálogo de carpintaria. Troque entre arco e cajado, arraste a prévia e confira as diferenças com sua arma equipada. Selecionar não deve cobrar. Clique em Comprar, confira Vender, saia com Esc e use I para conferir a mochila. Salve com P fora da loja.

Em Alta Pedra compare as cores de feira e ferraria. Confira também o painel de recuperação de Lia Pedraverde. Revise enquadramento, textos e rotação na resolução habitual.

## I.5 — Companheiros pelo F5

1. Se ainda não tiver o Brumelo, colha uma fruta com F e ofereça com G perto dele. Uma partida antiga com o pet já começa com a amizade.
2. Colha uma erva com F. No exterior, olhe para uma clareira seca e pressione G. Aproxime-se do Luneco e pressione G novamente. Apenas a oferta consome a erva. Se sair de perto antes de domar, ultrapasse 24 blocos e tente novamente.
3. G alterna os dois no mundo aberto. Confira nome, visual e trilha com Tab. Percorra 100 blocos com um deles e compare os níveis. Contorne árvores e paredes.
4. Entre na ruína, sofra uma derrota e confira o retorno do ativo. Salve com P, reabra e confira as duas trilhas após sair pelo portal.

## I.6 — Integração pelo F5

1. Com os dois pets domesticados, abra I → Pets e chame o Brumelo. O outro entra em reserva. Use G para alternar também nas ruínas. A troca conserva o vínculo de cada um.
2. Na seed 42, fale com Nara na casa azul de Vila Cedro. Consulte Tab e leve o Brumelo a Nilo do Vale, na carpintaria perto de (405, 694). Use E, confira o crédito de 12 moedas e compre uma peça. Saia, salve com P e reabra. Confira saldo, peça e pet. Repetir a conversa não concede novas moedas.
3. Atraia um Cascardo no campo, afaste-se mais de 12 blocos do posto e passe brevemente atrás de uma árvore. Confira perseguição, perda do alvo e retorno.
4. Para medir, fique parado na praça com moradores em vista e pressione Shift+F1. Espere a mensagem de conclusão. Repita no exterior e compare as duas linhas I.6 na Saída do Godot.

## Fase J

[Roteiro da fase J](../ROTEIRO-IA.md#blocos-da-fase-j). As instruções históricas de abertura direta pelo F5 passam a exigir a seleção do perfil. Veja a [separação entre aventura e treino](#j3--início-da-aventura).

## J.1 · Perfis

1. F5 — confira a lista, o nível, a classe, a data e a prévia giratória. Sem partida válida, Continuar fica desativado. O save antigo válido é importado automaticamente.
2. Nova partida — escolha um mundo conforme a J.2. Esc cancela a criação. Confirme nome, aparência e classe. O primeiro registro é automático.
3. Altere a mochila, pressione P e depois I → Salvar e sair para voltar ao menu. Crie outro personagem de mesmo nome e aparência diferente.
4. Selecione cada linha e use Continuar. Confira identidade, posição e itens. Reinicie pelo F5 para verificar a ordem das sessões.

Arquivos em user://perfis/<GUID>.perfil. Se a leitura falhar, Recuperar cópia restaura a versão anterior válida. Evite alterar saves reais para testar. Encerrar à força pelo editor pode perder alterações após a última gravação.

## J.2 · Mundos

1. F5 → selecione um personagem → Mundos. Confira o mundo atual, use Copiar dados e anote o identificador. Continuar abre o último par salvo.
2. Use + Novo mundo. Sorteie ou digite uma semente inteira de 32 bits, inclusive zero. Pode colar os dados copiados da mesma versão do gerador. Criar e entrar mantém o personagem. Uma seed repetida cria uma nova instância.
3. Marque um PIN com M, confira mochila e pets e use I → Salvar e sair. Volte ao primeiro mundo. Confira posição, marcadores e baús. Retorne ao segundo e confira o PIN.
4. Nova partida → escolha uma linha existente → Criar personagem. Compare a geografia e confirme que o PIN do outro perfil está ausente. Voltar ou Esc retorna aos perfis na seleção de mundos.

Em partidas de versões antigas, use Continuar e Salvar e sair antes de viajar. O catálogo é local. Compartilhar a seed reproduz o terreno sem transferir a partida.

## J.3 · Início da aventura

1. F5 → Nova partida → escolha o mundo. Edite a aparência e alterne as classes. Confira arma, três habilidades e custo de mana. Voltar à aparência preserva a edição. Esc cancela antes de gravar.
2. Confirme e confira a arma equipada, 60 moedas na mochila (I), recursos cheios e habilidades 1–3. Teste ataque e esquiva. F1 mostra controles, Tab detalha a missão, F coleta e G oferece. Procure o Brumelo na clareira e Nara na casa de telhado azul.
3. Na aventura, X, T e U não abrem treino nem teleportam. M mostra exploração e PINs. Use I → Salvar e sair, alterne de mundo e confira que o saldo e as peças não se renovam.
4. F5 → Desenvolvedor em depuração. Use T, X, U, Z, kits na mochila e mapa completo. Salve e saia. Continuar deve retomar o perfil normal intacto. F6 em Criacao.tscn ou Laboratorio.tscn mantém os ensaios avulsos.
