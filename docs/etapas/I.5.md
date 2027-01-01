# I.5 · Companheiros

53a–53f · Aprovada na fase-i.5. [Roteiro](../../ROTEIRO-IA.md)

## Escopo

- 53a · Brumelo e Luneco, lebre azul de cauda curta e orelhas douradas, sem combate.
- 53b · Preservar a fruta da missão inicial. Após a amizade, atrair o Luneco com uma erva em uma clareira. Só consumir ao oferecer de perto com caminho livre.
- 53c · G alterna os dois companheiros no mundo aberto. Apenas um acompanha o jogador.
- 53d · Vínculo individual de 1 a 5. A cada 100 blocos percorridos pelo pet ativo, reduzir em 0,25 s a espera para reagrupar quando preso, de 2 s até 1 s. Tab mostra a trilha.
- 53e · Luneco segue mais perto e salta ao andar. Reagrupamento exige apoio seco e linha livre. O ativo atravessa portais e retorna após derrota.
- 53f · Persistir os vínculos e o ativo na v17. Manter a posição Pet e a amizade anterior. Visitante selvagem é temporário.

## Aceitação

Preservar o Brumelo existente. Testar troca, obstáculos, travessia de portal, derrota e retomada sem perder o vínculo.

Aplicar a [direção artística](../DIRECAO-ARTISTICA.md#seres-voxel). Compilar e documentar. Deixar a avaliação visual e as medições com o autor conforme o [protocolo](../DESEMPENHO.md). Aguardar aprovação antes de avançar.

## Verificação

Build sem avisos ou erros. TesteProgressao passou na migração v16, consumo único, parede, reagrupamento, níveis independentes e retomada. A cena principal sem renderização com --validar-44 confirmou portal, saída, reentrada e derrota. Aviso de objetos ObjectDB na saída da primeira execução, ausente na repetição com --verbose. Conferir se reaparece. F5 visual e medições com o autor.
