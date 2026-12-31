# H.2 · Interiores procedurais

**Bloco 2 · 44a–44f implementadas. Avaliação visual aprovada.** Branch `fase-h.2`. [Roteiro](../../ROTEIRO-IA.md#blocos-da-fase-h) · [Validação](../DESEMPENHO.md#fase-h)

Entrar, explorar e sair de uma instância modular das Ruínas.

## Escopo

- **44a** · Criar transição curta pela entrada e retorno ao exterior na posição segura correspondente. Preservar personagem, recursos, equipamento, missão e companhia do Brumelo.
- **44b** · Definir encaixes por direção, altura e espaço livre em módulos voxel artesanais de salão, corredor, escada, bifurcação, segredo e arena.
- **44c** · Gerar pela seed e identidade da entrada de 8 a 12 salas com caminho principal, ramificações e tesouro opcional. Reservar a arena sem gerar o chefe.
- **44d** · Validar portas, desníveis, colisão, espaço da câmera, passagem do pet e conectividade até a saída. Regerar de modo determinístico ou usar arranjo seguro se falhar.
- **44e** · Aplicar iluminação própria e referências visuais para orientar a exploração. Revelar o mapa interno por sala e manter separado o mapa exterior.
- **44f** · Permitir sair e reentrar. Preservar versão do arranjo e descoberta interna. Definir retomada segura para gravação no interior desde a primeira entrega jogável.

## Critérios de aceitação

Repetir uma entrada na mesma seed e comparar a planta. Verificar caminho de ida e volta, acesso a escadas, sala opcional, mapa interno, câmera e retorno com pet. Conferir a variação entre seeds e a retomada após salvar.

Compilar o bloco, registrar as verificações técnicas e orientar o autor nos testes visuais. Aguardar aprovação antes de publicar ou avançar.

## Entrega

Instância de 8 a 12 salas por entrada. A planta inclui escadas, bifurcações, salas secretas, baú comum opcional e arena vazia. A retomada ocorre no salão de entrada. [Resultados técnicos](../DESEMPENHO.md#h2--travessia) e [teste pelo F5](../../jogo/PROJETO.md#h2--interiores-e-rolamento). Os ajustes de rolamento pedidos junto ao bloco também estão no guia. Os novos inimigos permanecem na H.3.

## Refinamento visual

A entrada e a saída receberam arco modular, luz e superfície animada, com ação E em proximidade. Os ambientes usam colunas, relevos, vergas, lanternas e mosaicos menores que o bloco físico. O teste técnico cobre a criação do arco e das peças. A avaliação de composição, contraste e leitura do portal fica com o autor. Rolamento aprovado e preservado.

O saguão de 27 × 27 × 16 blocos tem colunatas laterais, lustre e mosaico central. As três alas independentes retornam a ele. Para a H.3, prever que o saguão permaneça seguro depois de limpo durante a exploração.
