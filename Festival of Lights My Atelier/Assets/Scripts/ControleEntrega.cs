using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

/// <summary>
/// Sistema de entrega (itens 4 e 5 do README).
///
/// Fluxo:
///   Bancada -> botão Entregar -> GameManager.DeliverOrder()
///   -> painel de resultado (correto / incorreto)
///   -> botão Continuar:
///        correto   -> volta ao ateliê com o próximo pedido (ou abre o festival)
///        incorreto -> volta à bancada para corrigir, sem perder o pedido
///
/// Como usar na cena:
///   1. Crie um GameObject vazio "ControleEntrega" e adicione este script.
///   2. Arraste os painéis e elementos para os campos no Inspector.
///   3. No botão Entregar (bancada): OnClick -> ControleEntrega.Entregar
///   4. No botão Continuar (painel de resultado): OnClick -> ControleEntrega.Continuar
/// </summary>
public class ControleEntrega : MonoBehaviour
{
    [Header("Painéis")]
    public GameObject painelBancada;
    public GameObject painelAtelie;
    public GameObject painelResultado;
    public GameObject painelFestival;

    [Header("Elementos do resultado")]
    public Image imagemResultado;      // mostra feedback_correto / feedback_incorreto
    public Image imagemGato;           // opcional: gato_feliz / gato_surpreso
    public TMP_Text textoResultado;
    public TMP_Text avisoMoedas;
    public Button botaoEntregar;
    public TMP_Text textoFaltando;
    private Coroutine animacaoAviso;

    [Header("Sprites")]
    public Sprite spriteCorreto;       // feedback_correto.png
    public Sprite spriteIncorreto;     // feedback_incorreto.png
    public Sprite gatoFeliz;           // gato_feliz.png
    public Sprite gatoSurpreso;        // gato_surpreso.png

    private bool ultimaEntregaCorreta;

    private void Start()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogError("GameManager não encontrado!");
            return;
        }

        GameManager.Instance.onDeliveryResult += MostrarResultado;
        GameManager.Instance.onSelectionChanged += AtualizarBotaoEntrega;
        AtualizarBotaoEntrega();

        if (painelResultado != null) painelResultado.SetActive(false);
        if (painelFestival != null) painelFestival.SetActive(false);
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.onDeliveryResult -= MostrarResultado;
            GameManager.Instance.onSelectionChanged -= AtualizarBotaoEntrega;
        }
    }

    // Ligado ao botão "Ir para Bancada" do ateliê
    public void IrParaBancada()
    {
        painelAtelie.SetActive(false);
        painelBancada.SetActive(true);
        GameManager.Instance.EnterCustomization();
    }

    public void VoltarParaAtelie()
    {
        if (GameManager.Instance == null || GameManager.Instance.currentOrder == null ||
            GameManager.Instance.currentState != GameState.Customization)
        {
            Debug.LogError("[Festival] Não há pedido em personalização para retornar ao ateliê.", this);
            return;
        }
        painelBancada.SetActive(false);
        painelAtelie.SetActive(true);
        GameManager.Instance.ReturnToCurrentOrder();
    }

    // Ligado ao botão "Entregar" da bancada
    public void Entregar()
    {
        if (GameManager.Instance == null || GameManager.Instance.currentOrder == null)
        {
            Debug.LogError("[Festival] Não há pedido disponível para entregar.", this);
            return;
        }
        ControleHUD hud = Object.FindFirstObjectByType<ControleHUD>();
        if (hud != null) hud.FecharTudo();
        if (!GameManager.Instance.HasCompleteSelection)
        {
            if (ControleAudio.Instance != null) ControleAudio.Instance.TocarErro();
            ultimaEntregaCorreta = false;
            painelResultado.SetActive(true);
            if (imagemResultado != null) imagemResultado.sprite = spriteIncorreto;
            if (imagemGato != null) imagemGato.sprite = gatoSurpreso;
            textoResultado.text = "Escolha o formato, a cor e a estampa antes de entregar.";
            return;
        }
        GameManager.Instance.DeliverOrder();
    }

    private void MostrarResultado(bool correto, int moedasGanhas)
    {
        ultimaEntregaCorreta = correto;
        painelResultado.SetActive(true);

        if (correto)
        {
            if (imagemResultado != null) imagemResultado.sprite = spriteCorreto;
            if (imagemGato != null) imagemGato.sprite = gatoFeliz;
            textoResultado.text = "Pedido correto!\n+" + moedasGanhas + " moedas";
            if (GameManager.Instance.lastDeliveryBonus > 0)
                textoResultado.text += " (inclui +5 por acertar de primeira)";
            if (avisoMoedas != null)
            {
                if (animacaoAviso != null) StopCoroutine(animacaoAviso);
                animacaoAviso = StartCoroutine(MostrarAvisoMoedas(moedasGanhas));
            }
        }

        else
        {
            if (imagemResultado != null) imagemResultado.sprite = spriteIncorreto;
            if (imagemGato != null) imagemGato.sprite = gatoSurpreso;
            var pedido = GameManager.Instance.currentOrder;
            var divergencias = new System.Collections.Generic.List<string>();
            if (GameManager.Instance.selectedFormat != pedido.format) divergencias.Add("formato");
            if (GameManager.Instance.selectedColor != pedido.color) divergencias.Add("cor");
            if (GameManager.Instance.selectedPattern != pedido.pattern) divergencias.Add("estampa");
            textoResultado.text = "Ops! Não confere:\n" + string.Join(", ", divergencias) + ".";
        }
    }

    private void AtualizarBotaoEntrega()
    {
        if (botaoEntregar == null || textoFaltando == null)
        {
            Debug.LogError("[Festival] Configure o botão Entregar e a indicação das escolhas faltantes.", this);
            return;
        }
        GameManager gerenciador = GameManager.Instance;
        botaoEntregar.interactable = gerenciador.currentOrder != null && gerenciador.HasCompleteSelection;
        var faltando = new System.Collections.Generic.List<string>();
        if (!gerenciador.hasSelectedFormat) faltando.Add("formato");
        if (!gerenciador.hasSelectedColor) faltando.Add("cor");
        if (!gerenciador.hasSelectedPattern) faltando.Add("estampa");
        textoFaltando.text = faltando.Count == 0 ? "" : "Falta escolher: " + string.Join(", ", faltando);
    }

    private IEnumerator MostrarAvisoMoedas(int moedas)
    {
        avisoMoedas.text = "+" + moedas + " moedas";
        avisoMoedas.gameObject.SetActive(true);
        yield return new WaitForSecondsRealtime(2f);
        avisoMoedas.gameObject.SetActive(false);
        animacaoAviso = null;
    }

    // Ligado ao botão "Continuar" do painel de resultado
    public void Continuar()
    {
        painelResultado.SetActive(false);

        if (!ultimaEntregaCorreta)
        {
            // Volta para a bancada para corrigir o mesmo pedido.
            // (Não chamamos ReturnToAtelier aqui, porque ele pularia para o próximo pedido.)
            GameManager.Instance.EnterCustomization();
            return;
        }

        if (GameManager.Instance.currentState == GameState.FestivalFinal)
        {
            painelBancada.SetActive(false);
            painelAtelie.SetActive(false);
            painelFestival.SetActive(true);
            return;
        }

        painelBancada.SetActive(false);
        painelAtelie.SetActive(true);
        GameManager.Instance.ReturnToAtelier(); // carrega o próximo pedido
    }
}
