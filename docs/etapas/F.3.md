# F.3 · Stamina, mana e combate

**Bloco 3 · Implementado em `fase-f.3`. Compilação limpa e verificação isolada concluída. [Bloco 3 e HUD](../../jogo/PROJETO.md#f3--recursos) aprovados pelo autor.** [Roteiro](../../ROTEIRO-IA.md#blocos-da-fase-f) · [Visão do jogo](../VISAO-DO-JOGO.md) · [Validação](../DESEMPENHO.md#fase-f)

Administrar recursos sem penalizar deslocamentos comuns pelo mundo.

## Escopo

- **33a** · Ativar stamina e mana com máximos derivados dos atributos e recuperação parametrizada.
- **33b** · Definir entrada e saída do estado de combate por eventos de hostilidade e intervalo de segurança ajustável.
- **33c** · Cobrar corrida apenas em combate. Fora dele, correr livremente. Garantir caminhada ao esgotar stamina.
- **33d** · Integrar esquiva e a reserva de recursos das futuras habilidades. Evitar cobrança duplicada ou por ação recusada.
- **33e** · Atualizar as barras de vida, stamina e mana, com retorno claro ao faltar recurso.
- **33f** · Tratar morte, respawn, troca de menus e retomada do save sem valores negativos ou acima do máximo.

## Critérios de aceitação

Correr antes, durante e depois de um encontro. Esgotar a barra, caminhar e recuperar. Testar esquiva sem saldo, regeneração e retorno após morrer. Conferir que sair do alcance libera a corrida após o intervalo.

Na execução, compilar, atualizar o guia e o estado. Deixar a validação visual e as medições com o autor. Parar antes da F.4.

Refino 33e · Vida e mana sem ícones, XP com consulta pelo cursor e stamina em arco transitório. Três encaixes vazios reservados para habilidades. Conferir pelo F5 também em primeira pessoa e ao redimensionar a janela.

## Complementos entregues juntos na fase-f.3

- **3.1 · 33g** — identidade compartilhada, abas, ícones e troca direta com I e C.
- **3.2 · 33h** — mochila com 28 espaços, pilhas positivas, filtros, seleção, consumo e descarte confirmado. Proteger o equipamento inicial.
- **3.3 · 33i** — ficha com modelo giratório, nível, classe, XP, oito bônus e prévia reversível dos pontos.

Build e teste isolado passaram. Aprovados pelo autor após [conferência visual](../../jogo/PROJETO.md#mochila-e-personagem). Parada antes do bloco 4.
