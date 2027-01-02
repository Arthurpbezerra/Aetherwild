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
| 28 | 12a | [Continentes v1](ARQUITETURA.md) mantém campos numéricos contínuos em memória e usa domínios 301–311. F6 abre o diagnóstico de altitude. F5 conserva o gerador provisório até 16a. Sem alteração dos mapas 3D ou de salvamentos. |
| 29 | 12b | Conectividade por quatro lados para impedir passagem diagonal entre cantos. Costa de uma célula no lado terrestre. Depressões permanecem sem nível de água definido. Relevo v1 preservado. |
| 30 | 13a | Resolver extravasores a partir do perímetro e do oceano com quatro vizinhos. Guardar uma superfície por bacia e incluir toda profundidade positiva, mesmo numa única célula. Preservar Continentes e Litoral. A exploração 3D continua provisória. |
| 31 | 13b | Tratar oceano e perímetro seco como saídas do mapa finito. Contar uma unidade por célula fora do oceano, inclusive nos lagos. Essa medida representa área contribuinte em células. Preservar os extravasores de 13a e o relevo original. |
| 32 | 13c | Usar 48 células contribuintes como limiar inicial ajustável, independente do nível do mar. Manter o relevo original e escavar uma cópia para preservar a drenagem e os testes anteriores. |
| 33 | 14 | Calcular postos fora do oceano, incluindo lagos interiores. Usar constante neutra 0,5 na mistura de umidade e perda linear acima de 0,4 até 50% em T = 1. São parâmetros locais. O relevo e a hidrologia da versão 1 permanecem intactos. |
| 34 | 15 | Contar oceano, lago e canal separadamente como água. A costa sobrepõe a classe terrestre apenas na visualização. Guardar densidade e três pesos de espécie, adiando a distribuição 3D. |
| 35 | 16a | Trocar a fonte do F5 mantendo os campos globais v1, os IDs anteriores e as cenas históricas de regressão. Usar o relevo original até a rasterização da água. Preservar a consulta independente pelo F6 e permitir consulta manual dentro da exploração com M. |
| 36 | 16b | Quantizar a água antes de dividir o mundo em chunks e preservar a descida rebaixando o leito onde necessário. Os dados do mapa v1 permanecem iguais. Os hashes dos voxels mudam nas janelas molhadas. Manter o movimento no leito sem acrescentar natação. |
| 37 | 16b.1 | Corrida enquanto Shift estiver pressionado com direção. Sem stamina nesta etapa. Encurtar o apoio na corrida para limitar a abertura sem alterar a anatomia aprovada. Conservar o impulso horizontal do salto. |
| 38 | 16b.2 | Conservar o ângulo do mouse e o zoom escolhido, inclusive ao correr. Corrigir colisões pela distância e suavizar a altura visual sem alterar a física do personagem. Planejar natação em 16b.3 e animação e câmera aquáticas em 16b.4. |
| 39 | 16b.3 | Usar as colunas líquidas existentes para detectar imersão. Movimento no raso a 65% da velocidade terrestre, nado de 3 a 5 blocos/s e flutuação automática. Espaço permite vencer uma margem até um bloco acima da superfície. Manter animações e câmera aquáticas para 16b.4. |
| 40 | 16b.4 | Separar pose visual, volume físico e posição da lente. A física da 16b.3 continua vertical. Somente a câmera dentro de água ativa a visão subaquática. |
| 41 | 16c | Compartilhar a fonte continental de colunas com a floresta. Reservar clareiras de chegada e preservar o relevo, a água e o mapa da etapa 15. Tufos e arbustos baixos deixam passar personagem e câmera. Troncos e pedras mantêm colisão. A decoração altera o hash da janela 3D. |
| 42 | 18a | Usar Aparencia como conjunto de escolhas editáveis do Modelo D. Espécie e corpo alteram volumes e pivôs visuais. A colisão física permanece comum. A galeria é uma cena de teste separada da exploração. |
| 43 | 18b | Oferecer criação em cena independente. Testar no mundo usa o terreno real e conserva o nome e as escolhas em memória ao voltar com F2. Abrir pelo F5 mantém o Modelo D original. A seleção de classe permanece em 18c. |
| 44 | 18b.1 | Restringir o refinamento da gola, nuca e pescoço à Silvane. Reservar caminhada e laboratório para 18b.2 e corrida e transições para 18b.3, antes das classes. |
| 45 | 18b.2 | Preservar o ciclo por distância e girar a bota sobre a aresta apoiada. O laboratório mantém a versão anterior para comparação sincronizada. Corrida existente preservada. |
| 46 | 18b.3 | Variar o comprimento do ciclo e a elevação conforme as pernas, sem mudar a velocidade final ou a colisão por espécie. Aplicar uma curva suave de 0,25 s ao Shift. Preservar a referência visual anterior no laboratório. |

## 18c — Escolha independente

Aventureiro é a seleção inicial para qualquer aparência. A classe permanece durante as edições da mesma sessão. Cada confirmação abre uma nova exploração. As duas adagas são instâncias distintas. O conjunto inicial fica em memória até o fim da exploração. Integração com inventário e persistência seguem nas etapas 20 e 23.

## 18c.1 — Posturas por item

A pose de repouso pertence ao item e ao lado da mão. Assim a mesma espada serve a duas classes e as adagas podem ter alturas distintas. As mãos continuam flutuantes. A 18c.2 tratará movimento e recolhimento. Combate permanece fora destas etapas.

## 18c.2 — Recolhimento

O recolhimento acompanha a natação, inclusive flutuação e mergulho. Caminhar no raso mantém os itens nas mãos. A transferência é visual e preserva a identidade do conjunto. A vista Mochila compensa a inclinação do nado apenas no laboratório.

## 19 — Inspeção provisória

Examinar com E testa a interação sem decidir a atividade principal. O alcance inicial de quatro blocos é medido do peito à face atingida, independentemente do zoom. A parede pode ser examinada e impede selecionar o objeto atrás dela. Não há coleta, edição ou concessão de itens.

## 20 — Limites provisórios

Frutas e ervas permitem testar coleta e remoção sem definir sistemas de fome ou cura. Limite de 20 por tipo. Cada planta produz uma vez na sessão e uma tentativa com a pilha cheia preserva a fonte. Equipamentos iniciais são registrados uma vez por exploração e não podem ser consumidos. Persistência segue na etapa 23.

## 21 — Primeiro animal

Um Brumelo local na área inicial permite observar o ciclo sem alterar o gerador. A rota é plana, limitada à vizinhança e reiniciada por R. A fuga respeita o espaço disponível. Não há distribuição global, persistência, combate ou vínculo com objetivo.

## 22 — Um amigo na floresta

O autor aprovou a primeira missão e o Brumelo como pet. Para o protótipo, uma fruta basta. G distingue ofertar de F para colher e E para examinar. A descoberta pode ocorrer depois da coleta. O vínculo é a conclusão e não exige chegada a um povoado. A geração de cidades permanece proposta de planejamento.

## 23 — Um espaço local

Gravação manual com P ou pelo inventário. O F5 retoma a última partida e a criação F6 permanece independente. A troca de partida pede confirmação e arquivos incompatíveis ficam preservados. Regenerar o continente e aplicar as diferenças evita armazenar chunks e malhas. Não persistir estados transitórios de animação ou movimento.

## Etapa 24 · compatibilidade de mundos

Formato JSON 1 mantido. Gerador 2 inclui a vila e exige FalouComNara. O gerador 1 ainda é aceito com a conversa inicialmente pendente. Ao carregar o mundo anterior, posições na área reservada à nova vila ou estrada são transferidas para a praça para evitar colisões. A migração só grava no salvamento manual. Antes de substituir uma partida de gerador 1, copia o original ao lado do arquivo com sufixo .v1.bak. Geradores desconhecidos continuam protegidos. A missão não depende de conversar com Nara.

## D.1 · planejamento de assets originais

Adotar MagicaVoxel e fontes `.vox` próprias para objetos do ambiente. O terreno mantém sua resolução. A [ficha D.1](etapas/D.1.md) separa estudos, importação, produção, integração e medição. Na 24b foi escolhido um EditorImportPlugin em C# que gera ArrayMesh e usa o mesher existente. Preservar o .vox e seu .import, sem versionar o cache. A primeira versão trata volumes estáticos individuais. Preservar sementes, posições salvas e chaves de coleta na 24f. Se a integração exigir mudança incompatível, definir versão e migração antes da entrega. Este planejamento mantém o formato e o gerador atuais.

## 24d · estados locais e planejamento gráfico

Cada fruto ou erva disponível usa um modelo com sua versão colhida em arquivo irmão de sufixo _Picked. Essa representação preserva o importador de volume único. O laboratório só simula a troca. Ao integrar na 24f, manter a chave de coleta original e ler o estado persistido. Flores, cogumelos e pedras são visuais nesta entrega.

A [D.2](etapas/D.2.md) fica entre 24g e E. O plano não altera o renderizador atual nem fixa uma técnica de sombras, AA ou níveis de detalhe. A seleção deverá comparar resultados e custo com a referência da 24g.

## 24f · Ocupação e compatibilidade

O gerador passa a 3 porque a mobília e a arquitetura mudam o espaço acessível. O formato continua 1. Preservar as coordenadas lógicas das fontes de coleta e derivar a variante colhida da bolsa evita gravar instâncias visuais. Ao carregar o gerador 2, deslocar para a praça se a posição ficar obstruída. Manter a regra da área reservada para o gerador 1. No primeiro salvamento sobre uma versão anterior, copiar o original com identificador único e extensão .v1.bak ou .v2.bak.

## 24g · Compactação na importação

Processar os arquivos no editor e compartilhar as malhas resultantes entre MultiMesh por chunk. O formato de importação passa de 0 a 1 para invalidar o cache antigo. Preservar os volumes de colisão simplificados, as posições dos recursos coletáveis, o formato 1 da partida e o gerador 3. Manter o mesmo alcance de visão e iluminação durante a comparação.

## 24h · Direção escolhida

O autor escolheu B · Vibrante após a comparação A/B/C. A proposta orienta a fase D.2. O F5 continua abrindo em A e J permite comparar sem gravar preferências. A escolha artística não aprova automaticamente as próximas etapas. Manter Compatibility, exposição inicial, paletas, AO e alcance da 24g para isolar o estudo. Não houve alteração do gerador 3 nem do formato de partida 1.

## 24i · Sombras solares na exploração

Adotar B na abertura do F5 e 24 blocos de alcance solar como padrão inicial. Mantém a definição próxima ao personagem e exige menos chamadas de desenho que 48 blocos. Disponibilizar K para conferir a projeção com 48 blocos, sem sombras e de volta a 24. J compara somente a cor. Ambas as escolhas são temporárias. Manter o renderizador Compatibility, o formato de partida 1 e o gerador 3. As luzes pontuais continuam sem sombras próprias. A oclusão adicional e os perfis gráficos permanecem nas etapas respectivas.

## 24j · Sombras de contato em Compatibility

Manter Compatibility e a projeção solar da 24i a 24 blocos. O SDK local do Godot 4.6.1 indica suporte a SSAO em Compatibility. Avaliar essa opção isoladamente no ensaio C. Aproveitar a oclusão local da grade e acrescentar apoios geométricos no piso. Evitar amostras de profundidade em tela cheia que poderiam gerar halos nas bordas das folhas. O modo completo é inicial e O alterna o modo leve na sessão. Nenhuma preferência nova é serializada. Gerador 3 e formato de partida 1 preservados.

## 24k · Movimento visual

Preservar o nível físico da água e modular cor, brilho e transparência no fragmento. Limitar o vento a menos de 0,07 bloco e reservar 0,08 de margem de descarte nos grupos animados. Sem alteração nas colisões, na geração por seed ou no formato da partida.

## 24l · Alcance visual independente

Adotar 144 blocos iniciais e permitir 96 ou 192 com H. A paisagem distante representa relevo e água sem objetos interativos, sombras próprias, colisão ou novos dados na partida. O limite de visão usa névoa por profundidade em terra e preserva a névoa exponencial na água. Persistência de opções permanece na 24n.

## 24l.1 · Separação entre detalhe completo e alcance

Eliminar a dissolução pontilhada de 35 a 46 blocos. Manter as malhas locais opacas. Construir uma vez por continente as formas distantes, sem física, itens interativos ou sombras próprias. Aceitar custo inicial adicional para evitar reconstruções ao trocar de perfil. A simulação e o formato do save permanecem iguais.

## 24m · Seleção pela cor da tela

Usar uma passagem em Compatibility e manter B independente de J. O brilho depende da imagem renderizada. Uma superfície clara pode acionar o efeito mesmo sem material emissivo. A cena já chega ao filtro com faixa limitada, portanto detalhes perdidos antes dessa etapa não podem ser recuperados. Sem mudança no formato da partida.

## 24n · MSAA 3D e preferências

O [teste do renderizador](../jogo/testes/etapa-24n/sonda.log) em Compatibility rejeitou AA em espaço de tela. Oferecer MSAA 3D sem alterar AA da interface. Adotar 2× como compromisso inicial entre suavização e custo. Manter configurações em arquivo local independente da seed, personagem e versão da partida. A distância continua com os alcances da 24l.1.

## 24o · Qualidade e estilo

Adotar Médio como padrão e preservar ajustes existentes no arquivo da 24n. A escolha de qualidade mantém a preferência de cor. A filtragem de instâncias atua somente na apresentação e preserva os 16 chunks de simulação. A triagem acelerada foi usada a pedido do autor. A série longa de certificação permanece sem medição nesta etapa.

## Após 24o · Ordem de planejamento

Priorizar [D.3](etapas/D.3.md) pelas falhas observadas na vila e na água. Corrigir o modelo distante antes de ampliar a área detalhada. Os raios propostos são hipóteses para comparar custo e qualidade. Os perfis aprovados continuam válidos até haver novas medições.

Na [D.4](etapas/D.4.md), aproveitar a análise de Claude sobre cadência e efeitos indiretos do deslocamento. O documento de sugestões antecede a aprovação da 24o. A ordem vigente é D.3, D.4 e planejamento de E. Não há decisão de alterar Shift, incluir stamina ou adotar um tipo de esquiva. A proposta de validar a espada primeiro fica reservada para E.

## 24p e 24q · Transição visual

Conservar a geração, o formato de partida e a área simulada da 24o. Representar vãos e coberturas no LOD e separar a lâmina de água do mapa simplificado de relevo. A transparência diminui gradualmente entre 22 e 40 blocos horizontais da câmera para tornar a cor independente do fundo antes da troca de malha. Atenuar ondas finas com a distância e a escala de tela.

## 24r e 24s · Terreno distante por coluna

Substituir o plano interpolado e o fechamento auxiliar da margem por setores de degraus estáticos. Aceitar maior custo de preparação para preservar caminhos e apoio da vegetação. A mudança é visual e mantém seed, gravação, colisão, interação, perfis e raios.

## 24t · Distâncias gráficas

Manter os quatro índices de distância e o formato das configurações. Cada índice seleciona raio de detalhe e horizonte em conjunto. A faixa extra usa seções inteiras, com raio nominal de 64, 96, 160 ou 224 blocos após o carregamento. O limite do mundo prevalece. A simulação continua com 16 seções horizontais. Nenhuma mudança na partida, seed ou persistência de coleta.

## 24u · Continuidade

Reutilizar a geometria estática da mesma coordenada e seed. Se o terreno se tornar editável, invalidar essa reutilização quando a geometria mudar. Para reduzir alternâncias, uma seção visual instalada pode permanecer até seis blocos além do raio de entrada durante o deslocamento. Ao mudar de perfil o primeiro planejamento usa o raio nominal. Sem transparência pontilhada, mudança de formato da partida ou ampliação da simulação.

## 24y · Locomoção aprovada

A caminhada A e a corrida D valem para todas as aparências e classes. Shift leva de 4 a 11 blocos/s em 0,25 s. Preservar o impulso de salto anterior, limitado a 8 blocos/s, e o nado rápido de 5 blocos/s. O Brumelo amigo pode atingir 12 blocos/s em terra para recuperar distância. A tecla T ficou restrita aos ensaios históricos. Partidas anteriores recebem o padrão sem migração.

## Fase E

[Planejamento aprovado](../ROTEIRO-IA.md#fase-e--combate-em-tempo-real). Bloco 1 em validação. As sugestões do Claude foram avaliadas à luz da D.4. A referência terrestre continua em 4 e 11 blocos/s, com Shift para correr. Preservar salto, câmera, água, equipamentos e pet.

- Atacar com o botão esquerdo, combinar golpes por cliques sucessivos e usar o direito para ação secundária conforme a arma. O clique de recaptura do cursor não dispara ataque. Interfaces têm prioridade.
- Mira livre pela câmera. Ensaiar assistência leve sem travar o alvo. Permitir deslocamento com redução ajustável durante o golpe. A 11 blocos/s, meio segundo sem redução desloca o jogador 5,5 blocos. Medir antes de fixar a velocidade.
- Rolamento geral em Q. Comparar dash apenas no ensaio da 27c. Eventual habilidade de Ladino fica para decisão futura. Sem stamina na E. Duração, recarga, cancelamento, invulnerabilidade, pausa de impacto e antecipação de comandos exigem testes.
- Manter 1–6 e R como hoje. Antes de usar 1–4 e R para habilidades futuras, realocar os atalhos conflitantes sem perder acesso à inspeção. X passou a alternar modelos na prévia da 1.1.
- Ataques básicos pertencem às armas. Classe e aparência permanecem independentes. Renascimento inicial sem perda de itens. Sem PvP ou participação do pet no combate.
- Definir a compatibilidade antes da primeira escrita de vida ou outros campos novos. Proteger partidas da D.4 desde a E.2.

## E.1 · Treino

T substitui o antigo seletor experimental na exploração normal. O treino empresta a espada visualmente se necessário, sem editar classe, inventário ou formato da partida. R retorna ao início com o equipamento da partida. A mira livre ou assistida em Y é local à sessão. Os tempos, a redução de velocidade e a tolerância geométrica são parâmetros de teste.

## Bloco 1.1

A e C são espadas de uma mão. B, E e F exigem duas. O sabre D foi descartado. O autor aprovou a modelagem e escolheu A como espada inicial.

## Bloco 1.2

A substitui a malha do item Espada sem alterar os identificadores salvos. O treino permite testar os cinco modelos sem modificar a bolsa ou a classe. O escudo fica oculto ao usar duas mãos e retorna com o equipamento original. Os ritmos e a redução de movimento estão em avaliação.

| Espadas | Preparação | Janela ativa | Recuperação | Total | Velocidade terrestre solicitada durante o contato |
|---|---:|---:|---:|---:|---:|
| A e C | 190 ms | 170 ms | 290 ms | 650 ms | 42% |
| B, E e F | 340 ms | 260 ms | 460 ms | 1060 ms | 18% |

## Bloco 1.3

Os golpes são selecionados individualmente. Z edita um ajuste comum e C troca o movimento. Attack Speed altera a preparação, a janela ativa e a recuperação da espada. A velocidade de reprodução do laboratório continua independente. Nenhuma mudança no arquivo de partida, na mira ou na renderização. A solicitação de esconder o ponto sem remover o recurso está registrada no [bloco 1.4](etapas/E.1.md#bloco-14).

## Bloco 1.4

Preservar o marcador branco/amarelo e o raio de interação. A opção de exibir o ponto começa desligada, assim como a assistência. Leve corrige metade do erro até 10° em cone de 26° para cada lado. Moderada corrige 90% até 30° em cone de 48° para cada lado. Limites comuns de 3,5 blocos de distância e 1 bloco de diferença vertical, com linha livre até o boneco. A assistência gira a direção inicial do golpe, sem travar a câmera, aumentar o alcance ou garantir acerto.

A pedido do autor, o treino voltou ao enquadramento da 1.3, a um bloco do alvo. A câmera lateral e o atalho L foram retirados. Reavaliar a visibilidade apenas se atrapalhar a jogabilidade. O diagnóstico N também é temporário.

## E.2 · Encontro local e compatibilidade

O formato 2 mantém o gerador 3. VidaJogador aceita valores positivos até 100 na precisão de combate e VidaCascardo aceita 0–90, com zero indicando derrota. O formato 1 fornece 100 e 90 por padrão. A primeira gravação sobre o legado guarda cópia .bak. Campos ausentes no formato 2 ou vida inválida bloqueiam a gravação. Não salvar temporizadores, golpes, empréstimos ou posição do inimigo. O posto deriva da vila e da paridade da semente. Reabrir reinicia a patrulha de um inimigo vivo. A derrota do jogador restaura 100 de vida no início sem desfazer o dano no inimigo. U permite repetir um encontro vencido sem prêmio.

## E.3 · Esquiva experimental

Q em solo seco segue a direção WASD relativa à câmera, ou a frente da câmera sem entrada. A direção fica fixa apenas durante o deslocamento. Na recuperação, WASD já permite mudar de direção e Shift mantém a corrida. Rolamento padrão, dash opcional em 7. Proteção desligada por padrão, alternável em 8 entre ações, válida de 50 ms inclusive até 170 ms exclusive. O inimigo consome o contato protegido uma vez. Recarga de 1,10 s entre inícios, incluindo recuperação. Q cancela preparação e recuperação da espada, nunca o fio ativo. Durante a ação não se inicia outro ataque, salto ou troca de espada. Sem fila, stamina, nova classe ou mudança no formato da partida. A escolha final depende da avaliação do autor.

## E.4 · Bloco 4

O conjunto equipado define o combo. 9 empresta conjuntos sem mudar a classe ou a partida. 0 preserva o modo de espada manual. Janela de um comando a partir de 60% do intervalo ativo até o fim da recuperação. Pausa de 0,24 s após o término reinicia a sequência. Os tempos da adaga usam fator 0,68 e os do machado usam 1,22 sobre a base de duas mãos, com redução de mobilidade de pelo menos 85% no pico. Danos base de 30, 18 e 45 para espada, adaga e machado. Fator global de 0,2 nas armas. Dano do Cascardo ajustado separadamente para 5 (20% de 25). VidaCascardo aceita números decimais e continua lendo inteiros antigos. Versões anteriores podem rejeitar partidas com vida fracionária. Guarda frontal de 120° bloqueia o contato inteiro sem custo. Valores provisórios para avaliação do autor. Sem alteração no formato da partida.

### Precisão de combate

Vida, dano, cura e multiplicadores usam float. Resolução de 0,001 ponto, com empates arredondados para longe de zero. A cura não ressuscita. O formato 2 continua usando números JSON e aceita vidas inteiras ou fracionárias. O formato 1 começa com vida cheia. Clientes anteriores que exigem campos inteiros podem rejeitar frações.

### Bloco 4.1

O arsenal substitui a alternância por seleção direta em 9 ou X. O empréstimo persiste entre o treino e o encontro, sem alterar classe, inventário ou partida. O Guerreiro usa machado de uma mão por padrão. O Battleaxe é uma variante temporária. Mantido o fator global de 0,2. Os perfis separados de [BalanceamentoCombate.cs](../jogo/Exploracao/BalanceamentoCombate.cs) passam a definir dano, janelas e tempos no lugar dos valores do bloco 4. A geometria varia dentro da categoria, com o mesmo dano. Sem projéteis ou alterações no formato de salvamento.

### Bloco 4.2

O ataque limita a velocidade horizontal em terra pelo perfil, mantendo a intensidade da corrida na animação. Sem mudança de dano, tempo dos golpes, salvamento ou janelas de combo. Os três Battleaxes compartilham o perfil, mas o alcance depende da geometria. O equilíbrio final será avaliado com a progressão.

## E.4 · Ataque contínuo

Segurar repete o ataque respeitando a recuperação. Clique breve garante um disparo após o preparo. Soltar durante uma repetição deixa o ataque em andamento completar preparo, disparo e recuperação, sem iniciar outro ciclo. Esquiva, natação e menus interrompem a sequência. Modelos de treino compartilham atributos por tipo e ficam fora do salvamento. Valores provisórios até o ajuste de progressão.

## E.4 · Revisão do arco

O arco é exceção à repetição. Clique breve garante tiro mínimo após 0,30 s, mais 0,65 s permitem atingir força máxima. Manter a carga não dispara automaticamente. Mira central para arco e cajado, câmera mais alta para desobstruir o alvo e zoom manual só para o arco. Sem seleção automática. A referência local do Veloren separa arrow_shot básico de broadhead carregado. Escolhemos a carga no primário por preferência do autor.

## E.5 · Comparação dos efeitos

L alterna os modos por sessão. A pausa curta consome apenas tempo da simulação de exploração, sem alterar o relógio global ou bloquear menus. A vibração usa deslocamento temporário da câmera, preservando a órbita. O recuo físico continua em todos os modos. Vida segue inteira no HUD, dano flutuante reflete decimais efetivamente perdidos, inclusive no golpe final. Sem mudança de save. Bloco 6 e ajustes aprovados pelo autor.

## E.6 · Encontros e compatibilidade

Valores experimentais. Por setor de 32 × 32 há 75% de chance de tentar um encontro em solo elegível. Floresta e selva admitem até três, pradaria, savana e taiga até dois, areia e neve até um. Sem postos a menos de 26 blocos do início ou 38 da praça. U ativa o adversário individual existente. F7 usa inimigos temporários e não grava a vida deles. O jogador continua sujeito a dano e derrota.

Formato 3 mantém o gerador 3, a vida do encontro individual e o progresso atual. Registra a vida dos inimigos naturais feridos ou derrotados por ID. Ao retornar, sobreviventes retomam a patrulha no posto, sem persistir pose ou perseguição. Não há reaparecimento automático de derrotados. Rejeitar ID duplicado ou fora do mapa e vida inválida. Mudanças futuras na identificação dos postos exigem revisão de compatibilidade. Preferências gráficas continuam separadas.

## E.7 · Bloco 8

A barra de vida lê a vida do jogador. A stamina de 0 a 100 serve para avaliar o HUD. Correr em solo consome 10/s e uma esquiva aceita consome 20. Após 0,6 s, recupera 20/s. Zerar não bloqueia ações. O valor reinicia no reposicionamento e não integra a partida v3. Parâmetros sujeitos à revisão na F. F1 mantém os atalhos de teste disponíveis sem ocupar a exploração.

## E.7 · Bloco 9

Tab abre e recolhe os detalhes da missão. J permanece no estilo gráfico. O título fica no centro esquerdo e o resumo diminui para 48% de opacidade em combate. O nome exibido é definido por criatura ou NPC. Cascardo é o nome padrão dessa espécie. Nara e Brumelo são protegidos e não têm atributo de vida de combate. Exibir neles nome e marcador quando aplicável. Sem alteração no salvamento.

## E.7 · Bloco 10

Os menus usam Cedro Pixel e superfícies neutras sobre o cenário. O filtro do arsenal atua só na prévia do treino. Trocar a família seleciona o primeiro modelo compatível quando necessário. O empréstimo depende de confirmação. Formatos de save e preferências preservados.

## Porte D aprovado

O D compacto passa a ser o padrão humanoide, incluindo Nara. O porte temporário do F4 não é gravado. Sem migração de saves ou alteração de escala global. Revisão de criaturas e móveis registrada abaixo.

## Ajuste de escala do mundo

Caixa única para todas as aparências, independente de cabelo e espécie. Brumelo a 75% com medidas próprias ao seguir. Redução vertical dos móveis mantendo a planta, inclusive a cama de 2 × 3. Estante ocupa dois níveis. Sem mudança no formato de save, nas construções ou nos monstros.

## Fase F · Decisões aprovadas para implementação futura

- Nível 20 como teto inicial configurável, sem perda de XP na morte. Dificuldade regional e reaparecimento controlado.
- Crescimento automático por classe e pontos livres em Vitalidade, Força, Destreza, Inteligência e Resistência.
- Corrida livre fora do combate. Esquivas e habilidades usam recursos. Custos, curva de XP, pontos por nível, tempos e requisitos específicos serão ajustados nos blocos correspondentes.
- Habilidades por classe com requisitos de arma. Especializações adiadas. [Seis blocos](../ROTEIRO-IA.md#blocos-da-fase-f), sem implementação nesta revisão.

## F.1 · Valores iniciais para avaliação

Primeiro nível custa 100 XP, incremento de 25, missão do Brumelo vale 100 e o Cascardo natural concede 25 + 5 por nível acima do primeiro. Teto 20 com barra cheia. Dificuldade regional modifica nível e recompensa, preservando o combate atual. Intervalo inicial de 120 s ativos e distância segura de 18 blocos. Sem prêmio retroativo em saves antigos ou XP de treino. Formato 4, gerador 3, backup anterior na primeira conversão.

## F.2 · Parâmetros de avaliação

Dois pontos automáticos e dois livres por nível após o primeiro. Distribuição e fórmulas no [guia](../jogo/PROJETO.md#f2--atributos). Confirmar investimentos é uma ação distinta de salvar. Aumentar Vitalidade preserva a quantidade de vida perdida. A retomada conserva a vida absoluta gravada. Sem consumo novo de recursos ou habilidades.


## F.3 · Valores para avaliação

Perseguir, preparar, investir ou receber ataque válido contra o Cascardo mantém o combate por cinco segundos. Corrida livre fora de combate. A exaustão bloqueia nova corrida em combate até recuperar 25. Esquiva e dash custam 20. Ataques básicos permanecem gratuitos. Reserva de mana testada isoladamente, habilidades pendentes na F.4.

## F.3 · Mochila e personagem

No F5, I abre itens e C abre atributos. A troca de golpe por C fica dentro de Z. A grade deriva das quantidades existentes. Os espaços vazios são visuais, sem alterar capacidade, equipamento inicial ou save v6.

## F.4 · Prova de habilidade

Bola de fogo do Mago foi escolhida para testar mana, mira e colisão. Valores provisórios em jogo/Exploracao/Habilidades.cs. Desbloqueios por nível são determinísticos. Preparo, projétil e recarga são transitórios e reiniciam ao carregar. O empréstimo sem classe perto do boneco permite testar a magia apenas mirando no boneco e não grava uma classe. Ataque básico gratuito preservado.

## F.4 · Controles

Reservar 1, 2 e 3 para habilidades. Isolar diagnósticos e comparações antigas com AtalhosDeTeste, desativado por padrão. Manter X, T e U enquanto a fase F precisa do arsenal, boneco e encontro. Reavaliar esses três ao fechar a fase. Preservar o F7 no modo de teste para as medições pendentes.

A Bola de fogo depende da mana e do ciclo do cajado. A recarga extra foi zerada. O sistema mantém suporte a recargas opcionais.

## F.5 · Valores para teste

Todas as habilidades estão liberadas para comparação no nível 1. O grau II aumenta a potência em 25% e o III em 50%. O parâmetro afeta dano, cura, alcance do teleporte, multiplicador de Fúria ou duração defensiva. Sem recarga adicional. Ataques básicos grátis. O arsenal só simula outra classe quando a partida não possui classe e está em treino. Valores sujeitos ao balanceamento da F.6.

F.5 — a mira de arco e magia admite disparos sem alvo. O gasto ocorre mesmo se errar. O teleporte pode passar por atores, preserva o destino livre e verifica o terreno. A investida usa a locomoção física, o salto verifica o arco e o giro pode integrar o combo aéreo.

## F.5 · Animações de classe

Conservar as janelas de ação e o custo das habilidades. Dar prioridade ao próximo comando sobre a pose residual. Os pulsos já lançados continuam mesmo se o personagem iniciar outro movimento. Efeitos sonoros usam o sintetizador local do combate e as opções de intensidade existentes. Sem alteração no formato de salvamento.

## F.5 · Blocos 5.4 e 5.5

A inércia é visual. Manter a ordem das séries, Attack Speed, mobilidade, recuperação, janelas de acerto e regras de alvo. Segurar antecipa a pose sem enfileirar um ataque extra. Um clique já reservado continua válido. A postura do escudo durante a ligação não concede bloqueio automático.

## F.5 · Blocos 5.6 e 5.7

Cada ciclo básico tem dois golpes de mesma duração, usando a média dos fatores temporais da sequência anterior. O dano por golpe e o multiplicador de velocidade permanecem. O modo manual conserva os tempos por gesto. Sem alteração nos saves.

## F.6 · Bloco 6

Preservados formato v6, teto de 6.175 XP, custos de nível e pontos livres. A curva de ganho muda nas recompensas após o nível 5. Atributos ofensivos e dano regional são derivados ao jogar. Os graus continuam automáticos e as habilidades atuais permanecem sem recarga adicional.

## Fase G

Planejamento aprovado para implementação futura. O nível do item é definido na origem. A região ou o encontro determina a faixa da recompensa, sem ajuste automático ao nível do jogador. O uso de equipamento é livre por classe. Conservar as exigências de arma das habilidades, inclusive escudo.

Separar a raridade do nível. A [tabela aprovada](../ROTEIRO-IA.md#equipamento-e-raridade) define a quantidade de bônus. A chance de queda, os intervalos de valores, os limites de crítico e o catálogo definitivo de efeitos serão calibrados durante a G. O machado com onda sísmica em crítico, as adagas que recuperam stamina ao derrotar, o cajado que divide projéteis, o arco com flecha adicional e o escudo com cura em bloqueio perfeito são ideias para avaliação. A última depende de uma regra de bloqueio perfeito ainda não definida.

A G.1 grava o formato v7 e lê v1–v7. O gerador continua na versão 3. O conjunto legado recebe nível 1, raridade comum e nenhum bônus, independentemente do nível do jogador. A conversão é feita em memória e a primeira gravação sobre um formato anterior preserva uma cópia com o número do formato antigo. Durabilidade, fabricação, aprimoramento e economia ficam fora dos seis blocos.

### G.2 · Kit e persistência

O botão de teste entrega 13 exemplares uma vez por partida, mediante clique e com 13 vagas disponíveis. X continua emprestando armas. Uma partida sem classe pode possuir e vestir peças sem receber uma classe, novas habilidades ou progresso. As restrições de combate da exploração livre permanecem. Três anéis permitem ensaiar as trocas antes da G.4. Seus bônus são demonstrativos.

O formato v8 registra se o kit foi recebido e a célula de cada equipamento guardado. Saves v1–v7 são lidos sem conceder kit automaticamente. Na primeira gravação da migração, a cópia de segurança conserva o formato de origem.

### G.3 · Armas e exploração livre

A partir da G.3, equipar pela mochila em partida sem classe libera as três habilidades do conjunto em todo o mundo. A classe gravada permanece vazia e o crescimento de atributos continua o da exploração livre. Em personagens com classe, permanece a regra da F.5 de exigir o equipamento compatível. Empréstimos de X seguem as restrições de treino e não herdam os bônus das peças guardadas.

O mostruário opcional usa dez vagas uma vez por partida. O save v9 registra o recebimento, preserva os modificadores e lê v1–v8. Efeitos lendários são fixos por categoria. O escudo devolve mana ao bloquear de frente. Não foi introduzida janela de bloqueio perfeito. Os valores são iniciais e ficam para calibração na G.6. Anéis continuam demonstrativos.

## G.4 · Trajes e save v10

O formato 10 lê v1–v9 e grava a retirada do kit e a preferência de ocultar o capacete. Os pontos investidos continuam separados dos bônus. As trocas preservam os saldos absolutos de vida, mana e stamina até o novo limite. O multiplicador de dano recebido é 100 / (100 + resistência + defesa).

A mochila passou de 28 a 56 espaços com rolagem para acomodar os kits. O kit de armaduras é opcional, uma vez por partida. A distribuição por saque fica para G.5.

## G.5 · Save v11

Leitura de v1–v10 com registro de saque vazio. V11 salva os setores abertos, o contador de derrotas elegíveis e as recompensas pendentes com posição e exemplar. A coleta transfere o mesmo ID para o inventário. Baú aberto continua aberto mesmo se o item for descartado. Para inimigos, os prazos de retorno da progressão impedem repetir a derrota. Um novo ciclo pode deixar outra peça mesmo se a anterior ainda estiver no chão.

E prioriza conversa disponível, depois saque próximo e por último exame. F e G permanecem independentes. O jogador precisa abrir e recolher em comandos distintos. Os pesos são iniciais e ajustáveis.

## G.6 · Curvas e bônus

Na amostra de referência, a vantagem do par de adagas lendário sobre o comum no nível 20 era 55%. O menor bônus repetido nas duas mãos agora contribui pela metade. Isso inclui o escudo e independe da ordem das mãos. Bônus distintos continuam integrais. Do nível 11 em diante, o fator de nível das armas e o dano bruto regional crescem 3 pontos percentuais por nível sobre a base. O nível dos encontros continua ligado ao mundo. Na faixa 1 dos Cascardos, cinco pontos percentuais passam de comum para incomum para oferecer bônus mais cedo sem elevar a frequência de drops.

O save continua v11. Os exemplares salvos preservam nível, raridade e modificadores. O cálculo dos efeitos ativos usa as novas curvas. O ajuste de raridade vale apenas para sorteios futuros.

## Fase H · Planejamento

- H.1 concentra a melhoria do mapa. A proposta de acesso é M para Exploração e um seletor para Completo durante os testes. A seta indica posição e orientação nas duas vistas. Os PINs pessoais podem indicar um destino desconhecido sem revelar a área. Os ícones de entradas dependem de descoberta real.
- O atlas científico continua disponível no F6. O mapa de aventura não terá seletor de temperatura, umidade ou camadas do gerador.
- A instância combina módulos artesanais e conexões por seed. A dificuldade vem da região. Preservar equipamento, habilidades e pet nas transições.
- Derrota devolve à entrada sem perder itens. Sair preserva a tentativa. Uma nova vitória premiada exige reinício explícito. A política de reaparecimento dos grupos será calibrada em H.6.
- Os controles finos dos PINs, o raio de revelação e o acesso final ao modo Completo são propostas de interface a conferir em H.1. Não há mudança do formato v11 nesta revisão.

## H.1 · Save v12 e gerador 4

A nova geometria exige revisão do gerador. Saves v1–v11 continuam legíveis. O mapa legado começa perto da posição retomada. Para posições antigas ocupadas por estruturas, a retomada usa a praça como alternativa segura. A gravação mantém a política de cópia do arquivo legado. Cada partida tem máscara de 8 KiB antes da serialização, descobertas e até 128 PINs com nomes de até 32 caracteres.

A exploração revela seis células ao redor da célula atual. O raio de descoberta da entrada é de 16 blocos. O mapa completo mostra o terreno da seed sem antecipar marcadores de ruínas. Nenhuma ligação entre pontos de teleporte é preenchida. A travessia continua reservada à H.2.

## H.2 · Save v13 e mobilidade

A planta v1 mantém o gerador exterior 4. Saves anteriores a v13 iniciam sem visitas internas. Ao salvar dentro das ruínas, gravar o ponto seguro exterior e o ID da instância ativa. Retomar no salão de entrada da mesma planta com as salas descobertas, vínculo do pet e baú preservados. Se a planta não for compatível, permanecer no exterior. A reentrada espontânea também começa no salão inicial. Nenhum reinício de tentativa nesta etapa.

Rolamento de quatro blocos com duração máxima de 0,34 s, reduzida em corrida rápida para acompanhar a velocidade inicial. Sem recuperação adicional após o giro. Mantidos custo, intervalo entre esquivas e parâmetros do dash. Um ataque segurado inicia na primeira atualização de combate livre. O arco volta a carregar e ainda exige soltar para disparar.

H.2 · Planta v2. Mantemos o save v13 e o estado do baú. Uma partida gravada dentro da planta anterior retorna ao exterior. A descoberta interna recomeça ao entrar na nova planta.

## H.3 · Salas limpas

Na planta v2 o par sala e posto fornece o bit 2 × sala + posto em Visita.Mortos. Campo opcional do save v13, zero em partidas da H.2. Reservar esses índices ao alterar a composição futura. A contagem de derrotas no saque interno deve coincidir com os bits. Os sobreviventes recuperam a vida ao reentrar, os mortos não voltam. O saguão não recebe invasões das alas. Morte do jogador devolve ao exterior antes do renascimento. A arena continua reservada.

H.3 · Aventureiro de testes. Com Armas.AventureiroVersatil ativo, as teclas 1–3 seguem a arma da mochila ou do arsenal. Espada simples usa Aventureiro, espada com escudo usa Paladino, machado usa Guerreiro, adagas usam Ladino, arco usa Patrulheiro e cajado usa Mago. Sem arma não há habilidades. A ficha mantém sua classe. F5 em debug sem argumentos inicia como Aventureiro em partidas novas, preservando saves existentes. Antes da versão final, decidir se a regra ou a classe será removida.

## H.4 · Tentativa e recompensas

Save v13 mantém a planta v2. Visita.Marcos é opcional e inicia em zero em arquivos anteriores. Guarda chave, grade de jade e alavanca. As runas reiniciam ao entrar. O primeiro posto do segredo mantém a derrota antiga ao ser promovido a elite. Os baús internos usam a entrada mais 0, 16 ou 32 para distinguir comum, segredo e arena. Cada relíquia sorteia uma peça rara ou superior. O saque pendente mantém o identificador. O guarda da arena é um Bastião de elite, separado do chefe da H.5.

## H.5 · Vitória e Seiva Ancestral

Mantido o save v13. O posto par da arena permanece reservado ao guarda da H.4. O posto ímpar registra a vitória do chefe. Uma luta incompleta reinicia ao abandonar a arena ou carregar. O prêmio é cinco vezes a XP regional e um machado lendário por vitória. A chave machado.seiva entra no catálogo persistente, fora do sorteio comum e do arsenal. O item permanece como saque pendente até a coleta. Versões anteriores sem o modelo não devem abrir partidas que já contêm a nova arma.

## H.6 · Vitória por tentativa

Save v14. Partidas v13 assumem tentativa 1 e itens sem marca de resgate. A planta continua na versão 2. Uma planta incompatível preserva o histórico no exterior até reinício confirmado. Derrota e saída mantêm o progresso lógico. Sobreviventes e chefe ainda vivo voltam inteiros. Nova tentativa mantém a planta, o mapa externo e os PINs, renova as salas, os inimigos e os baús e altera a seed do saque. Cada pendência conserva o identificador original e passa ao ponto de resgate. A Seiva Ancestral continua garantida por vitória.

## H.7 e I · Planejamento

Adotar a [regra de seres voxel](DIRECAO-ARTISTICA.md#seres-voxel). Aumentar dificuldade primeiro por aproximação, cadência e coordenação com avisos legíveis. Evitar inflar vida e dano como resposta à lentidão. Valores finais dependem de testes. Manter compatibilidade dos saves e medir o impacto antes de ampliar a população.

## H.7.1 · Cascardos

Os postos do bando seguem a ordem Folha, Corredor e Couraçado. O resto do ID por três determina a variante sem mudar a distribuição, a vida, o dano, o saque ou o save v14. O aviso trava a direção. A carga desloca o corpo em subpassos de até 0,09 bloco, respeitando o território, obstáculos e vizinhos. A rua de treino mantém limites próprios.

## H.7.2 · Funções dos vigias

Reutilizar os IDs, a composição dos encontros, a vida e o dano existentes. Elite recebe coroa, ombreiras, 10% de velocidade adicional de perseguição e recuperação 12% menor. A previsão da posição termina ao iniciar o aviso. Preservar o intervalo compartilhado de ataques. Sem alteração no save v14 ou no Guardião das Raízes.

## H.7.3 · Guardião

Manter vida, dano, coroa vulnerável, núcleo frontal na recuperação e regras de recompensa da H.6. Acima de 3,3 blocos, alternar aproximação e ataques de área ou investida. Congelar direção ao anunciar. A recuperação passa de 1,55 para 1,22 s na Vigília e de 1,15 para 0,82 s na Fúria. Save v14 preservado.

## H.7.4 · Planta v3

A seed continua usando a topologia 2 com as mesmas escolhas aleatórias e ordem de salas. Conservar tentativas, marcos, salas descobertas, mortes e baús abertos. Na primeira entrada de uma visita v2, as pendências passam ao resgate na entrada com os mesmos IDs. Versões desconhecidas continuam protegidas. O formato da partida permanece v14. O baú do chefe representa o próprio item pendente e entrega a Seiva com E sem repetir o sorteio.

## H.7.5 e H.7.6 · Ritmo de combate

Esmagamento de raio 5,5 e varredura de 7,5. Investida limitada pelo cenário até 16/20 blocos. Cinco ou sete zonas de raízes e estilhaços conforme a fase. A ruptura se propaga a 13/16 blocos por segundo. Avisos fixam a mira. Os intervalos de 0,75/0,45 s mantêm o núcleo protegido. A recuperação final de 1,4/1,15 s expõe o núcleo. A coroa continua vulnerável.

O botão esquerdo segue reservado durante gestos e deslocamentos enquanto pressionado. Soltar antes da liberação cancela a reserva. Arco e cajado podem emendar o básico após 0,16 s de animação depois da soltura da habilidade. O arco continua disparando ao soltar. Sem alteração do save.

## H.7.7

Somente a malha da instância estável usa paralelismo limitado. Nós e recursos do Godot permanecem na thread principal. O corte visual por distância preserva a simulação. Save v14 inalterado. Corpo.PousoProtegido é transitório e deve ser consultado no quadro do primeiro pouso após teleporte aéreo bem-sucedido. Limpar no passo seguinte em solo ou ao nadar. Não concede invulnerabilidade de combate.

## I.1 · Gerador 5

Manter formato v14, seed, mapa, PINs e IDs de ruínas. O gerador 5 modifica terrenos antes livres. Aceitar geradores 1 a 4 e manter o backup automático no primeiro salvamento de atualização. Se uma nova construção bloquear a posição antiga, usar a praça inicial e reagrupar o pet. Revelar assentamentos pela célula já explorada sem criar novos IDs no save.

## I.2 · Gerador 6

A mudança de posição de fachadas e móveis exige revalidar as coordenadas dos saves do gerador 5. O formato continua v14. Mantemos o backup ao atualizar e a recuperação de posição bloqueada na praça inicial. Sem mudanças nas estradas, PINs, ruínas ou vila da missão de Nara. A praça e os três prédios especializados aparecem nos núcleos novos com seis ou mais construções.

### I.2 · Gerador 7

A rede mantém o perímetro de reserva inicial para que as posições sejam sorteadas antes da expansão. As fachadas recuam conforme relevo, água e reservas vizinhas. O eixo das estradas tem prioridade sobre a terraplanagem. Aceitar o gerador 6 e conferir a posição anterior como nas demais migrações.

## I.3 · Identidade dos moradores

Formato v14 e gerador 7 preservados. A seed e a planta reproduzem as fichas, inclusive em partidas anteriores. A posição exata na rotina e a sequência das falas reiniciam ao carregar. A simulação não avança durante menus, treino ou ruínas. Moradores itinerantes não impedem a passagem.

## Proposta I.3.1 a I.3.3

Separar as combinações iniciais de NPCs das opções manuais do jogador. Perfis orientam valores iniciais e não afetam atributos. Manter os personagens salvos com suas peças explícitas. A mudança de catálogo e o formato de armazenamento ainda dependem de aprovação e testes. Nenhuma migração nesta revisão.

## I.3.1 · Catálogo de NPCs

Preservar a ordem dos nomes e as chaves de geração de endereço, profissão, espécie, pele, cabelo e olhos. O catálogo associa o perfil explicitamente a cada entrada. A aparência revista é reconstruída ao abrir um mundo existente. Gerador 7 e save v14 mantidos. Criação manual e galeria permanecem pendentes.

## I.3.2 · Formato 15

Aparencia.Estilo passa a ser obrigatório nas fichas de jogador v15. Para fichas anteriores, Masculino representa a renderização original e preserva as peças explícitas. Não inferir estilo pelo nome nem reaplicar os padrões ao carregar. Partidas sem ficha continuam válidas. A gravação de atualização preserva o backup da versão anterior. Gerador 7, colisão e atributos mantidos.

I.3.2 — PaletaComum opcional na v15. Novas criações usam a paleta Vareli em todas as espécies. A ausência do campo mantém as cores por espécie dos saves anteriores e dos NPCs.

I.3.2.1 — Médio foi anexado à lista de cortes para preservar os índices da v15. Malha e pivô dos ombros compartilham a distância definida no Modelo D. Moradores mantêm a geometria aprovada.

I.3.3 — Galeria isolada no editor. Seis pontos da seed 42 reproduzem moradores por identidade e Nara usa o modelo da vila. Sem alterações de formato ou gerador.

I.4 — A v16 mantém o gerador 7. Saves v1–v15 recebem 60 moedas e lojas ainda fechadas na migração. A primeira visita cria o estoque por ID de morador. Bancas vazias também são salvas. Validar IDs entre posse, comércio, saques e ruínas. Preços provisórios e serviços sem avanço do relógio.

I.4.1 — Retrato construído com FichaLocal.Montar. Armas usam a malha do combate, vestíveis usam o avatar e o anel usa o ícone voxelizado. Comparação sem mutar estoque ou posse. A janela comercial fecha antes de abrir a mochila ou salvar.

I.5 — Save v17 mantém gerador 7. Campo Vinculos guarda espécie ativa, domesticação do Luneco e trilhas separadas. V1–v16 sem esse campo conservam Pet como Brumelo quando presente. Ausência de Pet não concede amizade. A escolha da segunda espécie e os intervalos de progressão são provisórios.

I.6 — Formato v18 com PedidoLocal e gerador 7. O pedido da carpintaria só progride com amizade e conversa com Nara. A recompensa única é metade do preço de uma arma inicial. A reserva preserva o companheiro e não concede bônus ambientais.

## Fase J

Planejamento aprovado. O personagem viaja entre mundos. Compartilhar seed e versão reproduz a geografia e mantém separado o progresso individual. A troca de mundo preserva vínculos e não repete concessões iniciais.

O risco regional orienta a escolha do jogador sem bloquear acesso por nível. Apenas o pet ativo poderá conceder vantagem contextual. Valores, efeitos específicos e curvas de recompensa ficam para validação nos respectivos blocos.

J.1 — Um arquivo por perfil, com uma partida local nesta etapa. O GUID original evita importar a mesma partida duas vezes. user://partida.json permanece intacto na importação. Arquivo temporário validado antes da publicação, cópia .bak da última versão substituída e recuperação explícita com retenção do arquivo danificado. A data de sessão é a última abertura ou gravação. P salva e permanece no jogo. Salvar e sair espera a gravação e retorna ao menu.

J.2 — Perfis v1 usam o GUID do perfil como identidade do mundo de origem. Preservar a cópia anterior e migrar partidas antigas pelo fluxo de retomada antes de viajar. A geografia depende da seed e do gerador 7. Novas instâncias da mesma seed têm progresso separado. Uma primeira visita verifica solo seco, altura, degraus e passagem na estrada até a praça. Coletas são locais e a validação dos consumíveis considera todas as origens do personagem. Posição, PINs, encontros, lojas, pedidos, baús e ruínas acompanham o par. Vínculos, saldo, itens e kits acompanham o personagem.

J.3 — Mantidos os formatos anteriores. Itens existentes, inclusive de testes antigos, são preservados. Só a criação concede o equipamento e o saldo inicial de 60 moedas. Inventário restaurado, mesmo vazio, não renova o kit. Perfis antigos sem classe conservam o repertório derivado da arma. O modo Desenvolvedor começa na seed 42 e grava em user://treino-j3.json. Configurações gráficas de treino usam user://graficos-treino.cfg. O arquivo legado fica reservado à importação. Laboratórios avulsos não gravam partidas normais.
