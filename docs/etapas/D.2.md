# Fase D.2 — Identidade gráfica e renderização

**Planejamento.** Começar após a [24g](D.1.md) e solicitação do autor. Executar uma linha por entrega. Antes de cada comparação, fixar semente, câmera, exposição inicial, percurso e resolução. Repetir as vistas com o efeito ligado e desligado. Consultar a [direção artística](../DIRECAO-ARTISTICA.md) e o [protocolo](../DESEMPENHO.md).

| Etapa | Escopo | Critérios de aceitação |
|---|---|---|
| 24h | Capturar a referência da 24g e comparar propostas de fantasia voxel vibrante. Inventariar materiais sem iluminação, capacidades do renderizador e alternativas de custo. | Mostrar a mesma vila, interior, margem e bosque sob luz quente e sombra fria, com opção de contraste mais suave. Conferir pele, roupa, cores dos biomas e clareza da coleta. Registrar a escolha do autor e o orçamento por perfil antes de seguir. |
| 24i | Ajustar materiais, sol e luz ambiente. Projetar sombras do terreno, personagens e objetos. | Conferir contato dos pés e móveis, interiores legíveis, ausência de vazamento, cintilação ou escurecimento duplo. Comparar alcance e custo das sombras. |
| 24j | Harmonizar a oclusão já gravada nas malhas com sombras de contato. Avaliar oclusão adicional onde houver suporte. | Conferir cantos, frestas, folhas e objetos pequenos em câmera parada e em movimento. Verificar halos e manter alternativa de baixo custo. |
| 24k | Criar shaders de água e vento com movimento suave das folhas e base fixa. | Testar margem, natação, mergulho, transparência e vegetação em blocos vizinhos. Preservar a mira, a coleta e o estado dos frutos. |
| 24l | Compor céu, nuvens estilizadas, névoa e distâncias configuráveis de visão. Separar a paisagem distante da simulação próxima. | Comparar mirante, travessia de chunks e costa. Medir alcance em blocos, memória e carregamento. Evitar buracos e surgimento abrupto de objetos. |
| 24m | Ajustar exposição, contraste, saturação e brilho seletivo. | Comparar luz, sombra, interior e visão subaquática. Preservar detalhes claros, tons de pele, vermelhos da fruta e leitura da interface. Permitir desligar o brilho. |
| 24n | Comparar AA desligado e modos disponíveis no renderizador. Configurar qualidade, sombras, distância e efeitos. | Avaliar bordas de telhados, folhas e cabelo com giro de câmera. Medir nitidez e custo. Aplicar, restaurar padrões e reabrir opções persistidas fora da partida. |
| 24o | Otimizar instâncias, transições de nível de detalhe e perfis Baixo, Médio, Alto e Ultra. | Documentar por perfil os efeitos, alcance e tempos de quadro. Repetir a rota da 24g e testar mudanças de perfil, regeneração, memória e salvamento. Registrar limites de hardware e parar antes da fase E. |

Preservar a aparência do Modelo D, os controles F5, F6 e M, as colisões, a geração por semente e os arquivos de partida. Escolher técnicas com base nas medições. Uma troca de renderizador requer avaliação de compatibilidade e decisão registrada.
