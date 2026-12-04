using UnityEngine;
using UnityEngine.UI;
using TMPro;
using FestivalOfLights;

public class ControleCartaoPedido : MonoBehaviour
{

    public Image imagemFormato;
    public Image imagemCor;
    public Image imagemEstampa;
    public TMP_Text textoRecompensa;

    [Header("Miniaturas dos formatos")]
    public GameObject iconeRedondo;
    public GameObject iconeCilindrico;
    public GameObject iconeQuadrado;

    [Header("Miniaturas das cores")]
    public GameObject corVermelha;
    public GameObject corAmarela;
    public GameObject corAzul;
    public GameObject corVerde;
    public GameObject corRosa;

    private void Start()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogError("GameManager não encontrado!");
            return;
        }

        GameManager.Instance.onNewOrder += AtualizarCartao;

        if (GameManager.Instance.currentOrder != null)
        {
            AtualizarCartao(GameManager.Instance.currentOrder);
        }
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.onNewOrder -= AtualizarCartao;
        }
    }

    private void AtualizarCartao(LanternOrder pedido)
    {
        textoRecompensa.text = "+" + pedido.rewardCoins + " moedas";

        iconeRedondo.SetActive(pedido.format == LanternFormat.Round);
        iconeCilindrico.SetActive(pedido.format == LanternFormat.Cylinder);
        iconeQuadrado.SetActive(pedido.format == LanternFormat.Square);

        corVermelha.SetActive(pedido.color == LanternColor.Red);
        corAmarela.SetActive(pedido.color == LanternColor.Yellow);
        corAzul.SetActive(pedido.color == LanternColor.Blue);
        corVerde.SetActive(pedido.color == LanternColor.Green);
        corRosa.SetActive(pedido.color == LanternColor.Pink);
        
        // As imagens serão definidas conforme o pedido.
    }
}