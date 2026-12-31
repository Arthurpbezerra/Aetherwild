# H.1 · Mapa e entradas

**Bloco 1 · 43a–43f implementadas e aprovadas pelo autor.** Branch `fase-h.1`. [Roteiro](../../ROTEIRO-IA.md#blocos-da-fase-h) · [Validação](../DESEMPENHO.md#fase-h)

Descobrir as Ruínas da Floresta pelo mundo e orientar-se pelos dois mapas.

## Escopo

- **43a** · Distribuir entradas por seed, bioma e relevo com identidade estável. Evitar água, povoado, rotas bloqueadas e sobreposição entre sítios.
- **43b** · Construir uma entrada voxel reconhecível, com aproximação segura. Mostrar nome e nível regional recomendado ao descobrir. Reservar a travessia para H.2.
- **43c** · Separar o mapa de aventura do atlas técnico F6. Nos dois modos de aventura, exibir o jogador por seta de direção com pulso, zoom, arraste e recentralização.
- **43d** · Oferecer Completo para teste na partida atual, com todo o terreno e posição real. A consulta não revela o registro de exploração nem descobre entradas.
- **43e** · Abrir Exploração por padrão em M. Revelar a vizinhança do percurso real e mostrar entradas descobertas. Permitir criar, nomear, reposicionar e apagar PINs, com os mesmos marcadores nos dois modos.
- **43f** · Persistir áreas visitadas, entradas descobertas e PINs por partida. Em saves antigos, iniciar na posição atual sem inventar o percurso anterior.

## Critérios de aceitação

Percorrer um trecho, girar e verificar a seta nas duas vistas. Consultar uma região distante no Completo, voltar e conferir a névoa intacta. Criar e mover um PIN, descobrir uma entrada, salvar e recarregar. Remover o PIN e verificar outra partida da mesma seed. No F6 confirmar a continuidade do atlas técnico.

Compilar o bloco, registrar as verificações técnicas e orientar o autor nos testes visuais. Aguardar aprovação antes de publicar ou avançar.

## Entrega

[Guia do mapa](../../jogo/PROJETO.md#h1--mapa-e-entradas) e [verificações técnicas](../DESEMPENHO.md#h1--mapa-e-entradas). Portões fechados nesta entrega. A quantidade de entradas varia com as condições locais. Nenhuma instância foi criada.
