using System;
using System.Collections.Generic;
using UnityEngine;
using FestivalOfLights;

/// <summary>
/// GameManager - Base inicial do jogo "Festival of Lights: My Atelier" (baseada no GDD).
///
/// Cozy game / simulação criativa 2D onde o jogador administra um ateliê de lanternas de papel:
/// recebe encomendas, escolhe formato, cor e estampa, e entrega para ganhar moedas.
/// Meta final: 10 pedidos concluídos e 200 moedas acumuladas para o Festival das Luzes.
///
/// Estados do jogo (GDD seção 6):
/// Menu -> Tutorial -> Ateliê -> Personalização -> Validação/Entrega -> Festival Final
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Metas do Festival (GDD seção 3.5 / 7)")]
    [Tooltip("Quantidade de pedidos concluídos necessária para desbloquear o festival.")]
    public int targetOrders = 10;

    [Tooltip("Meta opcional de moedas para uma mensagem especial no festival.")]
    public int targetCoins = 280;

    [Header("Estado atual")]
    public GameState currentState = GameState.Menu;

    public int coins = 0;
    public int ordersCompleted = 0;

    public LanternOrder currentOrder { get; private set; }
    public int currentOrderIndex = -1;

    // Personalização em andamento
    public LanternFormat selectedFormat;
    public LanternColor selectedColor;
    public LanternPattern selectedPattern;
    public bool hasSelectedFormat { get; private set; }
    public bool hasSelectedColor { get; private set; }
    public bool hasSelectedPattern { get; private set; }
    public bool HasCompleteSelection => hasSelectedFormat && hasSelectedColor && hasSelectedPattern;
    public int lastDeliveryBonus { get; private set; }

    // Callbacks para a UI se inscrever (observador simples, sem depender de prefabs ainda)
    public Action<GameState> onStateChanged;
    public Action<int, int> onProgressChanged;   // (moedas, pedidos concluídos)
    public Action<LanternOrder> onNewOrder;
    public Action onSelectionChanged;
    public Action<bool, int> onDeliveryResult;   // (acerto, moedas ganhas)
    public Action onFestivalUnlocked;

    private int orderCursor = 0; // índice no OrderDatabase
    private readonly List<int> ordemPedidos = new List<int>();
    private bool houveErroNoPedido;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        Debug.Log("[Festival of Lights] Ateliê aberto! Bem-vindo ao jogo de lanternas.");
        ResetProgress();
    }

    /// <summary>
    /// Reinicia o progresso (usado no início e para testes).
    /// </summary>
    public void ResetProgress()
    {
        coins = 0;
        ordersCompleted = 0;
        currentOrderIndex = -1;
        currentOrder = null;
        orderCursor = 0;
        ordemPedidos.Clear();
        for (int i = 0; i < OrderDatabase.Orders.Count; i++) ordemPedidos.Add(i);
        for (int i = ordemPedidos.Count - 1; i > 0; i--)
        {
            int sorteado = UnityEngine.Random.Range(0, i + 1);
            int anterior = ordemPedidos[i];
            ordemPedidos[i] = ordemPedidos[sorteado];
            ordemPedidos[sorteado] = anterior;
        }
        houveErroNoPedido = false;
        lastDeliveryBonus = 0;
        hasSelectedFormat = false;
        hasSelectedColor = false;
        hasSelectedPattern = false;
        selectedFormat = LanternFormat.Round;
        selectedColor = LanternColor.Red;
        selectedPattern = LanternPattern.Flowers;
        currentState = GameState.Menu;
        onStateChanged?.Invoke(currentState);
        onProgressChanged?.Invoke(coins, ordersCompleted);
        onSelectionChanged?.Invoke();
        Debug.Log("[Festival of Lights] Progresso reiniciado. Estado: Menu");
    }

    /// <summary>
    /// Inicia uma nova partida a partir do menu (tutorial breve).
    /// </summary>
    public void StartGame()
    {
        currentState = GameState.Tutorial;
        onStateChanged?.Invoke(currentState);
        Debug.Log("[Festival of Lights] Tutorial: atenda uma encomenda passo a passo.");
    }

    /// <summary>
    /// Avança do tutorial para o ateliê com o primeiro pedido.
    /// </summary>
    public void EnterAtelier()
    {
        currentState = GameState.Atelier;
        onStateChanged?.Invoke(currentState);
        GiveNextOrder();
    }

    /// <summary>
    /// Entrega o próximo pedido da lista predefinida (GDD 3.1: um pedido por vez).
    /// </summary>
    public void GiveNextOrder()
    {
        if (orderCursor >= ordemPedidos.Count)
        {
            // Não há mais pedidos na base; em um jogo completo, geraríamos mais.
            Debug.Log("[Festival of Lights] Sem mais pedidos na base de dados.");
            return;
        }

        currentOrderIndex = ordemPedidos[orderCursor];
        currentOrder = OrderDatabase.Orders[currentOrderIndex];
        orderCursor++;
        houveErroNoPedido = false;
        lastDeliveryBonus = 0;

        // Redefine personalização para o padrão ao iniciar um novo pedido
        selectedFormat = LanternFormat.Round;
        selectedColor = LanternColor.Red;
        selectedPattern = LanternPattern.Flowers;
        hasSelectedFormat = false;
        hasSelectedColor = false;
        hasSelectedPattern = false;
        onSelectionChanged?.Invoke();

        currentState = GameState.Atelier;
        onStateChanged?.Invoke(currentState);
        onNewOrder?.Invoke(currentOrder);

        Debug.Log($"[Festival of Lights] Novo pedido: {currentOrder}");
    }

    /// <summary>
    /// Entra na tela de personalização da lanterna (GDD 3.2 / 3.3).
    /// </summary>
    public void EnterCustomization()
    {
        if (currentOrder == null) return;
        currentState = GameState.Customization;
        onStateChanged?.Invoke(currentState);
        Debug.Log("[Festival of Lights] Personalizando lanterna...");
    }

    /// <summary>
    /// Seleciona o formato da lanterna (redondo, cilíndrico ou quadrado).
    /// </summary>
    public void SelectFormat(LanternFormat format)
    {
        selectedFormat = format;
        hasSelectedFormat = true;
        onSelectionChanged?.Invoke();
        Debug.Log($"[Festival of Lights] Formato selecionado: {format}");
    }

    /// <summary>
    /// Seleciona a cor da lanterna (vermelho, amarelo, azul, verde ou rosa).
    /// </summary>
    public void SelectColor(LanternColor color)
    {
        selectedColor = color;
        hasSelectedColor = true;
        onSelectionChanged?.Invoke();
        Debug.Log($"[Festival of Lights] Cor selecionada: {color}");
    }

    /// <summary>
    /// Seleciona a estampa da lanterna (flores, estrelas ou lua).
    /// </summary>
    public void SelectPattern(LanternPattern pattern)
    {
        selectedPattern = pattern;
        hasSelectedPattern = true;
        onSelectionChanged?.Invoke();
        Debug.Log($"[Festival of Lights] Estampa selecionada: {pattern}");
    }

    /// <summary>
    /// Valida e entrega o pedido (GDD 3.4).
    /// Acerto -> encomenda concluída + moedas. Erro -> pode corrigir sem perder moedas.
    /// </summary>
    public void DeliverOrder()
    {
        if (currentOrder == null || !HasCompleteSelection || currentState != GameState.Customization)
        {
            Debug.LogWarning("[Festival of Lights] Escolha formato, cor e estampa na bancada antes de entregar.");
            return;
        }

        bool correct =
            selectedFormat == currentOrder.format &&
            selectedColor == currentOrder.color &&
            selectedPattern == currentOrder.pattern;

        if (correct)
        {
            lastDeliveryBonus = houveErroNoPedido ? 0 : 5;
            int recompensa = currentOrder.rewardCoins + lastDeliveryBonus;
            ordersCompleted++;
            coins += recompensa;
            currentState = GameState.Delivery;
            onStateChanged?.Invoke(currentState);
            onDeliveryResult?.Invoke(true, recompensa);
            onProgressChanged?.Invoke(coins, ordersCompleted);

            Debug.Log($"[Festival of Lights] Pedido correto! +{recompensa} moedas. " +
                      $"Progresso: {ordersCompleted}/{targetOrders} pedidos, {coins}/{targetCoins} moedas.");

            CheckFestivalUnlocked();
        }
        else
        {
            houveErroNoPedido = true;
            lastDeliveryBonus = 0;
            currentState = GameState.Delivery;
            onStateChanged?.Invoke(currentState);
            onDeliveryResult?.Invoke(false, 0);
            Debug.Log("[Festival of Lights] Pedido incorreto. Corrija formato, cor ou estampa e tente novamente.");
        }
    }

    /// <summary>
    /// Volta do resultado da entrega para o ateliê (próximo pedido ou correção).
    /// </summary>
    public void ReturnToAtelier()
    {
        currentState = GameState.Atelier;
        onStateChanged?.Invoke(currentState);

        if (ordersCompleted < targetOrders)
        {
            GiveNextOrder();
        }
    }

    /// <summary>Volta ao ateliê sem trocar o pedido atual.</summary>
    public void ReturnToCurrentOrder()
    {
        if (currentOrder == null || currentState != GameState.Customization)
        {
            Debug.LogWarning("[Festival of Lights] Não é possível voltar ao ateliê sem um pedido em personalização.");
            return;
        }
        currentState = GameState.Atelier;
        onStateChanged?.Invoke(currentState);
    }

    private void CheckFestivalUnlocked()
    {
        if (ordersCompleted >= targetOrders)
        {
            currentState = GameState.FestivalFinal;
            onStateChanged?.Invoke(currentState);
            onFestivalUnlocked?.Invoke();
            Debug.Log("🎉 Festival das Luzes desbloqueado! O ateliê ilumina a vila. 🎉");
        }
    }

    /// <summary>
    /// Exibe o status atual do ateliê no console.
    /// </summary>
    public void ShowStatus()
    {
        Debug.Log("===== Ateliê de Lanternas =====");
        Debug.Log($"Estado: {currentState}");
        Debug.Log($"Pedidos concluídos: {ordersCompleted}/{targetOrders}");
        Debug.Log($"Moedas: {coins}/{targetCoins}");
        if (currentOrder != null)
            Debug.Log($"Pedido atual: {currentOrder}");
        Debug.Log("===============================");
    }
}

/// <summary>
/// Estados possíveis do jogo (GDD seção 6).
/// </summary>
public enum GameState
{
    Menu,
    Tutorial,
    Atelier,
    Customization,
    Delivery,
    FestivalFinal
}
