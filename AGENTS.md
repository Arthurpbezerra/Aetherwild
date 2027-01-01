# Cubetuzas — instruções para agentes

- Leia [estado atual](docs/ESTADO-ATUAL.md), [roteiro](ROTEIRO-IA.md), [decisões](docs/DECISOES.md) e a ficha da fase solicitada. Antes de implementar, leia também a arquitetura e o PROJETO.md da pasta do jogo, quando existir.
- Pedidos de análise ou documentação permanecem nesse escopo. Inicie a implementação apenas mediante pedido do usuário. Trabalhe na etapa solicitada e pare após relatar o resultado.
- Use Godot 4 .NET e C#. Mantenha a geração independente das cenas e siga os contratos de [arquitetura](docs/ARQUITETURA.md).
- Preserve o clone veloren/ e a conversa exportada. Consulte o clone apenas para dúvidas pontuais. Produza código e arte originais.
- Por preferência do autor, deixe com ele os testes e medições que puder realizar diretamente. Forneça um roteiro curto conforme o [protocolo](docs/DESEMPENHO.md). Faça a compilação e as verificações técnicas essenciais que ele não puder reproduzir facilmente. Só execute os testes delegados se solicitado. Registre o que ficou pendente.
- Atualize o estado ao encerrar cada etapa, inclusive se bloqueada. Registre mudanças de arquitetura e de compatibilidade nas decisões. Não converta hipóteses de gameplay em requisitos sem orientação do usuário.

- Para novos seres e remodelagens (personagens, NPCs, monstros, chefes, pets e fauna), não use `BoxMesh` na aparência, inclusive em LOD. Use peças voxel detalhadas, preferencialmente `.vox`, com malhas por parte articulada. Caixas de colisão e depuração invisíveis no jogo são permitidas. Consulte a [direção artística](docs/DIRECAO-ARTISTICA.md#seres-voxel). Preserve os modelos existentes até a etapa correspondente.
