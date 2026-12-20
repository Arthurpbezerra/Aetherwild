# Fase A — Fundação técnica

Execute somente a linha solicitada. Consulte o [roteiro](../../ROTEIRO-IA.md) para os detalhes técnicos. Registre evidência funcional, visual, de desempenho e de regressão.

| Etapa | Entrega | Trabalho | Critério de aceitação |
|---|---|---|---|
| 0 | Projeto e captura | Criar a pasta do jogo somente quando esta etapa for solicitada. Registrar versões do Godot 4 .NET e SDK, comandos reproduzíveis, constantes e caminhos em PROJETO.md. | Compilar, rodar um teste C# e abrir o PNG de uma cena de diagnóstico com duas cores conhecidas. Verificar dimensões e pixels. O volume voxel fica para 1. |
| 1 | Grade e malha | Aplicar a seção Grade do roteiro. Usar arrays compactos e construir buffers antes de enviá-los ao Godot. | Antes da fusão, conferir 0 faces no vazio, 6 num bloco, 10 em dois adjacentes, 24 em 2³ sólidos e 864 em 12³ sólidos. Capturar também o volume com buraco e quina. Medir 32³. |
| 2 | Chunks | Separar seções de 32³, consultar vizinhos nas bordas e prever invalidação local. | Gerar duas seções sólidas adjacentes nas duas ordens. Comparar com o volume único de 64×32×32, inclusive oclusão nas quinas. Esperar 10.240 faces unitárias externas. Remover um bloco de fronteira em teste e atualizar as duas malhas. |
| 3 | Terreno provisório | Amostrar alturas em coordenadas globais com ruído determinístico em 4×4 chunks. Isolar essa fonte para substituição em 16a. | Capturar de cima e de lado. Verificar limites de altura e igualdade dos dados ao inverter a geração. Não exigir clima nem rios. |
| 4 | Exploração | Adicionar câmera, controle provisório sem modelo visível, gravidade e colisão. Manter a escala final. | Registrar travessia entre chunks, subida de degrau, queda e parada no solo. Verificar posição final e ausência de quedas pelas emendas. |
| 5 | Carregamento e desempenho | Deslocar a janela, limitar trabalho pendente, descartar regiões distantes e ignorar resultados obsoletos. | Percorrer ida e volta conforme DESEMPENHO.md. Conferir hashes ao retornar, contagem de seções residentes e memória após estabilização. Documentar gargalos antes de expandir. |
