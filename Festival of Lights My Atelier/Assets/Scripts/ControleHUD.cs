using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections;

public class ControleHUD : MonoBehaviour
{
    public TMP_Text textoMoedas;
    public TMP_Text textoProgressoPedidos;
    public GameObject cartaoPedido;
    public CanvasGroup placaMenu;
    public GameObject fundoClique;
    public GameObject confirmacaoMenu;
    public MenuInicial menuInicial;
    public bool controleDeJanelasExterno;
    private GameManager gerenciador;
    private int saldoAnterior;
    private Vector3 escalaMoedas;
    private Coroutine animacaoMoedas;
    private Coroutine animacaoMenu;
    private bool menuAberto;

    private void OnEnable()
    {
        gerenciador = GameManager.Instance;
        if (gerenciador == null || textoMoedas == null || textoProgressoPedidos == null || cartaoPedido == null)
        {
            Debug.LogError("[Festival] Configure o GameManager, os textos e o cartão do HUD.", this);
            return;
        }

        gerenciador.onProgressChanged += AtualizarHUD;
        gerenciador.onStateChanged += AoMudarEstado;
        escalaMoedas = textoMoedas.transform.localScale;
        saldoAnterior = gerenciador.coins;
        FecharTudo();
        AtualizarHUD(gerenciador.coins, gerenciador.ordersCompleted);
    }

    private void OnDisable()
    {
        if (gerenciador != null)
        {
            gerenciador.onProgressChanged -= AtualizarHUD;
            gerenciador.onStateChanged -= AoMudarEstado;
        }
        if (animacaoMoedas != null)
        {
            StopCoroutine(animacaoMoedas);
            animacaoMoedas = null;
            textoMoedas.transform.localScale = escalaMoedas;
        }
        FecharTudo();
    }

    public void AlternarCartao()
    {
        if (cartaoPedido == null)
        {
            Debug.LogError("[Festival] Cartão do pedido não configurado no HUD.", this);
            return;
        }
        bool abrir = !cartaoPedido.activeSelf;
        FecharTudo();
        cartaoPedido.SetActive(abrir);
        if (fundoClique != null) fundoClique.SetActive(abrir);
        if (ControleAudio.Instance != null)
            ControleAudio.Instance.TocarEfeito(abrir ? ControleAudio.Instance.somAbrirCartao : ControleAudio.Instance.somFecharCartao);
    }

    public void AlternarMenu()
    {
        if (placaMenu == null || fundoClique == null)
        {
            Debug.LogError("[Festival] Menu suspenso não configurado no HUD.", this);
            return;
        }
        if (cartaoPedido != null) cartaoPedido.SetActive(false);
        if (confirmacaoMenu != null) confirmacaoMenu.SetActive(false);
        menuAberto = !menuAberto;
        if (ControleAudio.Instance != null)
            ControleAudio.Instance.TocarEfeito(menuAberto ? ControleAudio.Instance.somAbrirMenu : ControleAudio.Instance.somFecharMenu);
        if (animacaoMenu != null) StopCoroutine(animacaoMenu);
        fundoClique.SetActive(true);
        placaMenu.gameObject.SetActive(true);
        placaMenu.interactable = menuAberto;
        placaMenu.blocksRaycasts = menuAberto;
        animacaoMenu = StartCoroutine(AnimarMenu(menuAberto));
    }

    public void FecharTudo()
    {
        menuAberto = false;
        if (animacaoMenu != null) { StopCoroutine(animacaoMenu); animacaoMenu = null; }
        if (placaMenu != null)
        {
            placaMenu.alpha = 0f;
            placaMenu.gameObject.SetActive(false);
        }
        if (cartaoPedido != null) cartaoPedido.SetActive(false);
        if (confirmacaoMenu != null) confirmacaoMenu.SetActive(false);
        if (fundoClique != null) fundoClique.SetActive(false);
    }

    public void PedirConfirmacaoMenu()
    {
        FecharTudo();
        if (confirmacaoMenu == null || fundoClique == null)
        {
            Debug.LogError("[Festival] Confirmação de retorno não configurada no HUD.", this);
            return;
        }

        fundoClique.SetActive(true);
        confirmacaoMenu.SetActive(true);
    }

    public void FecharPeloUsuario()
    {
        if (menuAberto && (cartaoPedido == null || !cartaoPedido.activeSelf) &&
            (confirmacaoMenu == null || !confirmacaoMenu.activeSelf))
        {
            AlternarMenu();
            return;
        }
        ControleAudio audio = ControleAudio.Instance;
        if (audio != null)
        {
            if (cartaoPedido != null && cartaoPedido.activeSelf) audio.TocarEfeito(audio.somFecharCartao);
        }
        FecharTudo();
    }

    public void ConfirmarMenu()
    {
        if (menuInicial == null)
        {
            Debug.LogError("[Festival] Menu inicial não configurado no HUD.", this);
            return;
        }
        FecharTudo();
        menuInicial.VoltarAoMenu();
    }

    private void Update()
    {
        if (controleDeJanelasExterno) return;
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame &&
            (menuAberto || (cartaoPedido != null && cartaoPedido.activeSelf) ||
             (confirmacaoMenu != null && confirmacaoMenu.activeSelf)))
            FecharPeloUsuario();
    }

    private IEnumerator AnimarMenu(bool abrir)
    {
        float inicial = placaMenu.alpha;
        float destino = abrir ? 1f : 0f;
        float tempo = 0f;
        while (tempo < 0.2f)
        {
            tempo += Time.unscaledDeltaTime;
            float valor = Mathf.Lerp(inicial, destino, Mathf.Clamp01(tempo / 0.2f));
            placaMenu.alpha = valor;
            placaMenu.transform.localScale = Vector3.one * Mathf.Lerp(0.95f, 1f, valor);
            yield return null;
        }
        placaMenu.alpha = destino;
        if (!abrir)
        {
            placaMenu.gameObject.SetActive(false);
            fundoClique.SetActive(false);
        }
        animacaoMenu = null;
    }

    private void AoMudarEstado(GameState estado)
    {
        FecharTudo();
        if (estado == GameState.Menu || estado == GameState.FestivalFinal)
            gameObject.SetActive(false);
    }

    private void AtualizarHUD(int moedas, int pedidos)
    {
        if (moedas > saldoAnterior)
        {
            if (animacaoMoedas != null) StopCoroutine(animacaoMoedas);
            animacaoMoedas = StartCoroutine(AnimarMoedas());
        }
        saldoAnterior = moedas;
        textoMoedas.text = moedas + "/" + gerenciador.targetCoins + " moedas";

        textoProgressoPedidos.text =
            "Pedidos: " + pedidos + "/" + GameManager.Instance.targetOrders;
    }

    private IEnumerator AnimarMoedas()
    {
        float tempo = 0f;
        const float duracao = 0.35f;
        while (tempo < duracao)
        {
            tempo += Time.unscaledDeltaTime;
            float intensidade = Mathf.Sin(Mathf.Clamp01(tempo / duracao) * Mathf.PI);
            textoMoedas.transform.localScale = escalaMoedas * (1f + 0.2f * intensidade);
            yield return null;
        }
        textoMoedas.transform.localScale = escalaMoedas;
        animacaoMoedas = null;
    }
}