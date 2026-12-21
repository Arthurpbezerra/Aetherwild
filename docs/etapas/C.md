# Fase C — Mundo procedural

Após [11e.3](B.1.md), iniciar por 12a. Nas validações em 3D, usar o personagem refinado em B.1 como referência de escala.

Execute somente a linha solicitada. Consulte o [roteiro](../../ROTEIRO-IA.md) para os detalhes técnicos. Registre evidência funcional, visual, de desempenho e de regressão.

| Etapa | Entrega | Trabalho | Critério de aceitação |
|---|---|---|---|
| 12a | Continentes | Gerar alturas e relevo em 256² células. Armazenar os campos numéricos. | Exibir mapa de altitude com escala, conferir intervalo e repetir a semente. |
| 12b | Oceano e costa | Marcar como oceano a água abaixo do mar conectada à borda. Separar depressões internas. | Exibir costa e testar uma ilha com bacia interna isolada. A bacia não pode virar oceano. |
| 13a | Lagos | Resolver depressões e extravasores antes de acumular fluxo. Manter terreno e superfície de água separados. | Marcar saídas num mapa e testar bacia fechada, duas bacias encadeadas e planalto. Conferir nível constante de cada lago e saída determinística. |
| 13b | Drenagem | Definir sucessor por célula com desempate em áreas planas pela distância à saída. Acumular fluxo em ordem topológica. | Desenhar direções e fluxo. Validar ausência de ciclos, destino de cada caminho e conservação da contribuição nas saídas. |
| 13c | Rios | Extrair canais do fluxo, guardar trajetória, largura, fundo e nível. Esculpir sem inverter a descida. | Traçar da nascente ao lago ou mar. Testar confluência e verificar continuidade, profundidade positiva e superfície não crescente a jusante. |
| 14 | Clima | Aplicar uniformização, altitude, temperatura, umidade e evaporação. Documentar faixas finais. | Exibir campos crus e transformados. Conferir empates e ausência de faixas artificiais num campo constante. |
| 15 | Biomas | Calibrar limiares na escala local, gerar densidades e afinidades. Cumprir os testes da seção Mapa. | Salvar mapas, histogramas e hashes das sementes de referência. Usar um caso sintético por bioma para detectar regras inalcançáveis. |
| 16a | Relevo em 3D | Trocar o terreno provisório pelo mapa aprovado. Interpolar campos contínuos, aplicar materiais e colisão. | Marcar janelas no mapa e comparar relevo, costa e cor nas bordas. Repetir percurso da fase A. |
| 16b | Água em 3D | Rasterizar os canais entre centros de células e preencher lagos. Preservar a conectividade ao quantizar alturas. | Seguir um rio estreito cruzando chunks até a foz. Testar diagonais, emendas e continuidade por faces. |
| 16b.1 | Locomoção | Reduzir a abertura das pernas e integrar corrida com Shift, com transições progressivas e salto com impulso. | Conferir apoio, postura de perfil, velocidades, diagonais, degraus, obstáculos, salto e desempenho no F5. Preservar Modelo D e mapa. |
| 16b.2 | Câmera | Órbita livre, zoom, amortecimento vertical e recuo por colisão. | Validar ângulos, degraus, salto, obstáculos, retorno e V no F5. Repetir percurso e verificar mapa. |
| 16b.3 | Física aquática | Distinguir raso e profundo, flutuar, nadar, mergulhar e sair pela margem. | Cair em rio profundo, voltar à superfície sem tocar o fundo, testar controles, colisões e retorno à terra. |
| 16b.4 | Animação aquática | Integrar postura, braçadas, pernas e câmera subaquática. | Conferir transições nos dois sentidos, visibilidade ao cruzar a superfície e regressões em terra. |
| 16c | Integração visual | Distribuir árvores e detalhes com o ambiente real. Integrar figura e câmera. | Executar a lista completa da seção Integração em uma ou mais janelas. Caminhar da floresta até a margem e subir a um mirante. |
| 17 | Validação em lote | Executar a bateria fixa de 30 sementes e o percurso de desempenho. Repetir em processos separados. | Gerar painel comparativo e relatório por semente. Investigar extremos e falhas sem trocar sementes desfavoráveis. |
