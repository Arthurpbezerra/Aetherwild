# Fase D.2 — Identidade gráfica e renderização

**Aprovada até a 24o.** A [D.3](D.3.md) planeja o trabalho sobre as pendências de paisagem. O autor escolheu B · Vibrante. A 24i aplica essa direção à exploração. Executar uma linha por entrega. Antes de cada comparação, fixar semente, câmera, exposição inicial, percurso e resolução. Repetir as vistas com o efeito ligado e desligado. Consultar a [direção artística](../DIRECAO-ARTISTICA.md) e o [protocolo](../DESEMPENHO.md).

| Etapa | Escopo | Critérios de aceitação |
|---|---|---|
| 24h | Capturar a referência da 24g e comparar propostas de fantasia voxel vibrante. Inventariar materiais sem iluminação, capacidades do renderizador e alternativas de custo. | Mostrar a mesma vila, interior, margem e bosque sob luz quente e sombra fria, com opção de contraste mais suave. Conferir pele, roupa, cores dos biomas e clareza da coleta. Registrar a escolha do autor e o orçamento por perfil antes de seguir. |
| 24i | Ajustar materiais, sol e luz ambiente. Projetar sombras do terreno, personagens e objetos. | Conferir contato dos pés e móveis, interiores legíveis, ausência de vazamento, cintilação ou escurecimento duplo. Comparar alcance e custo das sombras. |
| 24j | Harmonizar a oclusão já gravada nas malhas com sombras de contato. Avaliar oclusão adicional onde houver suporte. | Conferir cantos, frestas, folhas e objetos pequenos em câmera parada e em movimento. Verificar halos e manter alternativa de baixo custo. |
| 24k | Criar shaders de água e vento com movimento suave das folhas e base fixa. | Testar margem, natação, mergulho, transparência e vegetação em blocos vizinhos. Preservar a mira, a coleta e o estado dos frutos. |
| 24l | Compor céu, nuvens estilizadas, névoa e distâncias configuráveis de visão. Separar a paisagem distante da simulação próxima. | Comparar mirante, travessia de chunks e costa. Medir alcance em blocos, memória e carregamento. Evitar buracos e surgimento abrupto de objetos. |
| 24l.1 | Remover o pontilhado e ampliar o alcance com LOD de árvores, povoado e vegetação. | Comparar quatro alcances, mirante, costa e travessia. Preservar a simulação e medir custo no F5. |
| 24m | Ajustar exposição, contraste, saturação e brilho seletivo. | Comparar luz, sombra, interior e visão subaquática. Preservar detalhes claros, tons de pele, vermelhos da fruta e leitura da interface. Permitir desligar o brilho. |
| 24n | Comparar AA desligado e modos disponíveis no renderizador. Configurar qualidade, sombras, distância e efeitos. | Avaliar bordas de telhados, folhas e cabelo com giro de câmera. Medir nitidez e custo. Aplicar, restaurar padrões e reabrir opções persistidas fora da partida. |
| 24o | Otimizar instâncias, transições de nível de detalhe e perfis Baixo, Médio, Alto e Ultra. | Documentar por perfil os efeitos, alcance e tempos de quadro. Repetir a rota da 24g e testar mudanças de perfil, regeneração, memória e salvamento. Registrar limites de hardware e parar antes da fase E. |

Preservar a aparência do Modelo D, os controles F5, F6 e M, as colisões, a geração por semente e os arquivos de partida. Escolher técnicas com base nas medições. Uma troca de renderizador requer avaliação de compatibilidade e decisão registrada.

## 24h · Escolha e orçamento

**B · Vibrante** foi escolhida pelo autor. [Comparação](../../jogo/testes/etapa-24h/comparacao.png), [materiais](../ARQUITETURA.md#24h--inventário-gráfico) e [protocolo](../DESEMPENHO.md#24h--comparação-visual). Verificar o telhado de Nara, pele e roupa, contraste dentro da casa, margem, bosque e frutos a quatro blocos. Usar a opção A como controle. A água mantém sua animação durante as capturas, então as ondulações podem mudar entre imagens.

Orçamento experimental por perfil para planejar a fase. Para todos, manter a meta de 60 FPS, média de até 16,67 ms e processo até 1 GiB no desktop de teste. O limite adicional para efeitos vale dentro do tempo total e depende da folga medida em A. Não ativar um efeito que exceda essa folga. São propostas de custo, sem mudança de configuração ou garantia em outras GPUs.

| Perfil futuro | Tempo adicional máximo para efeitos | Prioridade de avaliação |
|---|---:|---|
| Baixo | 0,5 ms | Cor e leitura das silhuetas |
| Médio | 1,5 ms | Luz e contato próximo |
| Alto | 3 ms | Sombras, água e recorte |
| Ultra | 5 ms | Alcance e refinamento se houver folga |

A, B e C são estilos de comparação, independentes dos perfis de qualidade. Os perfis foram avaliados na 24o.

## 24i · Validação

[Exploração](../../jogo/PROJETO.md#24i--sol-e-sombras-no-f5) na semente 42. A cor B foi mantida em todas as [comparações](../../jogo/testes/etapa-24i/comparacao.png). A, B e C nos arquivos da 24i identificam **alcances** de sombra desligado, 24 e 48 blocos respectivamente. [Registro das câmeras](../../jogo/testes/etapa-24i/vistas.log). O teste enviou K três vezes e conferiu retorno à opção inicial sem deslocamento.

- O terreno, a figura, o arbusto e o telhado projetam sombra. As botas tocam o piso e o recorte acompanha o personagem. O ajuste de viés reduziu listras no rosto. No bosque, o alcance maior cobre mais árvores distantes.
- Nara, a cama, a cadeira e a estante ficaram legíveis. Os pés dos móveis estão no piso, sem faixa de sol atravessando o teto nas vistas verificadas. Móveis na sombra do telhado recebem luz ambiente e local, sem sombra solar redundante. As luzes locais não bloqueiam a luz em paredes. As capturas não excluem vazamentos em todos os ângulos.
- Em sete posições de câmera no eixo lateral, ida de 0,09 bloco e retorno em passos de 0,015, não se observou cintilação ampla. Comparar [início](../../jogo/testes/etapa-24i/movimento-00.png), [extremo](../../jogo/testes/etapa-24i/movimento-06.png) e [retorno](../../jogo/testes/etapa-24i/movimento-12.png). Amostragem a cada cinco pixels em X e Y, 35.574 pontos. Nove diferiram em mais de 8 níveis de 255 em algum canal entre início e retorno. Há variação residual. A checagem abrange o enquadramento testado.
- [Medições e limites](../DESEMPENHO.md#24i--sombras-solares). A etapa 24i foi aprovada no commit d0fcab6.

## 24j · Validação

A [cena do F5](../../jogo/PROJETO.md#24j--oclusão-ambiente-e-sombras-de-contato) alterna com O entre o modo completo e o leve. O [ensaio visual](../../jogo/testes/etapa-24j/vistas.log) manteve a cor B e o alcance solar de 24 blocos. Foram nove enquadramentos em cada uma das três condições. A é o modo leve, B é o completo e C é o teste isolado do SSAO nativo. A grade suavizada é comum a todas.

- [Teste de quina](../../jogo/testes/etapa-24j/grade.log) confirmou a mudança na intensidade da oclusão, a manutenção das diagonais e a preservação da área iluminada.
- [Quarto leve](../../jogo/testes/etapa-24j/quarto-A.png), [completo](../../jogo/testes/etapa-24j/quarto-B.png) e [SSAO](../../jogo/testes/etapa-24j/quarto-C.png). O apoio de móveis e botas ficou mais evidente no completo. O exame visual das frestas, folhas, pedras e frutos não mostrou halos largos nas vistas inspecionadas.
- No modo completo, a câmera percorreu 0,10 bloco de lado e voltou em oito passos. A cada cinco pixels nos dois eixos, foram comparados 35.574 pontos antes e depois. Diferença acima de 8 níveis em qualquer canal ocorreu em zero pontos no [quarto](../../jogo/testes/etapa-24j/giro-quarto.png), zero no [bosque](../../jogo/testes/etapa-24j/giro-bosque.png) e 16 na [coleta](../../jogo/testes/etapa-24j/giro-coleta.png). O teste não exclui pequenas variações em outros ângulos ou terreno irregular.
- Regressões de animação, exploração e água passaram. [Medições](../DESEMPENHO.md#24j--oclusão-e-contato). 24k não iniciada.

## 24j · Validação

[Ensaio na cena do F5](../../jogo/testes/etapa-24j/vistas.log) com nove vistas em três condições. [Leve](../../jogo/testes/etapa-24j/quarto-A.png), [completo](../../jogo/testes/etapa-24j/quarto-B.png) e [SSAO experimental](../../jogo/testes/etapa-24j/quarto-C.png). O contato local ficou mais evidente nos apoios da cadeira. Sem halos largos nas folhas, frestas ou objetos conferidos. Após deslocar a câmera 0,10 bloco e voltar, de 35.574 pontos por vista, zero no quarto, zero no bosque e 16 na coleta diferiram em mais de 8 níveis em algum canal. A avaliação cobre só os enquadramentos testados.

Passaram grade, animação, exploração e água. [Custos e limitação da amostra C](../DESEMPENHO.md#24j--oclusão-e-contato). A [triagem curta](../../jogo/testes/etapa-24j/triagem.log) completou o percurso em 9,99 segundos. Na rotina, priorizar essa opção e testes específicos.

## 24k · Validação

Cena principal com seed 42. [Nado](../../jogo/testes/etapa-24k/nado.log) conferiu flutuação, mergulho, retorno e saída pela margem. O fundo permanece legível na [superfície](../../jogo/testes/etapa-24k/superficie.png) e na [visão submersa](../../jogo/testes/etapa-24k/submersa.png). [Coleta](../../jogo/testes/etapa-24k/coleta.log) e [retomada](../../jogo/testes/etapa-24k/retomada.log) confirmaram mira, troca do arbusto, bloqueio da segunda coleta e oferta ao Brumelo. O teste de duas seções adjacentes confirmou pesos iguais na junção, livres no topo e fixos junto ao apoio. [Triagem](../DESEMPENHO.md#24k--água-e-vento).

## 24l · Validação

[Ensaio na cena do F5](../../jogo/testes/etapa-24l/vistas.log) com seed 42. H alternou 144, 192 e 96 blocos, com os mesmos 16 chunks e hash do mundo. Comparação do [mirante sem fundo](../../jogo/testes/etapa-24l/mirante-sem-fundo.png) com [144 blocos](../../jogo/testes/etapa-24l/mirante144.png), [costa curta](../../jogo/testes/etapa-24l/costa96.png) e [longa](../../jogo/testes/etapa-24l/costa192.png). Sem buracos visíveis nas amostras [antes](../../jogo/testes/etapa-24l/antes.png) e [depois](../../jogo/testes/etapa-24l/depois.png) da troca de janela em X=496. Capturas pontuais não garantem ausência de mudanças bruscas em todos os trajetos.

[Natação](../../jogo/testes/etapa-24l/nado.log) confirmou mergulho, saída pela margem e retorno à névoa terrestre. [Triagem e repetição](../DESEMPENHO.md#24l--horizonte).

## 24l.1 · LOD e alcance

[Validação na cena principal](../../jogo/testes/etapa-24l.1/vistas.log) com a seed 42. O pinheiro em (477,722) aparece inteiro a [41 blocos](../../jogo/testes/etapa-24l.1/pinheiro41.png) e simplificado a [105 blocos](../../jogo/testes/etapa-24l.1/pinheiro105.png). As vistas do mirante com H mantiveram 16 chunks e o mesmo hash. Comparadas a fronteira em X=496 e a costa em 192 e 768 blocos. As capturas não mostraram pontilhado. O LOD distante aproxima volumes e pode produzir mudanças de forma nas bordas da janela. [Medições e pico na travessia](../DESEMPENHO.md#24l1--lod).

## 24m · Validação

[Ensaio no F5](../../jogo/testes/etapa-24m/vistas.log) com câmera fixa por par, seed 42 e 1152 × 768. Comparação do original e Vibrante em seis vistas. O rosto manteve os tons de pele, o cacho vermelho ficou legível a quatro blocos e o bosque conservou detalhe na sombra. Conferidos também o quarto, a lanterna da praça e o mergulho. A interface permanece acima do filtro. A tecla B manteve a correção de cor.

[Lanterna com brilho](../../jogo/testes/etapa-24m/lanterna-B.png) e [sem brilho](../../jogo/testes/etapa-24m/lanterna-sem-brilho.png). Efeito discreto. Na área central de 308 × 308, 147 pixels variaram mais de 0,01 no canal vermelho. [Triagem de desempenho](../DESEMPENHO.md#24m--cor-e-brilho).

## 24n · Validação

[Cena principal](../../jogo/testes/etapa-24n/vistas.log) com [menu F3](../../jogo/testes/etapa-24n/menu.png). Cancelar preservou os valores, aplicar gravou seis opções sem deslocar o jogador e um [segundo processo](../../jogo/testes/etapa-24n/retomada.log) confirmou a leitura e restaurou os padrões. Arquivo de teste separado da partida e das preferências pessoais. Comparadas quatro opções nos giros sobre telhado, cabelo e folhas. [Nitidez e desempenho](../DESEMPENHO.md#24n--msaa).

## 24o · Validação

[Menu](../../jogo/testes/etapa-24o/menu.png) e [quatro perfis](../../jogo/testes/etapa-24o/perfis.log) na cena principal. Conferidos troca de perfil, preservação do estilo, reutilização dos planos, retorno com 16 chunks, fila vazia, hash do terreno e integridade dos lotes regenerados. [Salvar](../../jogo/testes/etapa-24o/salvar.log) e [reabrir](../../jogo/testes/etapa-24o/carregar.log) em processos separados confirmaram Ultra persistido, fruta colhida, bloqueio de coleta repetida e missão do Brumelo. [Limites da triagem](../DESEMPENHO.md#24o--perfis).

### Pendências das imagens do autor

- O [gerador](../../jogo/WorldGen/Povoado.Modelos.cs) marca a cobertura com 112. [Terreno.Paisagem.cs](../../jogo/Terreno.Paisagem.cs) escolhe o maior Z e ignora a coluna inteira quando o topo é 112. Telhas são desenhadas separadamente a cada dois blocos com substitutos de 1,04 bloco. Revisar paredes por faixa visível e cobertura contínua.
- [Horizonte](../../jogo/Horizonte.gdshader) recebe cor opaca amostrada a cada quatro blocos. A [água local](../../jogo/Agua.gdshader) tem reflexo, transparência e ondas. A fronteira acompanha os chunks. Recomenda-se uma máscara de água distante com cor e reflexos compartilhados e uma faixa de transição.
- Diagnóstico registrado sem implementar essas correções. Fase E não iniciada.
