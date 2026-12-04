using UnityEngine;
using TMPro;

public class ControleHUD : MonoBehaviour
{
    public TMP_Text textoMoedas;
    public TMP_Text textoProgressoPedidos;

    private void Start()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogError("GameManager não encontrado!");
            return;
        }

        GameManager.Instance.onProgressChanged += AtualizarHUD;

        AtualizarHUD(
            GameManager.Instance.coins,
            GameManager.Instance.ordersCompleted
        );
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.onProgressChanged -= AtualizarHUD;
        }
    }

    private void AtualizarHUD(int moedas, int pedidos)
    {
        textoMoedas.text = moedas + " moedas";

        textoProgressoPedidos.text =
            "Pedidos: " + pedidos + "/" + GameManager.Instance.targetOrders;
    }
}