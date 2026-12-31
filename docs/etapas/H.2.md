# H.2 · Interiores procedurais

**Bloco 2 · Planejamento aprovado. Implementação pendente.** Branch prevista `fase-h.2`. [Roteiro](../../ROTEIRO-IA.md#blocos-da-fase-h) · [Validação](../DESEMPENHO.md#fase-h)

Entrar, explorar e sair de uma instância modular das Ruínas.

## Escopo

- **44a** · Criar transição curta pela entrada e retorno ao exterior na posição segura correspondente. Preservar personagem, recursos, equipamento, missão e companhia do Brumelo.
- **44b** · Definir encaixes por direção, altura e espaço livre em módulos voxel artesanais de salão, corredor, escada, bifurcação, segredo e arena.
- **44c** · Gerar pela seed e identidade da entrada de 6 a 12 salas com caminho principal, ramificações e tesouro opcional. Reservar a arena sem gerar o chefe.
- **44d** · Validar portas, desníveis, colisão, espaço da câmera, passagem do pet e conectividade até a saída. Regerar de modo determinístico ou usar arranjo seguro se falhar.
- **44e** · Aplicar iluminação própria e referências visuais para orientar a exploração. Revelar o mapa interno por sala e manter separado o mapa exterior.
- **44f** · Permitir sair e reentrar. Preservar versão do arranjo e descoberta interna. Definir retomada segura para gravação no interior desde a primeira entrega jogável.

## Critérios de aceitação

Repetir uma entrada na mesma seed e comparar a planta. Verificar caminho de ida e volta, acesso a escadas, sala opcional, mapa interno, câmera e retorno com pet. Conferir a variação entre seeds e a retomada após salvar.

Compilar o bloco, registrar as verificações técnicas e orientar o autor nos testes visuais. Aguardar aprovação antes de publicar ou avançar.
