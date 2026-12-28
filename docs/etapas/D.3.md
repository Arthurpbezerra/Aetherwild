# Fase D.3 — Continuidade da paisagem

**D.3 concluída.** 24p a [24v](#24v) aprovadas, com ressalva no Baixo. Referência nas [pendências da 24o](D.2.md#pendências-das-imagens-do-autor). [D.4](D.4.md) não iniciada.

## Referência para comparar

Usar o F5 com seed 42 e registrar posição, orientação, resolução e perfil. Reproduzir a aproximação da Vila Cedro pela margem com o indicador próximo de 84 blocos. Usar a captura do autor como referência visual, pois a distância sozinha não fixa a câmera. Registrar o enquadramento reproduzível antes da correção. Repetir de ida e volta, com câmera baixa e elevada. Comparar primeiro no Ultra e conferir o padrão Médio. Usar o mesmo enquadramento, luz e cores nos pares.

A janela atual de 128 × 128 blocos se desloca em seções de 32. A transição pode surgir a cerca de 48 a 80 blocos em um eixo. O limite de 768 do Ultra é o horizonte. O objetivo é enxergar uma paisagem coerente mesmo quando o jogador está fora da área detalhada.

## Entregas e critérios de aceitação

| Etapa | Trabalho delimitado | Evidência para aceitar |
|---|---|---|
| 24p | Reconstituir a fachada distante a partir dos intervalos visíveis da coluna. Preservar vãos e postes. Conferir dimensões, orientação e encaixe de telhas e cumeeiras. | Testar coluna com parede sob marcador 112, coluna só com marcador e abertura real. Verificar as cinco casas de frente, lado e acima. A 84 blocos, telhados apoiados, sem faixas vazias, inclusive o azul. Aproximar até entrar na casa de Nara. |
| 24q | Separar água e terreno no horizonte. Usar nível, paleta e resposta ao ângulo de visão compatíveis com a água local. Fazer a transição sem duplicar superfícies. | Cruzar uma fronteira sobre água no rio, lago e costa. Conferir rasos, profundidade, reflexo e margens de ambos os lados. Sem corte retangular de cor ou altura, cintilação ou mudança de flutuação, mergulho e retorno à superfície. |
| 24r | Refinar a representação do relevo distante com amostras coerentes nas bordas. Conservar o traçado de caminhos, margens e platôs. | Comparar mirante e encostas em movimento. Procurar rampas artificiais, faixas, frestas e caminhos interrompidos. Conferir a conexão com os alicerces e a água da 24q. |
| 24s | Refinar volumes de tronco, galhos e copa por espécie. Posicionar vegetação baixa e pedras sobre a superfície representada. | Rever o pinheiro em (477,722) a 41 e 105 blocos e comparar carvalho e árvore seca. Verificar bases, vento e silhuetas ao cruzar seções. Preservar mira, coleta e variante colhida após recarregar. |
| 24t | Ensaiar uma faixa de detalhe visual além da simulação. Priorizar o que está perto da câmera e limitar geração, transferência e memória. | Medir o raio efetivo por perfil no eixo e na diagonal, incluindo troca pelo F3 e H. Confirmar que o detalhe ampliado não cria colisões, entidades ou fontes de coleta extras. Ao reduzir o perfil, liberar recursos excedentes. |
| 24u | Coordenar a substituição entre representações quando a próxima estiver pronta. Investigar pausas na volta à vila antes de escolher uma otimização. | Cruzar fronteiras nos dois sentidos e inverter a câmera durante carregamento. Sem buracos, objetos duplicados ou pontilhado reaparecendo. Correlacionar quadros lentos com tarefas, instalação, GPU e coleta de memória. Registrar picos sem explicação e comparar antes/depois das mudanças justificadas. |
| 24v | Reunir as regressões visuais e funcionais. Validar perfis, persistência e custo da paisagem. | Repetir a rota da 24g, alternar perfis, voltar à origem e reabrir a partida. Conferir mapa, vila, pet, inventário, água e integridade do mundo. Publicar alcance medido, tempos de quadro, memória após retorno, limites e pendências por dispositivo. |

Na referência anterior à 24p, [Povoado.Modelos.cs](../../jogo/WorldGen/Povoado.Modelos.cs) usa 112 para ocupação lógica acima das paredes. [Terreno.Paisagem.cs](../../jogo/Terreno.Paisagem.cs) examinava apenas o topo e representava módulos espaçados em dois blocos por caixas de 1,04. Na 24q, comparar [Agua.gdshader](../../jogo/Agua.gdshader) e [Horizonte.gdshader](../../jogo/Horizonte.gdshader). Antes da 24q o segundo recebia apenas cor e altura do terreno, sem nível separado da água. Preservar o gerador, a física e o formato da partida.

## Hipóteses de alcance da 24t

Valores em blocos para ensaio. A simulação permanece inicialmente em 16 chunks. O raio visual parte da câmera e é limitado pela borda do mundo.

| Perfil | Raio de detalhe a ensaiar | Horizonte da 24o |
|---|---:|---:|
| Baixo | 64 | 192 |
| Médio | 96 | 320 |
| Alto | 160 | 512 |
| Ultra | 224 | 768 |

Aumentar o raio aos poucos. Dobrá-lo pode quadruplicar a área desenhada. Se o orçamento for excedido, registrar o maior raio sustentável e comparar uma representação intermediária. Corrigir falhas do nível distante mesmo que um raio maior as esconda. Seguir o [protocolo de desempenho](../DESEMPENHO.md) e distinguir triagem curta de medição sustentada.

## Validação conjunta

[Ensaio no F5](../../jogo/testes/etapa-24pq/vistas.log), seed 42. Os enquadramentos foram reconstruídos com a referência de 84 blocos, sem coordenadas exatas da captura do autor.

- **24p**. Passaram os casos de coluna só com marcador, parede com vão e verga nas cinco casas. Inspeção da vila de [frente no Médio](../../jogo/testes/etapa-24pq/frente1.png), [Ultra](../../jogo/testes/etapa-24pq/frente3.png), [lado](../../jogo/testes/etapa-24pq/lado.png) e [acima](../../jogo/testes/etapa-24pq/acima.png). Coberturas apoiadas e fileiras contínuas. [Regressão](../../jogo/testes/etapa-24pq/vila.log) de aproximação, cinco interiores, conversa com Nara e gravação isolada.
- **24q**. No Ultra, deslocar o centro da janela dois blocos com câmera fixa para comparar o mesmo ponto antes e depois da instalação. Passaram nível e cor no rio (576,583), lago (128,330) e costa (192,880). O quadrado central de 8 × 8 exclui folhas que contaminavam a leitura de 16 × 16 no lago. Maior diferença das médias RGB arredondadas por canal de 6/255. Sem corte retangular nas imagens comparadas. As capturas não excluem cintilação em todos os movimentos. [Natação e mergulho](../../jogo/testes/etapa-24pq/nado.log) preservados.

[Desempenho](../DESEMPENHO.md#24p-e-24q). Aprovadas em `3ce6de2`.

## 24r e 24s

Cena do F5, seed 42, 1152 × 768. [Vistas](../../jogo/testes/etapa-24rs/vistas.log) com 16 seções e hash idêntico nos quatro alcances. Aguardando aprovação.

- 24r. Mirante em (527,737) com câmera elevada 24 blocos olhando para (-1, -0,29, 0,15). Deslocamento de 12 quadros no Econômico. Em (495,737) e (496,737) no Médio a janela mudou de seção. Nas amostras não observei rampas interpoladas, faixas artificiais ou frestas. [Vila no Ultra](../../jogo/testes/etapa-24rs/frente3.png) e [vista lateral](../../jogo/testes/etapa-24rs/lado.png) com caminho e alicerces apoiados. [Rio, lago e costa](../../jogo/testes/etapa-24rs/agua.log) passaram na comparação de nível e cor.
- 24s. Pinheiro (477,722) a [41](../../jogo/testes/etapa-24rs/pinheiro41.png) e [105 blocos](../../jogo/testes/etapa-24rs/pinheiro105.png). [Carvalho](../../jogo/testes/etapa-24rs/Carvalho.png) e [árvore seca](../../jogo/testes/etapa-24rs/Morta.png) fora da janela. As copas distantes continuam mais simples que as locais. [Vento, apoio e coleta](../../jogo/testes/etapa-24rs/coleta.log) e [retomada com arbusto colhido e missão](../../jogo/testes/etapa-24rs/retorno.log) passaram antes da compactação final do terreno. Depois dela foram repetidos os ensaios visuais, de água e [desempenho](../DESEMPENHO.md#24r-e-24s).

## 24t

[Ensaio](../../jogo/testes/etapa-24t/raios.log) na cena do F5, seed 42, mirante (527,737), câmera elevada 35 blocos, direção (-1, -0,33, 0,15). Mínimo de quatro direções por grupo, em passos de um bloco até a primeira seção sem detalhe. As seções inteiras explicam a cobertura acima do alvo.

| Perfil | Alvo | Eixo | Diagonal | Seções extras |
|---|---:|---:|---:|---:|
| Baixo | 64 | 65 | 88 | 5 |
| [Médio](../../jogo/testes/etapa-24t/1.png) | 96 | 97 | 112 | 25 |
| Alto | 160 | 161 | 178 | 85 |
| [Ultra](../../jogo/testes/etapa-24t/3.png) | 224 | 225 | 248 | 169 |

F3 aplicou Baixo e Ultra. H alternou para Médio, Alto e de Ultra para Baixo. Após esvaziar as filas, o hash do mundo e os 16 lotes interativos permaneceram idênticos. As seções extras continham exclusivamente nós de malha, sem fontes, colisores ou entidades. A redução removeu 164 nós de seção em 41 quadros. [Coleta e gravação](../../jogo/testes/etapa-24t/coleta.log), [retomada e missão](../../jogo/testes/etapa-24t/retorno.log) passaram. [Medições](../DESEMPENHO.md#24t). Parada antes da 24u.

## 24u

[Travessia no F5](../../jogo/testes/etapa-24u/troca.log), seed 42, Médio. Em Y=737, cruzar X=399 → 400 → 399, com a câmera elevada 17 blocos. Inverter a câmera com a fila local ativa em cada passagem. As 41 seções permaneceram cobertas. A máscara coincidiu com a união dos conjuntos local e visual, sem seção simultânea nos dois. No retorno, as 44 malhas originais foram reaproveitadas e as 16 seções locais recuperaram o mesmo hash.

Inspeção da [vila antes](../../jogo/testes/etapa-24u/antes.png), [ida](../../jogo/testes/etapa-24u/final400.png), [volta](../../jogo/testes/etapa-24u/final399.png) e inversões na [ida](../../jogo/testes/etapa-24u/inversao400.png) e [volta](../../jogo/testes/etapa-24u/inversao399.png). Sem frestas, duplicações ou pontilhado visíveis nessas amostras. A diferença de silhueta entre versões simplificadas e detalhadas ainda pode ser percebida na borda distante. [Investigação e limites](../DESEMPENHO.md#24u). Parada antes da 24v.

## 24v

[Comandos da cena principal](../../jogo/PROJETO.md#24v--regressão-da-paisagem). Configuração, imagens e partidas de ensaio isoladas em testes/etapa-24v. Nenhuma migração nova.

- **Passou · mapa e alcance.** M abriu o [mapa](../../jogo/testes/etapa-24v/mapa.png) da seed 42 e fechou sem alterar o hash. F3 e H alternaram os perfis. [Cobertura](../../jogo/testes/etapa-24v/raios.log) atingiu os quatro alvos. Mantidas as 16 seções locais. Inspecionadas as vistas do [Médio](../../jogo/testes/etapa-24v/1.png) e [Ultra](../../jogo/testes/etapa-24v/3.png).
- **Passou · integridade.** [Quatro retornos](../../jogo/testes/etapa-24v/perfis.log) com hash inicial, posição dentro de 0,15 bloco e fila local vazia. Sem perda de detalhe nas 40 trocas de janela medidas.
- **Passou · vila.** [Cinco interiores, conversa, gravação](../../jogo/testes/etapa-24v/vila.log) e [retomada](../../jogo/testes/etapa-24v/retorno.log). Geração em duas ordens nas sementes 0, 1, 2, 42 e 73. Nas imagens, coberturas apoiadas na aproximação e nas vistas distantes.
- **Passou · compatibilidade.** Abrir [cópia do gerador 2](../../jogo/testes/etapa-24v/retomar.log), gravar e [reabrir no gerador 3](../../jogo/testes/etapa-24v/reabrir.log) preservou Brumelo, erva, contagem de frutas, equipamento, posição, conversa e configuração Ultra.
- **Passou · água.** [Rio, lago e costa](../../jogo/testes/etapa-24v/agua.log) com diferença máxima de 6/255 por canal nas médias centrais arredondadas. Comparação direta de horizonte e malha local com a faixa extra desativada nesse ensaio. [Nado com a faixa ativa](../../jogo/testes/etapa-24v/nado.log), flutuação, visão subaquática e saída pela margem passaram.
- **Desempenho parcial.** [Medições por perfil](../DESEMPENHO.md#24v). A média do Baixo falhou na primeira passagem e passou na repetição isolada. Estabilidade prolongada e outros dispositivos não verificados. Aprovação registrada. Manter para investigação futura o pico de 208,692 ms no tick 1938 da volta à vila.
