using TMPro;
using UnityEngine;

/// <summary>Mostra o progresso final ao abrir o festival.</summary>
public class ControleFestival : MonoBehaviour
{
    public TextMeshProUGUI textoProgresso;

    private void OnEnable()
    {
        if (GameManager.Instance == null || textoProgresso == null)
        {
            Debug.LogError("[Festival] Configure o GameManager e o texto de progresso do festival.", this);
            return;
        }
        textoProgresso.text = $"{GameManager.Instance.ordersCompleted} pedidos • {GameManager.Instance.coins} moedas\n" +
            (GameManager.Instance.coins >= GameManager.Instance.targetCoins
                ? $"Meta de {GameManager.Instance.targetCoins} moedas alcançada! Parabéns!"
                : "Você iluminou a vila!");
    }
}
