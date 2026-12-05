# Festival of Lights: My Atelier

Um jogo 2D acolhedor em que o jogador administra um ateliê de lanternas para o Festival das Luzes.

## Como jogar

1. Abra as instruções no menu ou clique em **Jogar**.
2. Leia o pedido do cliente no ateliê e clique em **Ir para Bancada**.
3. Escolha formato, cor e estampa. Use **Ver Pedido** para consultar o cartão.
4. Clique em **Entregar**. Se o pedido estiver errado, continue para corrigi-lo; se estiver correto, receba moedas e avance.
5. Conclua os 10 pedidos para chegar ao festival. A meta opcional é alcançar 280 moedas.

Acertar um pedido na primeira tentativa rende 5 moedas extras. Se errar, você pode corrigir o pedido e receber sua recompensa normal. Os pedidos aparecem em ordem sorteada, sem repetição.

É possível voltar da bancada ao ateliê sem trocar o pedido. Use **Pausa** ou a tecla **Esc** para abrir o menu; **Menu inicial** pede confirmação antes de reiniciar o progresso. No festival, **Jogar novamente** inicia outra partida.

## Projeto Unity

- Abra a pasta `Festival of Lights My Atelier` com Unity **6000.3.27f2**.
- A cena principal é `Assets/Scenes/SampleScene.unity`. O jogo usa URP 2D e uma interface baseada em Canvas.
- As ferramentas em `Assets/Editor` modificam a cena aberta e oferecem Undo. Elas não devem substituir os ajustes manuais existentes.

### Configuração da cena

As alterações feitas pelos menus abaixo precisam ser aplicadas e salvas na cena antes do jogo estar pronto para teste:

1. Abra `SampleScene`, saia do modo Play e execute **Festival > Configurar HUD**.
2. Execute **Festival > Configurar cartão de pedido** e **Festival > Configurar bancada**.
3. Execute **Festival > Montar festival**; depois, **Festival > Configurar navegação** e **Festival > Configurar acabamento**.
4. Execute **Festival > Redesenhar HUD** e depois **Festival > Configurar áudio**, sempre fora do Play Mode. O menu de áudio pode ser executado novamente para conectar novos botões e arquivos sem duplicar os controles.
5. Execute **Festival > Configurar animação dos botões**, **Festival > Configurar jogabilidade** e **Festival > Reorganizar interface**. Confira as posições e referências no Inspector e salve a cena. Botões criados durante a partida também recebem animação automaticamente.

As ferramentas de montagem do ateliê e do resultado recusam substituir elementos existentes. Se um painel já estiver configurado, preserve-o e ajuste-o diretamente na Unity.

Para ajustar a bancada reorganizada, use **Festival > Ajustar detalhes da interface** e **Festival > Alinhar opções da bancada**, fora do Play Mode. Essas ferramentas reposicionam os elementos existentes; confira o resultado e salve a cena.

A faixa CC0 **Bluebonnet** é usada em loop enquanto `Assets/Audio/Musica/559832__migfus20__cute-music.mp3` não estiver disponível. Ao fornecer a música originalmente solicitada, execute **Festival > Configurar áudio** novamente. Música e efeitos têm controles e volumes separados no painel de configurações, acessível pelo menu inicial ou pela pausa; as preferências são salvas localmente. Veja [CREDITOS.md](CREDITOS.md) para as fontes e licenças.

## Verificação pendente na Unity

Teste menu, instruções, pedidos certos e errados, retorno à bancada e ao ateliê, dez entregas, festival e reinício. Confira HUD, cartão, cores e botões em 1920×1080, 1366×768 e 960×600. A montagem visual, o comportamento da cena e essas resoluções ainda precisam de validação no Editor.

## Integrantes do grupo

- [Raquel Aires](https://github.com/RaquelAires)
- [Tamyres Matos](https://github.com/tamyrs)
- [Matheus Cirqueira](https://github.com/bandeirahx)
