# Fase B.1 — Refinamento do personagem

Entre a [etapa 11](B.md) e a [etapa 12a](C.md), refine um personagem-base original. Use o Veloren como referência de proporções e construção modular. Preserve a identidade do Cubetuzas e siga as regras de arte original do [roteiro](../../ROTEIRO-IA.md).

Execute somente a linha solicitada. Registre o resultado e pare antes da próxima etapa.

| Etapa | Entrega | Trabalho | Critério de aceitação |
|---|---|---|---|
| 11a | Direção artística | Avaliar a figura de 6b e 7. Documentar a silhueta desejada, proporções, paleta e traços do rosto. Indicar o que preservar e o que mudar. | Registrar referências da frente, perfil e câmera de exploração. Definir critérios visuais para 11b e 11c. Manter código e volumes intactos. |
| 11a.1 | Estudo de proporção e silhueta | Preparar uma prancha conceitual com a figura atual e os modelos A, B e C da direção artística. Manter altura total, pose, roupa, penteado e paleta comparáveis. | Comparar frente, perfil, costas e câmera de exploração na mesma escala. Avaliar relação da cabeça com os ombros, volume na nuca, leitura da gola e presença do corpo. Registrar os pontos fortes e as limitações de cada modelo para a comparação de 11a.2. |
| 11a.2 | Estudo do Modelo D | Criar uma prévia 3D independente no Godot com volumes originais para cabeça, cabelo, roupa, mãos flutuantes e botas. | Mostrar a figura atual e D lado a lado nas quatro vistas de 11a.1. Conferir proporções, silhueta e leitura das mãos vazias. Apresentar a comparação ao autor e registrar a escolha e o motivo antes de 11b. |
| 11b | Anatomia compacta | Aplicar à figura jogável as medidas escolhidas em 11a.2. Encaixar a cabeça na gola, encurtar as mangas, posicionar punhos independentes e modelar cinto, fivela e botas. | Usar a régua de 6b. Conferir 25 voxels, apoio das solas, vão entre pernas, mãos junto à cintura e espaço de 1 a 2 voxels entre mangas e mãos em repouso. Verificar os demais encaixes no F5. |
| 11c | Rosto e cabelo | Modelar olhos verticais, sobrancelhas expressivas, orelhas pequenas e cabelo em camadas. Adaptar franja e crista existentes. | Conferir olhos e brilhos livres em vista frontal, perfil compacto e nuca distinta da gola por trás. Repetir testes de materiais, recorte e paletas de 6a. |
| 11d | Animação das mãos | Dar a cada mão pivô e trajetória próprios no repouso, caminhada, impulsão, subida, queda e pouso. | Examinar quadros em piso e degraus. Verificar balanço alternado, arcos contínuos, mãos livres do tronco, retorno ao espaçamento de repouso e apoio dos pés. Repetir testes de movimento e colisão. |
| 11d.1 | Fidelidade visual no F5 | Restaurar rosto e franja da 11b. Preservar nuca, gola, orelhas, paletas e movimentos de 11c e 11d. Investigar escala e projeção. | Comparar frente, perfil e costas com a régua de 11b. Confirmar altura de 25 voxels e cabeça de 14 × 12 × 12. Comparar a mesma pose em ortográfica e perspectiva. Revalidar brilhos, recorte, paletas, punhos, apoio, salto, colisões e câmeras. Registrar eventuais diferenças antes de 11e. |
| 11e | Modularidade | Separar peças, paletas e movimentos. Definir posição e orientação dos encaixes de empunhadura em cada mão e de um acessório nas costas. | Conferir as 12 combinações de 6b e verificar com marcadores de teste se os encaixes acompanham mãos e tronco durante o movimento. Documentar pivôs e convenções para equipamentos futuros. |
| 11e.1 | Silhueta facial | Recuar laterais, abrir as orelhas, criar franja diagonal, mecha alta e boca discreta. | Comparar frente, perfil, costas e F5 com 11e. Verificar orelhas visíveis, olhos de 3 × 3 livres, altura 25, nuca e gola distintas. Repetir paletas, movimento e encaixes. |
| 11e.2 | Cabelo em camadas | Desenhar topo, franja, laterais e nuca por camadas manuais. | Conferir frente, perfil, topo, costas e F5. Manter orelhas e brilhos livres, gola visível e altura 25. Repetir paletas, animações e encaixes. |
| 11e.3 | Equilíbrio final | Comparar cabeça, ombros, mãos e orelhas com 11e.2. Avaliar câmera por último. | Registrar medidas, verificar silhueta em movimento, apoio, colisões, encaixes e as duas câmeras. Registrar a referência aprovada para C. |
## Validação e limites

A [direção artística de 11a](../DIRECAO-ARTISTICA.md) reúne as referências atuais, a paleta e os critérios de comparação para 11b e 11c.

11a.1 e 11a.2 são estudos visuais isolados. Em 11a.2, manter a figura jogável como controle, com a mesma pose, escala, luz e câmera em cada par. A aplicação aos volumes jogáveis pertence a 11b.

Em 11a, use as evidências existentes quando suficientes. De 11b a 11e.3, mantenha a exploração pelo F5, as duas perspectivas e os controles de teste. Compare antes e depois com a mesma câmera e semente 42 na floresta e na margem. Registre testes, medições e regressões conforme o [protocolo](../DESEMPENHO.md), com evidências em `jogo/testes/etapa-<id>/`.

A fase B.1 foi concluída com a aprovação da [11e.3](../../jogo/testes/etapa-11e.3/regua.png) pelo autor. A [11e.2](../../jogo/testes/etapa-11e.2/regua.png) permanece como controle. A [fase D](D.md) mantém a criação de novas espécies, tipos de corpo, cabelos e barbas em 18a, a interface de customização em 18b e a escolha independente de classe em 18c.
