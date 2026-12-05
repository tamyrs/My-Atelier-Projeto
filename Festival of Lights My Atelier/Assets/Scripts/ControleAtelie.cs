using System;
using FestivalOfLights;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Exibe o pedido atual do cliente no ateliê.</summary>
public class ControleAtelie : MonoBehaviour
{
    public TextMeshProUGUI textoPedido;
    public Image imagemCliente;
    public Sprite[] expressoesCliente;

    private GameManager gerenciador;

    private void Start()
    {
        gerenciador = GameManager.Instance;
        if (gerenciador == null || textoPedido == null)
        {
            Debug.LogError("[Festival] Configure o GameManager e o texto do pedido no ControleAtelie.", this);
            return;
        }

        gerenciador.onNewOrder += MostrarPedido;
        if (gerenciador.currentOrder != null)
            MostrarPedido(gerenciador.currentOrder);
    }

    private void OnDestroy()
    {
        if (gerenciador != null)
            gerenciador.onNewOrder -= MostrarPedido;
    }

    private void MostrarPedido(LanternOrder pedido)
    {
        textoPedido.text = $"{pedido.customerName} quer:\n" +
            $"{TraduzirFormato(pedido.format)} • {TraduzirCor(pedido.color)} • {TraduzirEstampa(pedido.pattern)}\n" +
            $"+{pedido.rewardCoins} moedas";
        if (imagemCliente != null && expressoesCliente != null && expressoesCliente.Length > 0)
            imagemCliente.sprite = expressoesCliente[gerenciador.currentOrderIndex % expressoesCliente.Length];
    }

    private static string TraduzirFormato(LanternFormat formato)
    {
        switch (formato)
        {
            case LanternFormat.Round: return "Redonda";
            case LanternFormat.Cylinder: return "Cilíndrica";
            case LanternFormat.Square: return "Quadrada";
            default: throw new ArgumentOutOfRangeException(nameof(formato), formato, "Formato de lanterna desconhecido.");
        }
    }

    private static string TraduzirCor(LanternColor cor)
    {
        switch (cor)
        {
            case LanternColor.Red: return "Vermelha";
            case LanternColor.Yellow: return "Amarela";
            case LanternColor.Blue: return "Azul";
            case LanternColor.Green: return "Verde";
            case LanternColor.Pink: return "Rosa";
            default: throw new ArgumentOutOfRangeException(nameof(cor), cor, "Cor de lanterna desconhecida.");
        }
    }

    private static string TraduzirEstampa(LanternPattern estampa)
    {
        switch (estampa)
        {
            case LanternPattern.Flowers: return "Flores";
            case LanternPattern.Stars: return "Estrelas";
            case LanternPattern.Moon: return "Lua";
            default: throw new ArgumentOutOfRangeException(nameof(estampa), estampa, "Estampa de lanterna desconhecida.");
        }
    }
}
