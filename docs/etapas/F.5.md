# F.5 · Habilidades das seis classes

**Bloco 5 · Implementado em fase-f.5, aguardando teste visual.** [Roteiro](../../ROTEIRO-IA.md#blocos-da-fase-f) · [Visão do jogo](../VISAO-DO-JOGO.md) · [Validação](../DESEMPENHO.md#fase-f)

Entregar duas habilidades e uma especial por classe, com requisitos de arma e evolução por nível.

## Escopo

- **35a** · Aventureiro · Corte giratório, Investida e Tempestade de lâminas.
- **35b** · Guerreiro · Golpe sísmico, Salto esmagador e Fúria.
- **35c** · Ladino · Ataque veloz, Invisibilidade e Dança das adagas.
- **35d** · Patrulheiro · Disparo múltiplo, Flecha perfurante e Chuva de flechas.
- **35e** · Mago · Bola de fogo, Teleporte e Meteoro.
- **35f** · Paladino · Impacto de escudo, Cura e Barreira sagrada.

## Critérios de aceitação

Validar as 18 habilidades com o equipamento inicial da classe e conferir os bloqueios de equipamento incompatível. Testar colisão em avanços e teleporte, fim dos efeitos temporários, cura limitada ao máximo, ataques em grupo e proteção de aliados. Conferir animações e leitura dos efeitos no porte D.

Por padrão, entregar o bloco inteiro. Se o autor solicitar duas entregas, agrupar 35a–35c e 35d–35f. Manter uma só ficha e 18 habilidades.

Na execução, compilar, atualizar o guia e o estado. Deixar a validação visual e as medições com o autor. Parar antes da F.6.

## Entrega e critérios

As seis classes têm três ações desde o nível 1. Graus automáticos nos níveis 5 e 10. Seguem a classe real mesmo com arma emprestada. Em exploração sem classe, o conjunto do arsenal permite ensaio junto ao boneco ou na arena. A Bola de fogo integra as 18.

O teste isolado verificou catálogo, arma inicial, escudo obrigatório, custos, graus, término de efeitos, teto de cura, colisão com parede e morador, área e cone. O dano só percorre o boneco e Cascardos. [Roteiro do autor](../../jogo/PROJETO.md#f5--habilidades-das-seis-classes) cobre efeitos no porte D, contato real, mira, aliados e retomada do controle. Reservar ícones definitivos, laboratório e balanceamento para F.6.

## Revisão após avaliação do autor

Ajustados deslocamentos, giro aéreo em combo, origem do sismo, sequência de adagas, mira livre, efeitos e contagem dos bônus. Tempestade e Dança acompanham o personagem com áreas e cadências distintas. Sete ondas na Chuva. Avaliação visual pendente. Sem alteração dos valores do Paladino ou implementação de críticos.

Revisão de alcance — Investida varre o trajeto, Teleporte parte de 12 blocos, sismo espera o chão e Salto esmagador no ar usa impulso físico. Adaga e Ataque veloz limitados a um alvo por golpe. Machado e Dança preservam múltiplos alvos.

## Complementos 5.1 a 5.3

- **35g · 5.1** — camada de gestos própria para as habilidades, com mistura a partir da postura em movimento. Armas grandes mantêm a segunda mão no eixo do cabo.
- **35h · 5.2** — 18 gestos, incluindo grito de guerra, recolhimento das adagas, oração, escudo erguido, conjuração com a mão livre e variações de puxada do arco.
- **35i · 5.3** — preparo e soltura acompanham o ritmo. Depois da emissão, os pulsos usam o relógio da simulação. A continuação visual pode ceder a outro comando assim que a janela de controle original termina. Sons de ativação, deslocamento, impacto e aterrissagem seguem os eventos.

[Conferência pelo autor](../../jogo/PROJETO.md#gestos-das-habilidades). F.6 permanece pendente.

## Complementos 5.4 e 5.5

- **35j** — usar o fim da execução anterior e o início da seguinte como poses de referência. Interpolar durante recuperação e preparo quando houver repetição ou um clique reservado. Retornar à guarda quando a sequência terminar. Preservar fila, dano e janelas de contato.
- **35k** — ajustar trajetória para espada de uma mão, espada grande, machado, Battleaxe, adagas e espada com escudo. O laboratório usa a mesma curva dentro da série e volta ao repouso ao final.

Implementados juntos na fase-f.5. [Teste visual do autor](../../jogo/PROJETO.md#continuidade-dos-combos) pendente. F.6 não iniciada.

## F.5 · Blocos 5.6 e 5.7

35l — Espada curta alterna diagonais. Espada grande e Battleaxe alternam varreduras. Adagas alternam estocadas. Machado alterna diagonal descendente e vertical. Com escudo, os arcos são curtos. F6 exibe duas voltas.

35m — Conferir os dois golpes contra boneco e Cascardo em piso plano, de perto e com desvio lateral. Preservar paredes e alvo único da adaga. [Teste visual](../../jogo/PROJETO.md#continuidade-dos-combos) pendente.

Blocos 5 a 5.7 aprovados pelo autor. Esta aprovação encerra as pendências de validação visual acima.
