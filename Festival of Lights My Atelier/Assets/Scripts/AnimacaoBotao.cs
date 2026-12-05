using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Anima o botão sem alterar seus eventos de clique ou seus sons.</summary>
[RequireComponent(typeof(Button))]
[DisallowMultipleComponent]
public class AnimacaoBotao : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [Min(1f)] public float escalaHover = 1.08f;
    [Min(0f)] public float escalaPressionado = 0.95f;
    [Min(1f)] public float escalaSelecionado = 1.05f;
    [Min(0.01f)] public float duracao = 0.12f;
    public bool pulsar;
    [Range(0f, 0.08f)] public float intensidadePulso = 0.025f;
    [Min(0.1f)] public float periodoPulso = 2f;

    private Button botao;
    private Vector3 escalaOriginal;
    private float escalaAtual = 1f;
    private float tempoPulo;
    private float inicioPulo;
    private bool sobre;
    private bool pressionado;
    private bool ignorarFundo;
    private SelecaoLanterna formatos;
    private SelecaoTinta tintas;
    private SelecaoPadrao estampas;
    private readonly Vector3[] cantos = new Vector3[4];

    private void Awake()
    {
        botao = GetComponent<Button>();
        ignorarFundo = gameObject.name == "Fundo_Clique";
        EncontrarSelecao();
    }

    private void OnEnable()
    {
        escalaOriginal = transform.localScale;
        escalaAtual = 1f;
        sobre = false;
        pressionado = false;
        tempoPulo = 0f;
    }

    private void OnDisable()
    {
        transform.localScale = escalaOriginal;
        escalaAtual = 1f;
        sobre = false;
        pressionado = false;
        tempoPulo = 0f;
    }

    public void OnPointerEnter(PointerEventData evento)
    {
        if (botao.isActiveAndEnabled && botao.IsInteractable()) sobre = true;
    }

    public void OnPointerExit(PointerEventData evento)
    {
        sobre = false;
    }

    public void OnPointerDown(PointerEventData evento)
    {
        if (evento.button == PointerEventData.InputButton.Left && botao.isActiveAndEnabled && botao.IsInteractable())
        {
            pressionado = true;
            tempoPulo = 0f;
        }
    }

    public void OnPointerUp(PointerEventData evento)
    {
        if (evento.button != PointerEventData.InputButton.Left || !pressionado) return;
        pressionado = false;
        if (botao.isActiveAndEnabled && botao.IsInteractable())
        {
            inicioPulo = escalaAtual;
            tempoPulo = Mathf.Max(duracao, 0.01f);
        }
    }

    private void Update()
    {
        if (ignorarFundo || !botao.isActiveAndEnabled || !botao.IsInteractable())
        {
            sobre = false;
            pressionado = false;
            tempoPulo = 0f;
            escalaAtual = 1f;
            transform.localScale = escalaOriginal;
            return;
        }

        float alvo = Selecionado() ? escalaSelecionado : 1f;
        if (pulsar && !sobre && !pressionado)
            alvo = Mathf.Max(alvo, 1f + intensidadePulso * (0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 2f * Mathf.PI / periodoPulso)));
        if (sobre) alvo = Mathf.Max(alvo, escalaHover);
        if (pressionado) alvo = escalaPressionado;
        float limite = LimiteEntreIrmaos();
        alvo = Mathf.Min(alvo, limite);
        if (!pressionado && tempoPulo > 0f)
        {
            tempoPulo = Mathf.Max(0f, tempoPulo - Time.unscaledDeltaTime);
            float progresso = 1f - tempoPulo / Mathf.Max(duracao, 0.01f);
            escalaAtual = Mathf.Min(limite, Mathf.Lerp(inicioPulo, alvo, progresso) + 0.05f * Mathf.Sin(Mathf.PI * progresso));
        }
        else
            escalaAtual = Mathf.MoveTowards(escalaAtual, alvo, Time.unscaledDeltaTime * 0.08f / Mathf.Max(duracao, 0.01f));
        transform.localScale = escalaOriginal * escalaAtual;
    }

    private void EncontrarSelecao()
    {
        foreach (SelecaoLanterna item in Object.FindObjectsByType<SelecaoLanterna>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (botao == item.btnRedondo || botao == item.btnCilindrico || botao == item.btnQuadrado) { formatos = item; break; }
        foreach (SelecaoTinta item in Object.FindObjectsByType<SelecaoTinta>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (botao == item.btnVermelho || botao == item.btnAmarelo || botao == item.btnAzul || botao == item.btnVerde || botao == item.btnRosa) { tintas = item; break; }
        foreach (SelecaoPadrao item in Object.FindObjectsByType<SelecaoPadrao>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (botao == item.btnFlores || botao == item.btnEstrelas || botao == item.btnLua) { estampas = item; break; }
    }

    private bool Selecionado()
    {
        if (formatos != null)
            return (botao == formatos.btnRedondo && formatos.formatoSelecionado == "Redondo") ||
                   (botao == formatos.btnCilindrico && formatos.formatoSelecionado == "Cilindrico") ||
                   (botao == formatos.btnQuadrado && formatos.formatoSelecionado == "Quadrado");
        if (tintas != null)
            return (botao == tintas.btnVermelho && tintas.tintaSelecionada == "Vermelho") ||
                   (botao == tintas.btnAmarelo && tintas.tintaSelecionada == "Amarelo") ||
                   (botao == tintas.btnAzul && tintas.tintaSelecionada == "Azul") ||
                   (botao == tintas.btnVerde && tintas.tintaSelecionada == "Verde") ||
                   (botao == tintas.btnRosa && tintas.tintaSelecionada == "Rosa");
        if (estampas != null)
            return (botao == estampas.btnFlores && estampas.padraoSelecionado == "Flores") ||
                   (botao == estampas.btnEstrelas && estampas.padraoSelecionado == "Estrelas") ||
                   (botao == estampas.btnLua && estampas.padraoSelecionado == "Lua");
        return false;
    }

    // O espaço entre botões irmãos limita a ampliação, sem mudar suas posições.
    private float LimiteEntreIrmaos()
    {
        RectTransform rect = transform as RectTransform;
        if (rect == null || transform.parent == null) return float.PositiveInfinity;
        float limite = float.PositiveInfinity;
        rect.GetWorldCorners(cantos);
        Vector3 centro = transform.position + ((cantos[0] + cantos[2]) * 0.5f - transform.position) / escalaAtual;
        float largura = Mathf.Abs(cantos[2].x - cantos[0].x) / escalaAtual;
        float altura = Mathf.Abs(cantos[2].y - cantos[0].y) / escalaAtual;
        foreach (Transform irmao in transform.parent)
        {
            if (irmao == transform || !irmao.gameObject.activeInHierarchy) continue;
            Button outro = irmao.GetComponent<Button>();
            RectTransform outroRect = irmao as RectTransform;
            if (outro == null || outroRect == null || outro.name == "Fundo_Clique") continue;
            AnimacaoBotao animacao = outro.GetComponent<AnimacaoBotao>();
            float fatorOutro = animacao != null ? animacao.escalaAtual : 1f;
            outroRect.GetWorldCorners(cantos);
            Vector3 centroOutro = irmao.position + ((cantos[0] + cantos[2]) * 0.5f - irmao.position) / fatorOutro;
            float larguraOutro = Mathf.Abs(cantos[2].x - cantos[0].x) / fatorOutro;
            float alturaOutro = Mathf.Abs(cantos[2].y - cantos[0].y) / fatorOutro;
            float maiorEscalaOutro = animacao != null
                ? Mathf.Max(animacao.escalaHover, animacao.escalaSelecionado, 1f + animacao.intensidadePulso) + 0.05f
                : 1f;
            float distanciaX = Mathf.Abs(centro.x - centroOutro.x);
            float distanciaY = Mathf.Abs(centro.y - centroOutro.y);
            float limiteX = largura > 0f && distanciaX >= (largura + larguraOutro) * 0.5f
                ? (2f * distanciaX - larguraOutro * maiorEscalaOutro) / largura : 0f;
            float limiteY = altura > 0f && distanciaY >= (altura + alturaOutro) * 0.5f
                ? (2f * distanciaY - alturaOutro * maiorEscalaOutro) / altura : 0f;
            float separacao = Mathf.Max(limiteX, limiteY);
            if (separacao > 0f) limite = Mathf.Min(limite, Mathf.Max(1f, separacao));
        }
        return limite;
    }

    /// <summary>Define a pulsação inicial dos dois botões principais.</summary>
    public void ConfigurarPadrao()
    {
        pulsar = name == "btnJogar" || name == "btnIrBancada";
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void IniciarMonitor()
    {
        if (Object.FindFirstObjectByType<MonitorAnimacaoBotoes>() != null) return;
        GameObject objeto = new GameObject("MonitorAnimacaoBotoes");
        DontDestroyOnLoad(objeto);
        objeto.AddComponent<MonitorAnimacaoBotoes>();
    }
}

/// <summary>Inclui botões criados durante a partida sem depender do áudio.</summary>
public class MonitorAnimacaoBotoes : MonoBehaviour
{
    private void OnEnable()
    {
        SceneManager.sceneLoaded += AoCarregarCena;
        StartCoroutine(ProcurarBotoes());
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= AoCarregarCena;
    }

    private void AoCarregarCena(Scene cena, LoadSceneMode modo)
    {
        AdicionarAnimacoes();
    }

    private IEnumerator ProcurarBotoes()
    {
        while (true)
        {
            AdicionarAnimacoes();
            yield return new WaitForSecondsRealtime(0.25f);
        }
    }

    private static void AdicionarAnimacoes()
    {
        foreach (Button botao in Object.FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (botao.GetComponent<AnimacaoBotao>() == null)
                botao.gameObject.AddComponent<AnimacaoBotao>().ConfigurarPadrao();
    }
}
