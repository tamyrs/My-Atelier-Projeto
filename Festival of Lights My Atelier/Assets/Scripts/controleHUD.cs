using UnityEngine;
using TMPro;
using System.Collections;

public class ControleHUD : MonoBehaviour
{
    public TMP_Text textoMoedas;
    public TMP_Text textoProgressoPedidos;
    public GameObject cartaoPedido;
    private GameManager gerenciador;
    private int saldoAnterior;
    private Vector3 escalaMoedas;
    private Coroutine animacaoMoedas;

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
        cartaoPedido.SetActive(false);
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
    }

    public void AlternarCartao()
    {
        if (cartaoPedido == null)
        {
            Debug.LogError("[Festival] Cartão do pedido não configurado no HUD.", this);
            return;
        }
        cartaoPedido.SetActive(!cartaoPedido.activeSelf);
    }

    private void AoMudarEstado(GameState estado)
    {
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
        textoMoedas.text = moedas + " moedas";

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