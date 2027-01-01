# I.2 · Arquitetura

50a–50f · Implementado na fase-i.2. Aprovado com a ampliação das vilas. [Roteiro](../../ROTEIRO-IA.md)

## Escopo

Montar bairros, praça, moradias, taverna, ferraria e mercado com módulos voxel, interiores e móveis na escala do jogador.

## Aceitação

Percorrer ruas, portas e interiores. Verificar colisão, variedade por bioma e continuidade dos telhados e fachadas em LOD.

Aplicar a [direção artística](../DIRECAO-ARTISTICA.md#seres-voxel). Compilar e documentar. Deixar a avaliação visual e as medições com o autor conforme o [protocolo](../DESEMPENHO.md). Aguardar aprovação antes de avançar.

## Entrega

- 50a · A distribuição deriva do porte e da posição na rua. Acampamentos têm duas moradias. Nas cidades as alas residenciais ficam nas extremidades do eixo comercial.
- 50b · Praça pavimentada, fonte lateral, iluminação e acessos transversais. A via principal continua livre.
- 50c · Moradias mobiliadas, com variação de paredes, telhados e piso segundo o bioma. A vila inicial conserva a planta original.
- 50d · Taverna com placa de caneca, mesas, cadeiras, balcão e tonéis.
- 50e · Ferraria com chaminé, forja, bancada e bigorna. Mercado com toldo, vãos abertos, prateleiras e bancas de frutas.
- 50f · TesteProgressao em Godot 4.6.1 sem janela verificou oito recursos importados, distribuição repetível, 24 percursos centrais da rua ao interior, vergas no LOD, cumeeiras e leitura do gerador 5. O editor não pôde salvar preferências globais durante a importação. Compilação sem avisos nem erros. A inspeção das colisões laterais, dos materiais e da transição visual fica com o autor.

Os móveis e mercadorias são cenográficos. Habitantes e serviços continuam nas fases seguintes.

### Ajuste de espaço

Nos novos vilarejos e cidades, a rua central passa de 3 a 7 blocos, com praça ampliada, fonte lateral e postes fora do eixo. Na seed 42 as fachadas opostas ficam separadas por 22 blocos. Entre eixos consecutivos na mesma calçada há 12 blocos em Alta Pedra e 16 em Vale da Lua. Manter áreas menores quando a água ou o relevo limitarem a expansão. Cedro e acampamentos mantêm a escala anterior.
