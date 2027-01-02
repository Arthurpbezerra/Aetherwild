# J.3 · Início da aventura

57a–57f · Implementada na fase-j.3. Avaliação visual com o autor. [Roteiro](../../ROTEIRO-IA.md#blocos-da-fase-j)

## Escopo

- 57a · Conectar a criação existente à nova partida, preservando personalização independente da classe.
- 57b · Apresentar as classes com suas armas e habilidades antes de confirmar.
- 57c · Conceder equipamento e recursos iniciais uma vez por personagem e sincronizar mochila, HUD e habilidades.
- 57d · Orientar a primeira exploração com instruções contextuais e uma pista para a vila e o Brumelo.
- 57e · Separar o modo desenvolvedor, com atalhos, arsenal e cenários de teste, das partidas normais e de seus arquivos.
- 57f · Verificar criação, cancelamento, retomada e acesso aos laboratórios pelo F6.

## Aceitação

Iniciar com cada classe e usar o equipamento inicial. Confirmar que trocar de mundo não renova o kit e que o treino não altera a partida normal.

Compilar e conferir a lógica do bloco. Deixar testes visuais e medições com o autor conforme o [protocolo](../DESEMPENHO.md). Registrar pendências e aguardar aprovação.

## Verificação técnica

Compilação limpa. TesteProgressao validou equipamento e saldo únicos nas seis classes, compatibilidade das 18 habilidades, retomada vazia e regressão de viagens. A criação preservou 12 variantes e a edição manual. Laboratorio.tscn inicializou sem janela. Em pasta isolada, cancelar, criar, salvar no treino e retomar preservou os bytes do perfil normal. O modo sem janela não capturou o cursor e o teste acionou diretamente Salvar e sair. Conferir a tecla I, uso das armas e apresentação no [guia](../../jogo/PROJETO.md#j3--início-da-aventura).
