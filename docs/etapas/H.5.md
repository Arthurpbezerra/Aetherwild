# H.5 · Guardião das Raízes

**Bloco 5 · 47a a 47f aprovadas.** Branch `fase-h.5`. [Roteiro](../../ROTEIRO-IA.md#blocos-da-fase-h) · [Validação](../DESEMPENHO.md#fase-h)

Enfrentar o primeiro chefe e obter uma recompensa exclusiva.

## Escopo

- **47a** · Modelar o Guardião das Raízes com madeira, pedra e cristais. Preparar arena, câmera, colisão e barra de vida própria.
- **47b** · Animar golpe esmagador, varredura e investida com antecipação e recuperação.
- **47c** · Implementar raízes emergentes com áreas marcadas e ruptura com onda que permita saltar.
- **47d** · Ativar a segunda fase abaixo de 50% da vida. Sincronizar animações, sons e efeitos. Evitar combinações sem resposta possível.
- **47e** · Implementar pontos fracos localizados, com oportunidades para golpes aéreos e ataques à distância. Oferecer alternativas às seis classes.
- **47f** · Registrar vitória, abrir saída e conceder XP e saque exclusivo, incluindo arma com efeito próprio. Preservar recompensas pendentes se a mochila estiver cheia.

## Critérios de aceitação

Vencer com abordagens corpo a corpo e à distância. Conferir as seis ações, a mudança de fase, o salto sobre a onda e o dano localizado sem acertos duplicados. Reentrar após vencer e conferir a recompensa.

Compilar o bloco, registrar as verificações técnicas e orientar o autor nos testes visuais. Aguardar aprovação antes de publicar ou avançar.

## Entrega

O altar surge após a derrota do guarda da H.4. E inicia o combate. A sexta ação é um leque de estilhaços. Abaixo de 50% o chefe muda de cor, abre uma janela de reação, começa pela ruptura, reduz os preparos e passa de três para cinco linhas no leque. Coroa e núcleo frontal em recuperação multiplicam o dano localizado por 1,8. A saída retorna à floresta. [Teste manual](../../jogo/PROJETO.md#h5--guardião-das-raízes) e [resultados técnicos](../DESEMPENHO.md#h5--guardião).
