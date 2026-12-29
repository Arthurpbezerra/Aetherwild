# F.1 · Experiência e níveis

**Bloco 1 · Implementado em `fase-f.1`. Build limpo e [ensaio de regras e saves](../DESEMPENHO.md#fase-f) concluídos. [F5 aprovado pelo autor](../../jogo/PROJETO.md#f1--experiência-e-níveis).** [Roteiro](../../ROTEIRO-IA.md#blocos-da-fase-f) · [Visão do jogo](../VISAO-DO-JOGO.md) · [Validação](../DESEMPENHO.md#fase-f)

Ganhar XP ao vencer um encontro ou concluir uma missão e perceber o avanço ao retornar à região.

## Escopo

- **31a** · Curva de XP crescente e limite inicial configurável de nível 20. Definir o comportamento da barra no limite.
- **31b** · Conceder XP uma vez por derrota válida ou conclusão. Excluir treino, encontros de teste, moradores e pets.
- **31c** · Processar subidas múltiplas, conservar o excedente entre níveis e preservar XP ao morrer.
- **31d** · Exibir nível, barra de XP e aviso breve de evolução com efeito visual e sonoro. Mostrar nível dos inimigos junto à identificação.
- **31e** · Definir nível pela região e dificuldade. Controlar reaparecimento natural por setor, intervalo e distância segura. Descarregar o setor ou recarregar a partida não deve antecipar o retorno.
- **31f** · Persistir progresso e estado dos encontros. Migrar saves anteriores sem repetir recompensas de missões já concluídas.

## Critérios de aceitação

Conferir XP antes e depois de uma vitória, da missão do Brumelo e de uma derrota. Reabrir o save, revisitar o setor e comparar o nível do mesmo tipo de inimigo. Conferir tecnicamente excedente, teto, duplicação e leitura das versões anteriores.

Na execução, compilar, atualizar o guia e o estado. Deixar a validação visual e as medições com o autor. Parar antes da F.2.
