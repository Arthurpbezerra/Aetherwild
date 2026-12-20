# Registro de decisões

| ID | Estado | Decisão e motivo |
|---|---|---|
| 01 | Confirmada | Godot 4 .NET com C# para a lógica. Aproveitar o motor e manter o núcleo testável. Fixar versões concretas em 0. |
| 02 | Planejada | Provar chunks e movimento antes da arte completa para descobrir custos cedo. |
| 03 | Planejada | Usar seções 32³ e janela alinhada de 128². Ajustar com medições, preservando a escala visual. |
| 04 | Planejada | Versionar geração, parâmetros e sementes por domínio para reproduzir mundos entre sessões. |
| 05 | Planejada | Manter C# como linguagem inicial. Considerar extensões nativas somente após localizar um gargalo e comparar alternativas. |
| 06 | Hipótese | Desktop, sessão local e mapa finito para a primeira demonstração. Revisar conforme a [visão](VISAO-DO-JOGO.md). |
| 07 | Confirmada em 19/12/2026 | Detalha 01 com Godot 4.6.1 .NET, Godot.NET.Sdk 4.6.1 e SDK .NET 8.0.206 fixado para net8.0. Usar os pacotes locais do motor para reproduzir a compilação offline. OpenGL Compatibility no diagnóstico desktop. Ainda não há mundos salvos. |
| 08 | Etapa 1 · 19/12/2026 | Paleta de um byte por célula e faces unitárias para validar contagens e oclusão antes de avaliar fusão. SDK do projeto realinhado de 4.6.0 para 4.6.1 conforme 07 e os pacotes locais. Sem mundos salvos. |

Ao mudar uma escolha, acrescente uma entrada com data, estado, motivo, alternativa considerada, impacto nos testes e compatibilidade com mundos existentes. Indique a decisão substituída.
| 09 | Etapa 2 · 19/12/2026 | Implementada a parte de 03 relativa a seções de 32³. Consulta direta à grade vizinha e invalidação por margem de um bloco para preservar a oclusão sem duplicar bordas. A janela de 128² continua planejada. |
| 10 | Etapa 3 · 19/12/2026 | Janela 128² e fonte provisória v1 substituível por IFonteColunas. Terreno.tscn como principal para F5 persistente. Diagnóstico de cores agora explícito em 480×270. Sem alteração de salvamentos. |
| 11 | Etapa 4 · 19/12/2026 | Caixa de colisão contra voxels sólidos, sem duplicar o terreno em formas físicas. Primeira pessoa no F5, inspeção em 1–3, retorno em 4. Movimento limitado à janela fixa. |
| 12 | Etapa 5 · 19/12/2026 | A janela fixa de 11 passa a acompanhar o jogador no mapa finito. Limites de dois trabalhos paralelos e um chunk integrado por quadro durante o deslocamento. As margens consultam a fonte global para evitar refazer vizinhos. Sem alteração da semente ou da escala. |
| 13 | Etapa 6a · 19/12/2026 | Peças ASCII originais combinadas por material antes de gerar uma malha. Prévia F6 independente da exploração para inspecionar proporções e cores. Sem alteração do mundo. |
| 14 | Etapa 6b · 19/12/2026 | Selecionar 14 camadas da cabeça na figura completa para reservar 11 voxels ao corpo e manter a altura de 25. A cabeça isolada de 6a permanece intacta. Prévia estática separada da exploração. |
| 15 | Etapa 7 · 19/12/2026 | Terceira pessoa ao iniciar para visualizar o personagem. V preserva a primeira pessoa de 11. Pivôs de 6b e deformação da calça acompanham a distância percorrida, sem remalhar nem modificar colisões. |
| 16 | Etapa 8 · 19/12/2026 | Uma árvore global fixa na divisa de quatro chunks, recortada na grade de cada região com margem. A referência de fluxo agora inclui a copa acima do solo e reserva seções vazias quando necessário. O relevo base permanece igual. |
| 17 | Etapa 9 · 19/12/2026 | Amplia a decisão 16. Arvore substitui Carvalho e recebe a configuração da espécie. Fluxo recorta três estruturas fixas com margem para oclusão e prioridade da madeira sobre folhas. A distribuição de florestas fica fora desta etapa. |
| 18 | Etapa 10 · 19/12/2026 | Floresta sintética v1 substitui os três exemplares fixos no F5. Mantém relevo v1 e altera os hashes das seções vegetadas. Candidatos globais nos domínios 201–212, recorte por região com margem e cache descartável por instância de Fluxo. A cena de teste de 9 preserva as posições antigas. |
| 19 | Etapa 11 · 19/12/2026 | Lago v1 adapta o relevo sintético, com nível opcional na coluna e material 77 reservado para água no terreno. Altera o hash local. O sólido continua visível sob o líquido. Uma malha por seção com superfícies separadas. Céu compartilhado e névoa por câmera. A tecla 5 serve à inspeção. SDK do projeto realinhado à versão local 4.6.1. |
| 20 | Planejada | Inserir [B.1](etapas/B.1.md) entre 11 e 12a para consolidar a figura de referência antes do mundo procedural. Preservar as variações em 18a e a interface em 18b. |
| 21 | Planejada | Inserir 11a.1 entre 11a e 11b. Comparar três proporções de cabeça e corpo nas mesmas vistas e registrar a escolhida para a anatomia. [Critérios do estudo](DIRECAO-ARTISTICA.md) |
| 22 | Planejada | Ampliar a decisão 21 com [11a.2](etapas/B.1.md). A queixa sobre largura e profundidade da cabeça motivou o estudo de uma figura compacta com mãos flutuantes. Registrar a escolha após a comparação visual. |
| 23 | 11b | Modelo D selecionado pelo autor. A prévia e a exploração usam a mesma construção. A figura jogável leva a mochila e mantém as mãos vazias. A espada fica no estúdio. A personalização em 18a e 18b ainda admite diferentes regras de classe. |
| 24 | Planejada | Personalização híbrida na [fase D](etapas/D.md). Seis modelos editáveis em 18a, criação manual ou por modelo em 18b e escolha independente de classe e equipamento inicial em 18c. As 36 combinações permitem escolher o visual livremente. |
| 25 | Planejada | Inserir 11d.1 antes de 11e. Recuperar o rosto e a franja da 11b, manter acabamentos de 11c e movimentos de 11d. Verificar a causa do alongamento percebido antes de ajustar a câmera. |
| 26 | 11e | Separar PaletaD da construção das peças e manter Passada independente das malhas. Usar três [marcadores locais](ARQUITETURA.md) no Avatar do Modelo D. A figura histórica da 6b continua como controle. Sem mudanças nos dados do mundo. |
| 27 | 11e.3 | O autor aprovou a [silhueta final da B.1](../jogo/testes/etapa-11e.3/regua.png) após os refinamentos 11e.1 a 11e.3. Manter a câmera e os pivôs atuais. Priorizar a jogabilidade seguindo a ordem do roteiro. |
