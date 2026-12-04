# Festival-of-Lights-My-Atelier

Um cozy game / simulação criativa 2D para estudantes e jogadores casuais que gostem de jogos relaxantes.

## Ideia inicial do jogo (GDD)
O jogador administra um pequeno ateliê de lanternas de papel. Ele recebe encomendas, escolhe o formato (redondo, cilíndrico ou quadrado), personaliza com cor (vermelho, amarelo, azul, verde ou rosa) e estampa (flores, estrelas ou lua), e entrega para ganhar moedas. Meta final: concluir 10 pedidos e acumular 200 moedas para que o Festival das Luzes aconteça.

## ✅ O que já foi desenvolvido

### 1. Estrutura inicial do projeto

- Criação da estrutura principal do jogo.

- Organização inicial dos scripts e assets.

- Configuração do Canvas para diferentes resoluções.

- Organização da interface utilizando painéis dentro de uma única cena.

### 2. Menu inicial

Painel `Painel_MenuInicial` desenvolvido.

Elementos:

- Imagem de fundo.

- Banner com o título do jogo.

- Botão Jogar.

- Botão Instruções.

- Botão Sair.

Script `MenuInicial.cs` criado para controlar os botões e a navegação entre os painéis.

### 3. Painel de instruções

Painel `Painel_Instrucoes` desenvolvido.

Apresenta três etapas principais:

1. Ver o pedido.

2. Montar a lanterna.

3. Entregar o pedido.

Possui imagens, textos explicativos e botão para fechar as instruções.

### 4. Painel da bancada

Estrutura de personalização organizada em três seções:

- Formatos das lanternas.

- Estampas.

- Tintas e cores.

Já foram trabalhados:

- Seleção dos formatos redondo, cilíndrico e quadrado.

- Seleção das cores disponíveis.

- Seleção e aplicação das estampas.

- Utilização de máscaras para limitar as estampas ao formato da lanterna.

- Pré-visualização da lanterna.

- Efeito de destaque ao passar o mouse sobre a seção de lanternas, com abertura de uma janela de seleção.

### 5. Sistema de pedidos

Estrutura inicial de pedidos criada em C#.

A classe `LanternOrder` representa uma encomenda e contém:

- Nome do cliente.

- Formato da lanterna.

- Cor.

- Estampa.

- Recompensa em moedas.

Também foi criada a `OrderDatabase`, contendo 10 pedidos previamente definidos.

### 6. GameManager

Script `GameManager.cs` criado com a estrutura principal de gerenciamento do jogo.

Já possui:

- Controle de moedas.

- Contagem de pedidos concluídos.

- Meta de 10 pedidos.

- Meta de 200 moedas.

- Geração dos próximos pedidos.

- Verificação da entrega correta.

- Recompensa por pedidos concluídos.

- Verificação das condições para desbloquear o festival.

- Eventos para comunicar alterações de estado e progresso.

### 7. HUD (interface durante o jogo)

Painel `Painel_HUD_Superior` em desenvolvimento.

Elementos já montados:

- Fundo do HUD.

- Ícone de moeda.

- Contador de moedas.

- Contador de pedidos.

- Cartão visual de encomenda.

Scripts:

- `ControleHUD.cs`: atualiza a quantidade de moedas e pedidos concluídos.

- `ControleCartaoPedido.cs`: atualiza as informações visuais do pedido.

O contador de moedas e o progresso já foram testados. O cartão também já consegue apresentar os ícones de formato e cor do primeiro pedido.

---

## 🚧 O que ainda falta fazer

### 1. Finalizar o cartão de pedidos

- Configurar os ícones das estampas.

- Integrar completamente as informações do pedido ao cartão.

- Testar a atualização visual em diferentes encomendas.

### 2. Finalizar o HUD

- Garantir que o HUD seja ativado automaticamente ao iniciar a partida.

- Verificar a atualização dos contadores durante o jogo.

- Testar a integração com o sistema de pedidos.

### 3. Painel do ateliê

- Finalizar a estrutura visual.

- Configurar a exibição dos clientes.

- Integrar a apresentação dos pedidos.

- Configurar a navegação entre o ateliê e a bancada.

- Integrar a entrega das lanternas.

### 4. Integração da personalização

- Garantir que as escolhas de formato, cor e estampa sejam enviadas corretamente ao `GameManager`.

- Conectar a seleção da lanterna ao sistema de verificação de pedidos.

- Testar entregas corretas e incorretas.

- Implementar o retorno ao ateliê após a entrega.

### 5. Sistema de entrega

- Apresentar o resultado da entrega.

- Informar quando o pedido estiver correto ou incorreto.

- Conceder moedas após entregas corretas.

- Atualizar o progresso dos pedidos.

### 6. Painel do festival

- Desenvolver a interface do festival.

- Configurar seu desbloqueio após atingir as metas de 10 pedidos e 200 moedas.

- Criar a apresentação visual de conclusão do jogo.

### 7. Testes e ajustes finais

- Testar o fluxo completo do jogo.

- Verificar possíveis erros nos scripts.

- Corrigir problemas de integração entre os painéis.

- Ajustar elementos visuais e animações.

- Realizar testes gerais antes da entrega final.


## Integrantes do grupo
- [Raquel Aires](https://github.com/RaquelAires)
- [Tamyres Matos](https://github.com/tamyrs)
- [Matheus Cirqueira](https://github.com/bandeirahx)
