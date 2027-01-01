# I.3.2 · Personalização do jogador

51j–51l · Implementado na fase-i.3. Avaliação visual pendente. [Roteiro](../../ROTEIRO-IA.md#blocos-da-fase-i) · [Prancha e critérios](../DIRECAO-ARTISTICA.md#propostas-femininas)

Oferecer estilos iniciais feminino e masculino independentes da classe, espécie e equipamento.

## Escopo

- 51j · Seleção de estilo na criação, com prévia 3D e acesso pelos seis modelos e pelo modo manual.
- 51k · Permitir ajustes independentes de corpo, rosto, cabelo e barba. Penteados compartilhados e barba opcional. Manter regular e robusto e avaliar esbelto. Não sobrescrever as escolhas manuais ao trocar classe ou equipamento.
- 51l · Persistir as escolhas e testar a leitura de personagens anteriores sem alterar seu visual. Validar índices de catálogo e compatibilidade antes de definir eventual migração.

## Aceitação

Criar, equipar, salvar e recarregar representantes das três espécies. Conferir estilos em todas as classes, incluindo elmos e armas de duas mãos. Manter atributos e colisão.

## Resultado

51j · Botões Masculino e Feminino no topo da criação. Os seis modelos e o modo manual partem do estilo selecionado. A prévia acompanha cada alteração.

51k · Corpo regular, robusto ou esbelto. Oito penteados compartilhados, barba opcional, olhar, vestuário e cores independentes. Ao mudar estilo, corpo, corte e barba que ainda correspondem ao padrão anterior recebem o novo padrão. Mudar de classe ou vestir armadura mantém a ficha. O rabo alto fica recolhido com elmo.

51l · TesteProgressao verificou transição v14 para v15 sem campo de estilo no original, três espécies nos dois estilos, arma de duas mãos, troca de elmo, combinação manual e rejeição de índice inválido. Criacao.tscn com --validar-51k verificou os 12 pares de modelo e estilo, edição manual e ida e volta pelas seis classes sem capturas. Conferir o encaixe visual no F6.

Reforçada a cobertura lateral e traseira Brumor nos cortes com cabelo. Build limpo e testes de progressão e criação aprovados, incluindo amostras de cobertura voxel e paleta compartilhada. Revisão visual com o autor.
