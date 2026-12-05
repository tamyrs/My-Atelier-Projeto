# Festival of Lights: My Atelier

Um jogo 2D acolhedor em que o jogador administra um ateliê de lanternas para o Festival das Luzes.

## Como jogar

1. Abra as instruções no menu ou clique em **Jogar**.
2. Leia o pedido do cliente no ateliê e clique em **Ir para Bancada**.
3. Escolha formato, cor e estampa. Use **Ver Pedido** para consultar o cartão.
4. Clique em **Entregar**. Se o pedido estiver errado, continue para corrigi-lo; se estiver correto, receba moedas e avance.
5. Conclua 10 pedidos e acumule pelo menos 200 moedas para chegar ao festival.

É possível voltar da bancada ao ateliê sem trocar o pedido. O botão **Menu** reinicia a partida; no festival, **Jogar novamente** inicia outra.

## Projeto Unity

- Abra a pasta `Festival of Lights My Atelier` com Unity **6000.3.27f2**.
- A cena principal é `Assets/Scenes/SampleScene.unity`. O jogo usa URP 2D e uma interface baseada em Canvas.
- As ferramentas em `Assets/Editor` modificam a cena aberta e oferecem Undo. Elas não devem substituir os ajustes manuais existentes.

### Configuração da cena

As alterações feitas pelos menus abaixo precisam ser aplicadas e salvas na cena antes do jogo estar pronto para teste:

1. Abra `SampleScene`, saia do modo Play e execute **Festival > Configurar HUD**.
2. Execute **Festival > Configurar cartão de pedido** e **Festival > Configurar bancada**.
3. Execute **Festival > Montar festival**; depois, **Festival > Configurar navegação** e **Festival > Configurar acabamento**.
4. Execute **Festival > Configurar áudio** por último, para conectar os botões existentes. No objeto `ControleAudio`, atribua as músicas de menu, ateliê e festival e os efeitos de clique, acerto e erro. Os arquivos de áudio ainda precisam ser fornecidos.
5. Confira as posições e referências no Inspector e salve a cena.

As ferramentas de montagem do ateliê e do resultado recusam substituir elementos existentes. Se um painel já estiver configurado, preserve-o e ajuste-o diretamente na Unity.

## Verificação pendente na Unity

Teste menu, instruções, pedidos certos e errados, retorno à bancada e ao ateliê, dez entregas, festival e reinício. Confira HUD, cartão, cores e botões em 1920×1080, 1366×768 e 960×600. A montagem visual, o comportamento da cena e essas resoluções ainda precisam de validação no Editor.

## Integrantes do grupo

- [Raquel Aires](https://github.com/RaquelAires)
- [Tamyres Matos](https://github.com/tamyrs)
- [Matheus Cirqueira](https://github.com/bandeirahx)
