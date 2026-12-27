# Fase D.3 — Continuidade da paisagem

**Planejada, sem implementação.** Retomar as [pendências da 24o](D.2.md#pendências-das-imagens-do-autor). Executar uma etapa por pedido. A primeira é 24p. Encerrar a 24v antes de iniciar [D.4](D.4.md).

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

Na 24p, [Povoado.Modelos.cs](../../jogo/WorldGen/Povoado.Modelos.cs) usa 112 para ocupação lógica acima das paredes. [Terreno.Paisagem.cs](../../jogo/Terreno.Paisagem.cs) examina apenas o topo, e representa módulos espaçados em dois blocos por caixas de 1,04. Na 24q, comparar [Agua.gdshader](../../jogo/Agua.gdshader) e [Horizonte.gdshader](../../jogo/Horizonte.gdshader). O segundo recebe apenas cor e altura. Preservar o gerador, a física e o formato da partida.

## Hipóteses de alcance da 24t

Valores em blocos para ensaio. A simulação permanece inicialmente em 16 chunks. O raio visual parte da câmera e é limitado pela borda do mundo.

| Perfil | Raio de detalhe a ensaiar | Horizonte da 24o |
|---|---:|---:|
| Baixo | 64 | 192 |
| Médio | 96 | 320 |
| Alto | 160 | 512 |
| Ultra | 224 | 768 |

Aumentar o raio aos poucos. Dobrá-lo pode quadruplicar a área desenhada. Se o orçamento for excedido, registrar o maior raio sustentável e comparar uma representação intermediária. Corrigir falhas do nível distante mesmo que um raio maior as esconda. Seguir o [protocolo de desempenho](../DESEMPENHO.md) e distinguir triagem curta de medição sustentada.
