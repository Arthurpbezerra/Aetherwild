# G.5 · Loot e recompensas

**Bloco 5 · Planejamento aprovado. Implementação pendente.** Branch prevista `fase-g.5`. [Roteiro](../../ROTEIRO-IA.md#blocos-da-fase-g) · [Validação](../DESEMPENHO.md#fase-g)

Distribuir recompensas regionais de inimigos e baús com coleta manual.

## Escopo

- **41a** · Definir tabelas por categoria de inimigo e região, com pesos de raridade e chance de nenhuma recompensa.
- **41b** · Gerar recompensas em derrotas elegíveis, excluindo treino, moradores e pets. Usar o nível da região ou do encontro na origem.
- **41c** · Distribuir baús pela seed, em locais acessíveis, com identidade estável ao descarregar e recarregar setores.
- **41d** · Exibir nome próximo, raridade e feixe discreto. Permitir coleta manual sem disputar o foco com outras interações.
- **41e** · Transferir o item uma única vez. Se a mochila estiver cheia, preservar a recompensa disponível.
- **41f** · Persistir baús abertos, recompensas pendentes e coletas. Preparar tabelas reutilizáveis para chefes e masmorras da H.

## Critérios de aceitação

Abrir um baú, sair do setor e recarregar antes e depois da coleta. Repetir com inimigo, mochila cheia e reaparecimento legítimo. Verificar que o mesmo evento não concede uma segunda recompensa.

Ao concluir, compilar o bloco, atualizar o guia e o estado e deixar a validação visual com o autor. Aguardar aprovação antes de publicar ou avançar.
