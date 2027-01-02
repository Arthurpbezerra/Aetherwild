# Aetherwild — visão do jogo

A primeira demonstração deve permitir criar uma figura voxel original, caminhar por uma floresta, acompanhar um rio e subir até um ponto de onde se reconhece a paisagem vista no mapa. A escala do personagem, a silhueta das árvores e o curso da água devem ajudar na orientação.

## Marcos

- **Exploração técnica até 17.** Controlar uma figura predefinida e percorrer um recorte contínuo sem emendas ou pausas que prejudiquem o movimento.
- **Demonstração jogável até 24.** Personalizar a figura, cumprir um objetivo curto no mundo e retomar o progresso após reiniciar.

- **Detalhamento do mundo até 24g, aprovado.** Na [fase D.1](etapas/D.1.md), reconhecer uma cama pela estrutura e pelo cobertor e identificar de longe um arbusto com frutas disponíveis. A grade de construção do mundo permanece a mesma.

- **Identidade gráfica até 24o, aprovada.** Na [D.2](etapas/D.2.md), buscar uma fantasia voxel vibrante. Luz quente, sombras frias e água clara devem reforçar a orientação e a leitura dos recursos em movimento. Comparar o resultado em diferentes perfis de qualidade antes de iniciar o combate.

- **Continuidade da paisagem, planejada.** Na [D.3](etapas/D.3.md), reconhecer o destino pela silhueta da vila e seguir a água sem perceber divisões entre regiões. O perfil gráfico controla a apresentação, mantendo os mesmos encontros e recursos.
- **Movimentação, planejada.** Na [D.4](etapas/D.4.md), avaliar se o ritmo visual combina com o deslocamento e a intenção do jogador. Preservar a exploração enquanto se avaliam alternativas de locomoção.
- **Combate, em proposta.** Para E, partir de uma espada, um alvo de treino e um inimigo. Adiar escolhas sobre stamina, mira, esquiva e habilidades até os ensaios correspondentes.

## Personalização híbrida

O jogador pode montar sua figura ou partir de um dos seis visuais editáveis. A escolha de classe define o equipamento inicial. Todas as classes aceitam todas as aparências. A [fase D](etapas/D.md) detalha a criação em 18a, 18b e 18c.

## Primeira missão aprovada

“Um amigo na floresta” combina exploração, coleta e vínculo. A recompensa é um Brumelo que acompanha o jogador. A aventura faz parte de um RPG de ação com progressão, classes, inimigos, cidades, masmorras e companheiros como direção de longo prazo.

## Mundos e cidades

Hoje o jogo gera um continente finito a partir de uma semente inteira. O F5 usa 42 por padrão. As ideias a seguir são planejamento.

- **Criação de mundo.** Sortear uma semente, exibi-la e aceitar um valor manual compartilhável. Combinar semente e versão do gerador para reproduzir a geografia. Separar o mundo inicial das mudanças da partida.
- **Localização.** Reservar um povoado inicial alcançável a pé. Pontuar regiões por área seca, inclinação, acesso à água, rotas e distância entre núcleos. Usar o bioma para ponderar frequência e vocação. Rejeitar áreas inundáveis e inacessíveis. Variar os demais assentamentos com a semente.
- **Urbanismo.** Definir primeiro praça, estrada de chegada e serviços essenciais. Traçar caminhos seguindo o relevo e dividir as frentes das ruas em lotes. Reservar as áreas antes da vegetação. Gerar o plano regional independentemente da ordem de carregamento dos chunks.
- **Construção.** Criar módulos voxel autorais de fundações, cômodos, fachadas, portas, janelas, escadas e telhados. Combinar variantes compatíveis com o lote. Validar pé-direito, piso, entrada voltada à rua e passagem até o balcão ou cama. Aplicar materiais e detalhes próprios da região.
- **Moradores.** Associar a cada NPC uma moradia e, quando aplicável, uma profissão e posto de trabalho. Lojas devem ter balcão acessível e identificação visual. Validar caminhos entre casa, praça e trabalho. Um ferreiro pode ter oficina anexa à casa.
- **Exemplos.** Uma vila ribeirinha pode incluir cais e mercado de pesca. Uma vila de serra pode combinar patamares de pedra, pontes e forja. Começar pequeno na etapa 24 e testar várias sementes antes de expandir.

## Combate durante a exploração

O [plano aprovado da fase E](../ROTEIRO-IA.md#fase-e--combate-em-tempo-real) prevê confrontos em tempo real no próprio mundo. O jogador poderá treinar na vila, reconhecer a preparação de um ataque, sair do alcance ou rolar, contra-atacar e seguir explorando. A primeira derrota permite renascer sem perder itens. Brumelo e moradores ficam protegidos.

A aparência permanece independente da classe. A arma determina o ataque básico. As seis classes começam com equipamentos distintos. Progressão, atributos e habilidades de classe ficam para a fase F. A fase E não inclui PvP.

## Decisões de design pendentes

| Pergunta | Momento para revisar | Consequência |
|---|---|---|
| Haverá multiplayer ou outros alvos além de desktop? | Antes de 0 | Autoridade da simulação, exportação e controles |
| Mundo finito ou geração sem limites? | Antes de 12a | Drenagem global e limites do mapa |
| Será possível construir, minerar ou derrubar árvores? | Antes de 19 | Identidade de estruturas, invalidação e salvamento |
| Quanta assistência de mira e redução de velocidade usar por arma? | 25d, 25e e 30e | Precisão e mobilidade |
| Que interrupções e proteção o rolamento permite? | 27d e 27e | Reação a ataques e recuperação |
| Quais especializações ampliarão as seis classes? | Expansão futura | A fase F já define três habilidades por classe |

Até haver uma definição, o protótipo considera uma sessão local, mapa finito e terreno sem edição pelo jogador. A edição de blocos em testes serve para verificar a malha. Rede, economia simulada, combate completo e construção livre ficam fora da primeira demonstração.

## Primeiro povoado da etapa 24

Um povoado por mundo próximo à clareira. A semente define a implantação, o nome e variações das casas em torno de uma praça de desenho comum. O ponto de encontro é a casa de telhado azul, onde Nara ajuda a descobrir como conquistar o Brumelo. Outras cidades, comércio e rotinas dos habitantes continuam como possibilidades.

## Progressão aprovada para a fase F

Explorar uma região, vencer encontros e concluir missões rende XP. Voltar a uma área conhecida deve permitir perceber o crescimento do personagem. Os inimigos seguem a dificuldade regional e a morte preserva XP.

A classe fornece crescimento automático e o jogador distribui pontos. A arma mantém o ataque básico. Cada classe recebe duas habilidades e uma especial no [catálogo aprovado](etapas/F.5.md). A aparência permanece independente. A corrida consome stamina apenas em combate. Raridade e progressão de equipamento ficam para G.

## Fase G

O jogador explora uma região mais perigosa, conquista uma peça e decide se o benefício compensa trocar o equipamento atual. O nível da peça permanece fixo. Uma arma encontrada cedo pode continuar útil por causa de seus modificadores ou de um efeito exclusivo.

Todas as classes podem equipar todas as categorias. A escolha de arma preserva a classe e a aparência. Um mago com espada usa os golpes da espada e precisa voltar ao cajado para habilidades que o exigem. A afinidade das armaduras com atributos dá ao jogador motivos para experimentar combinações.

Os [seis blocos aprovados](../ROTEIRO-IA.md#blocos-da-fase-g) preparam recompensas para masmorras e chefes da H. A [fase I](../ROTEIRO-IA.md#blocos-da-fase-i) prevê cidades, moradores, comércio e expansão dos pets após o refinamento visual e de dificuldade da H.7.

## Fase H · Ruínas da Floresta

O jogador poderá se orientar pelo mapa de exploração, marcar um destino e descobrir entradas pelo cenário. A silhueta das ruínas antecipa o que existe no interior. O nível da região permite decidir entre entrar agora e voltar com outro equipamento.

A primeira aventura combinará salas artesanais, ligações procedurais, desafios opcionais, cinco tipos de inimigo e o Guardião das Raízes. O Brumelo poderá acompanhar a jornada. Reentrar preservará o progresso e reiniciar permitirá desafiar o chefe de novo.

Possibilidades posteriores incluem Cripta Congelada, Templo Soterrado, Fortaleza Abandonada, Cavernas de Cristal e Santuário Submerso. O [escopo da H](../ROTEIRO-IA.md#blocos-da-fase-h) se concentra nas Ruínas da Floresta.

## Fase J

O [plano da jornada](../ROTEIRO-IA.md#blocos-da-fase-j) liga criação, exploração e retorno. Um jogador poderá compartilhar a seed da sua aventura, levar o mesmo personagem para outro mundo e reencontrar suas descobertas ao voltar. O mapa indicará riscos e contratos ajudarão a escolher o próximo destino. A escolha do companheiro poderá mudar conforme o território e os inimigos.
