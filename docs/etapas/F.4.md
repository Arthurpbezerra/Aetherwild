# F.4 · Sistema de habilidades

**Bloco 4 · Planejamento aprovado, implementação pendente.** [Roteiro](../../ROTEIRO-IA.md#blocos-da-fase-f) · [Visão do jogo](../VISAO-DO-JOGO.md) · [Validação](../DESEMPENHO.md#fase-f)

Permitir que as seis classes usem o mesmo sistema de ativação e evolução.

## Escopo

- **34a** · Definir identificador estável, classe, armas compatíveis, custo, alcance, recarga e graus de evolução de cada habilidade.
- **34b** · Mapear ações configuráveis sem conflitar com câmera, mapa, HUD, arsenal ou comandos de desenvolvimento.
- **34c** · Validar alvo, linha de visão, equipamento e estado do jogador antes de confirmar a ação.
- **34d** · Integrar preparo, execução, recuperação e interrupção às animações. Registrar o momento de cobrança e início da recarga.
- **34e** · Reutilizar dano, defesa, projéteis e efeitos existentes. Preservar o ataque básico definido pela arma e a proteção de NPCs e pets.
- **34f** · Provar o fluxo com uma habilidade do catálogo em ambiente de teste, incluindo melhoria por nível, retorno visual e persistência de desbloqueios.

## Critérios de aceitação

Testar um uso válido e recusas por arma, alcance, recurso e recarga. Conferir que cada ação confirmada cobra uma vez, pausa corretamente e devolve o controle. A prova entra nas 18 habilidades de F.5.

Na execução, compilar, atualizar o guia e o estado. Deixar a validação visual e as medições com o autor. Parar antes da F.5.
