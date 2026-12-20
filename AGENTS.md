# Cubetuzas — instruções para agentes

- Leia [estado atual](docs/ESTADO-ATUAL.md), [roteiro](ROTEIRO-IA.md), [decisões](docs/DECISOES.md) e a ficha da fase solicitada. Antes de implementar, leia também a arquitetura e o PROJETO.md da pasta do jogo, quando existir.
- Pedidos de análise ou documentação permanecem nesse escopo. Inicie a implementação apenas mediante pedido do usuário. Trabalhe na etapa solicitada e pare após relatar o resultado.
- Use Godot 4 .NET e C#. Mantenha a geração independente das cenas e siga os contratos de [arquitetura](docs/ARQUITETURA.md).
- Preserve o clone veloren/ e a conversa exportada. Consulte o clone apenas para dúvidas pontuais. Produza código e arte originais.
- Para entregas de implementação, execute os testes da etapa e as regressões pertinentes. Abra as capturas e registre medições reais conforme o [protocolo](docs/DESEMPENHO.md). Informe o que não pôde verificar.
- Atualize o estado ao encerrar cada etapa, inclusive se bloqueada. Registre mudanças de arquitetura e de compatibilidade nas decisões. Não converta hipóteses de gameplay em requisitos sem orientação do usuário.
