# F.2 · Atributos e estatísticas

**Bloco 2 · Implementado em `fase-f.2`, aprovado pelo autor. [Guia](../../jogo/PROJETO.md#f2--atributos).** [Roteiro](../../ROTEIRO-IA.md#blocos-da-fase-f) · [Visão do jogo](../VISAO-DO-JOGO.md) · [Validação](../DESEMPENHO.md#fase-f)

Combinar identidade da classe e decisões individuais de desenvolvimento.

## Escopo

- **32a** · Definir valores iniciais e crescimento automático por classe, independentes de aparência.
- **32b** · Conceder pontos livres por nível e validar gastos contra o saldo disponível.
- **32c** · Aplicar Vitalidade à vida máxima e Força ao dano físico.
- **32d** · Aplicar Destreza à agilidade e velocidade de ataque, integrando os ajustes de ritmo já existentes.
- **32e** · Aplicar Inteligência ao dano mágico e à capacidade de mana. Aplicar Resistência à defesa e à capacidade de stamina. F.3 regula o consumo.
- **32f** · Disponibilizar consulta e distribuição mínima, salvar escolhas e recalcular valores derivados ao carregar.

## Critérios de aceitação

Comparar duas classes no mesmo nível e a mesma classe em aparências distintas. Impedir saldo negativo, gastar um ponto e reabrir a partida. Confirmar que reequipar uma arma ou carregar duas vezes não acumula bônus. Preservar o cálculo decimal e a exibição arredondada.

Na execução, compilar, atualizar o guia e o estado. Deixar a validação visual e as medições com o autor. Parar antes da F.3.
