# F.4 · Sistema de habilidades

**Bloco 4 · Implementado e aprovado pelo autor em fase-f.4.** [Roteiro](../../ROTEIRO-IA.md#blocos-da-fase-f) · [Visão do jogo](../VISAO-DO-JOGO.md) · [Validação](../DESEMPENHO.md#fase-f)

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

## Entrega

- 34a–34b. Catálogo com ID estável, classe, espaço, requisitos, custos e graus. Três ações no Input Map em 1, 2 e 3. [Atalhos de teste](../../jogo/PROJETO.md#atalhos-atuais-do-f5) isolados do F5 normal. Só a primeira tem uma habilidade de prova.
- 34c–34d. Validação na entrada e na soltura. O preparo usa a animação do cajado. Esquiva interrompe o preparo. A cobrança de mana ocorre na emissão, inclusive se o alvo sair da trajetória depois. Recuperação segue o ciclo do cajado, sem recarga adicional. A recarga opcional é testada apenas no ensaio isolado.
- 34e–34f. Bola de fogo conta como a primeira das 18. Projétil laranja de alvo único, com dano mágico, colisão, som e resposta de impacto existentes. O grau deriva de classe e nível. Indicador provisório no primeiro espaço do HUD. [Guia de teste](../../jogo/PROJETO.md#f4--bola-de-fogo).

Build e ensaio isolado aprovados. Conferir em jogo a mira, a animação, o contato, a leitura do HUD e a devolução do controle. As outras 17 habilidades continuam no bloco 5.
