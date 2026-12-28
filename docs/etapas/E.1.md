# E.1 · Fundação do combate

**Planejamento aprovado. Implementação não iniciada.** Validar um corte de espada contra um boneco antes de criar inimigos.

Entrada após [D.4](D.4.md). Consultar [roteiro](../../ROTEIRO-IA.md), [decisões](../DECISOES.md), [arquitetura](../ARQUITETURA.md) e [validação](../DESEMPENHO.md). Seguir os [blocos da fase E](../../ROTEIRO-IA.md#blocos-da-fase-e).

- **Bloco 1 (25a–25f)** · Golpe de espada, mira e boneco de treino. Avaliar o corte no F6 e acertar o boneco em movimento no F5. Parar após 25f.

| Etapa | Trabalho | Aceitação |
|---|---|---|
| **25a** · Ações e locomoção | Separar a evolução da ação em C# da pose de locomoção e da aplicação no avatar. | Simular preparação, janela ativa, recuperação e interrupção com passos de tempo diferentes. Garantir retorno ao repouso e preservar a passada sem ação. Sem golpe jogável. |
| **25b** · Espada no laboratório | Ensaiar um corte simples do Aventureiro no F6. Usar o peito como referência para as mãos flutuantes. | Pausar e avançar quadro a quadro de frente e perfil. Conferir lâmina, punho, ombro e retorno à pose com pernas em movimento. Sem dano. |
| **25c** · Ataque na exploração | Acionar o corte com clique esquerdo no F5, em repouso e em movimento. | Um clique inicia um golpe. Recapturar o cursor, usar menus ou clicar no mapa não ataca. Entrar na água recolhe a arma sem prender a pose. Sem alvo ainda. |
| **25d** · Direção e mobilidade | Separar direção da câmera e deslocamento. Comparar mira livre com assistência leve e redução gradual de velocidade durante o golpe. | Testar avanço, recuo, lateral e diagonal a partir de 4 e 11 blocos/s. Medir avanço durante a ação e conferir retorno ao ritmo do Shift. Calibrar assistência com o alvo da 25e. |
| **25e** · Alvo de treinamento | Colocar um boneco acessível no F5 e comparar a trajetória visível da lâmina com o volume varrido entre quadros. | Testar acerto, erro, limite de alcance, alvo atrás de parede e variação de taxa de quadros. Um registro por alvo por golpe simples. Conferir mira com e sem assistência. Sem vida ou IA. |
| **25f** · Resposta ao impacto | Sinalizar o acerto no boneco e ajustar o instante de contato. | Comparar acerto e erro no F5 e rever o quadro ativo no F6. O sinal só aparece no contato válido. Avaliar o corte antes de ampliar o repertório. Efeitos finais ficam na E.5. |

Usar o mesmo cálculo de pose no laboratório e no mundo. Medir a trajetória desde a empunhadura até a ponta. O raio de interação não cobre o arco da espada. Só ajustar tolerância depois de observar acertos e erros.

Ao encerrar o bloco solicitado, registrar resultado, evidências, limites e pendências no [estado do projeto](../ESTADO-ATUAL.md). Ao concluir 25f, parar antes da [E.2](E.2.md).
