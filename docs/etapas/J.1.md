# J.1 · Perfis e salvamentos

55a–55f · Aprovada com ajustes de orelhas e machado. Integrada à main em c54fe6a. [Roteiro](../../ROTEIRO-IA.md#blocos-da-fase-j)

## Escopo

- 55a · Criar o menu com Continuar, Nova partida e seleção de perfis. Mostrar quando ainda não houver partida.
- 55b · Listar personagens com nome, aparência voxel, classe, nível e última sessão. Usar identificadores independentes do nome.
- 55c · Organizar múltiplos salvamentos e identificar o personagem e a partida antes de carregar.
- 55d · Separar os dados do personagem do progresso local e importar o save v18 com seu mundo original. Preservar uma cópia recuperável.
- 55e · Proteger a gravação contra interrupção. Informar falhas de leitura e oferecer recuperação sem sobrescrever outros perfis.
- 55f · Verificar retomada, migração repetida e isolamento entre perfis, inclusive com nomes iguais.

## Aceitação

Retomar um save antigo duas vezes sem duplicar itens. Alternar dois perfis, corromper apenas uma cópia de teste e confirmar que o outro continua acessível.

Compilar e conferir a lógica do bloco. Deixar testes visuais e medições com o autor conforme o [protocolo](../DESEMPENHO.md). Registrar pendências e aguardar aprovação.

## Verificação técnica

Build sem erros ou avisos. TesteProgressao conferiu dois perfis homônimos, importação repetida, arquivo truncado, recuperação e preservação do segundo perfil e do original. Sessão Godot sem janela com dados isolados passou por Nova partida, criação existente, exploração, Salvar e sair e Continuar. Conferir [apresentação e controles](../../jogo/PROJETO.md#j1--perfis) no F5.
