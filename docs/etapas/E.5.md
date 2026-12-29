# E.5 · Sensação de combate e efeitos

**Bloco 6 implementado em fase-e.5, aprovado pelo autor.** [Guia F5 e F6](../../jogo/PROJETO.md#bloco-6) e [verificações](../DESEMPENHO.md#bloco-6). Tornar preparação, impacto e recuperação fáceis de distinguir em movimento.

Entrada após [E.4](E.4.md). Consultar [roteiro](../../ROTEIRO-IA.md), [decisões](../DECISOES.md), [arquitetura](../ARQUITETURA.md) e [validação](../DESEMPENHO.md). Seguir os [blocos da fase E](../../ROTEIRO-IA.md#blocos-da-fase-e).

- **Bloco 6 (29a–29f)** · Impacto, efeitos e som. Comparar o mesmo encontro com e sem efeitos e avaliar a legibilidade. Parar após 29f.

| Etapa | Trabalho | Aceitação |
|---|---|---|
| **29a** · Rastros de armas | Acompanhar a trajetória da arma durante o golpe. | Comparar com o volume de acerto. Encerrar rastros ao interromper ou trocar de pose. |
| **29b** · Partículas de impacto | Distinguir contato com alvo, bloqueio e cenário. | Conferir origem, duração e descarte das partículas. Erros não simulam acertos e efeitos não escondem a preparação inimiga. |
| **29c** · Reação e recuo | Variar a reação corporal conforme o impacto da arma. | Comparar adaga e machado. Testar alvo encostado à parede e em desnível sem penetração ou repetição de dano. |
| **29d** · Pausa de impacto e câmera | Comparar versões com e sem pausa breve e vibração de câmera. | Verificar conforto, legibilidade, temporização e retorno à órbita. Não duplicar entradas ou congelar menus. Manter opção de reduzir os efeitos. |
| **29e** · Vida e números de dano | Mostrar vida e dano com indicação clara do alvo. | Conferir múltiplos alvos, distância, sobreposição e remoção ao sair de cena. Valores coincidem com o dano aplicado. |
| **29f** · Sons e resposta audiovisual | Sincronizar sons de alerta inimigo, ataque, defesa e impacto com a animação. | Distinguir acerto, erro e bloqueio. Conferir volume com golpes simultâneos e ausência de repetição indevida. |

Preferir comparações curtas do mesmo golpe com o efeito ligado e desligado. A faixa de 50 a 80 ms de pausa sugerida no estudo é uma hipótese. Não usar o efeito visual como fonte do dano.

Ao encerrar o bloco solicitado, registrar resultado, evidências, limites e pendências no [estado do projeto](../ESTADO-ATUAL.md). Ao concluir 29f, parar antes da [E.6](E.6.md).

## Entrega 29a–29f

- 29a usa amostras do fio ativo em F5 e a pose do laboratório em F6. 29b distingue faíscas de cenário, defesa e acerto. Só o dano real gera valor.
- 29c varia a reação do boneco e o recuo do Cascardo com o peso da arma. 29d oferece três níveis com L. A pausa próxima e a vibração ficam restritas ao modo completo.
- 29e preserva a vida inteira no HUD e exibe a perda efetiva junto ao alvo. 29f usa efeitos sintetizados no jogo, com vento no golpe vazio, impacto corpo a corpo, disparo, alerta inimigo e defesa. Clique e preparo do jogador são silenciosos.
- Pendentes de avaliação humana a leitura do rastro, resposta corporal, conforto, volume e sincronização. Bloco 7 não iniciado.
