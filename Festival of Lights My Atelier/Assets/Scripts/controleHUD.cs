using UnityEngine;
using TMPro;

public class ControleHUD : MonoBehaviour
{
    public TMP_Text textoMoedas;
    public TMP_Text textoProgressoPedidos;
    public GameObject cartaoPedido;
    private GameManager gerenciador;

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
        AtualizarHUD(gerenciador.coins, gerenciador.ordersCompleted);
    }

    private void OnDisable()
    {
        if (gerenciador != null)
        {
            gerenciador.onProgressChanged -= AtualizarHUD;
            gerenciador.onStateChanged -= AoMudarEstado;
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
        textoMoedas.text = moedas + " moedas";

        textoProgressoPedidos.text =
            "Pedidos: " + pedidos + "/" + GameManager.Instance.targetOrders;
    }
}