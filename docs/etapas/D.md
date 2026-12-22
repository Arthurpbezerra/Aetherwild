# Fase D — Primeira experiência jogável

Partir da base modular de [11e](B.1.md). A personalização híbrida combina modelos editáveis e criação manual. Consultar as [tabelas de aparência e classe](../../ROTEIRO-IA.md#seis-modelos-predefinidos-de-aparência-18a).

Execute somente a linha solicitada. Consulte o [roteiro](../../ROTEIRO-IA.md) para os detalhes técnicos. Registre evidência funcional, visual, de desempenho e de regressão.

| Etapa | Entrega | Trabalho | Critério de aceitação |
|---|---|---|---|
| 18a | Variações e modelos | Expandir espécies, corpos, cabelos, barbas e paletas. Compor os seis modelos visuais com peças editáveis. | Verificar as 72 combinações estruturais em 144 vistas de frente e perfil antes das cores. Conferir também os seis modelos vestidos e coloridos. |
| 18b | Criação de aparência | Oferecer criação manual e edição dos modelos, nome e prévia. | Testar os dois caminhos, editar cada opção e conferir se a figura controlada corresponde à prévia. Trocar de modelo deve preservar o nome. |
| 18b.1 | Pescoço da Silvane | Refinar encaixe, gola, sombra e nuca. | Comparar os dois corpos em três vistas pelo F6 e verificar controles das demais espécies e entrada no mundo. |
| 18b.2 | Caminhada | Coordenar pernas, botas, ombros e mãos e criar laboratório permanente pelo F6. | Comparar os seis modelos em três vistas, com pausa e avanço por quadro. Validar contato e passagem sem deslizamento. |
| 18b.3 | Corrida | Ajustar corrida, transições e amplitude por proporção corporal. | Validar Shift, apoio, suspensão, velocidades, salto, degraus, natação e desempenho. |
| 18c | Classe e equipamento inicial | Selecionar a classe separadamente, visualizar os itens nas mãos e confirmar a criação. | Testar os 36 pares de modelo e classe. Editar um visual, trocar de classe e voltar. Conferir nome, edições, classe e itens na entrada no mundo, inclusive os dois encaixes de Ladino e Paladino. |
| 18c.1 | Armas e repouso | Refinar volume, cabos e poses por item. | Conferir seis classes de frente e perfil no F6, 36 pares, eixo e centro do punho, altura sobre o chão e retorno à criação. |
| 18c.2 | Equipamento em movimento | Ajustar respiração, caminhada, corrida, salto e recolhimento na natação. | Comparar as seis classes no laboratório e na exploração. Conferir as duas mãos e as transições de entrada e saída da água. |
| 19 | Interação | Selecionar um objeto próximo e ativar uma interação de acordo com a visão escolhida. | Testar dentro e fora do alcance e através de uma parede. Exibir resposta visível ao jogador. |
| 20 | Inventário | Integrar o equipamento de 18c ao inventário. Registrar coleta, quantidade e remoção. Definir limites antes de ampliar. | Conferir o conjunto inicial uma única vez, inclusive as duas adagas. Coletar, exibir e consumir ou entregar. Testar duplicação e quantidade negativa. |
| 21 | Criatura | Criar uma criatura original com movimento simples e colisão. | Observar repouso, deslocamento e reação à aproximação sem atravessar o chão. |
| 22 | Um amigo na floresta | Encontrar o Brumelo, colher uma fruta e oferecê-la para obter o primeiro pet. | Completar uma partida curta desde o início sem comandos de depuração. Verificar alcance, falta de fruta, gasto único, acompanhamento e conclusão somente após a oferta. |
| 23 | Persistência local | Versionar semente, gerador, posição, nome, aparência editada, classe, itens equipados, inventário, progresso da missão, vínculo do Brumelo e diferenças persistentes. | Reabrir uma partida com visual e classe de nomes distintos. Conferir edições, equipamento atual e quantidades. Impedir nova concessão do conjunto inicial e coleta duplicada. Testar arquivo incompatível sem sobrescrevê-lo. |
| 24 | Povoado | Adicionar pequeno assentamento com caminho, edificação acessível e ponto de interação ligado ao objetivo. | Chegar a pé, entrar, concluir a interação, salvar e voltar. Conferir terreno, acesso e ausência de vegetação bloqueando portas. |

## Validação da 18c

Os 36 pares passaram na prévia de Criacao.tscn. No mundo, foram conferidos Paladino com espada e escudo, Mago visual com arco de Patrulheiro e Silvane manual com duas adagas de Ladino. Nome, edição, classe, encaixes, confirmação repetida e retorno por F2 passaram. [Resultados](../DESEMPENHO.md#18c--criação-com-equipamento).

## Validação da 18c.2

Seis classes aprovadas no laboratório e na exploração. Conferidos recolhimento, mergulho e saída do rio com as mesmas instâncias nos encaixes de origem. [Comandos e controles](../../jogo/PROJETO.md#18c2--equipamentos-em-movimento).

## Validação da 19

Exame de arbusto com E nas duas câmeras da exploração. Alcance inclusivo e parede verificados em grade controlada, inclusive com a câmera acima da barreira. [Medições](../DESEMPENHO.md#19--interação).

## Validação da 20

Conferidos os seis inventários após travessia e reinício de posição. Verificados limite, tentativa de duplicação, consumo por clique, saldo vazio e rejeição de quantidades inválidas. [Controles e comandos](../../jogo/PROJETO.md#20--inventário-e-coleta).

## Validação da 21

Brumelo testado na cena principal da semente 42 e em grade controlada. [Instruções](../../jogo/PROJETO.md#21--brumelo) e [medições](../DESEMPENHO.md#21--brumelo). Etapa 21 aprovada pelo autor.

## Validação da 23

Criar Lia da Serra com Mago editado e classe Ladino, completar a missão, salvar e reabrir na cena principal. Conferir cada mão, itens, recursos, fonte já colhida, posição, missão e pet. Recusar formato e gerador desconhecidos e JSON truncado, preservando os bytes. [Comandos](../../jogo/PROJETO.md#23--salvar-e-continuar).

## Validação da 24

Seguir a estrada a pé até a praça, cruzar as cinco portas nos dois sentidos e conversar com Nara usando E. Salvar dentro da casa azul e reiniciar. Conferir o reconhecimento do pet também com uma cópia da partida da 23. A conversa é opcional e não consome itens. [Execução e comandos](../../jogo/PROJETO.md#24--primeiro-povoado).

## Continuidade após a 24

A [fase D.1](D.1.md) prevê substituir gradualmente os objetos provisórios por modelos voxel originais. A cama e o arbusto da 24 servem de referência para tamanho, interação e compatibilidade. O autor aprovou a etapa 24 e a integração da fase D na main.
