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

    [Header("Miniaturas das estampas")]
    public Sprite estampaFlores;
    public Sprite estampaEstrelas;
    public Sprite estampaLua;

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

        imagemFormato.gameObject.SetActive(true);
        imagemCor.gameObject.SetActive(true);
        iconeRedondo.SetActive(pedido.format == LanternFormat.Round);
        iconeCilindrico.SetActive(pedido.format == LanternFormat.Cylinder);
        iconeQuadrado.SetActive(pedido.format == LanternFormat.Square);

        corVermelha.SetActive(pedido.color == LanternColor.Red);
        corAmarela.SetActive(pedido.color == LanternColor.Yellow);
        corAzul.SetActive(pedido.color == LanternColor.Blue);
        corVerde.SetActive(pedido.color == LanternColor.Green);
        corRosa.SetActive(pedido.color == LanternColor.Pink);
        switch (pedido.pattern)
        {
            case LanternPattern.Flowers: imagemEstampa.sprite = estampaFlores; break;
            case LanternPattern.Stars: imagemEstampa.sprite = estampaEstrelas; break;
            case LanternPattern.Moon: imagemEstampa.sprite = estampaLua; break;
            default:
                Debug.LogError("[Festival] Estampa desconhecida no pedido: " + pedido.pattern, this);
                imagemEstampa.sprite = null;
                break;
        }
        if (imagemEstampa.sprite == null)
            Debug.LogError("[Festival] Sprite da estampa do pedido não configurado.", this);
        imagemEstampa.color = Color.white;
    }
}