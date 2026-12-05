
using UnityEngine;
using UnityEngine.UI;
using FestivalOfLights;

public class PreviewLanterna : MonoBehaviour
{
    public GameObject imagemRedonda;
    public GameObject imagemCilindrica;
    public GameObject imagemQuadrada;

    public Image estampaRedonda;
    public Image estampaCilindrica;
    public Image estampaQuadrada;

    public void AtualizarFormato(string formato)
    {
        imagemRedonda.SetActive(false);
        imagemCilindrica.SetActive(false);
        imagemQuadrada.SetActive(false);

        if (formato == "Redondo")
        {
            imagemRedonda.SetActive(true);
        }
        else if (formato == "Cilindrico")
        {
            imagemCilindrica.SetActive(true);
        }
        else if (formato == "Quadrado")
        {
            imagemQuadrada.SetActive(true);
        }
    }

    public void AtualizarCor(Color cor)
    {
        imagemRedonda.GetComponent<Image>().color = cor;
        imagemCilindrica.GetComponent<Image>().color = cor;
        imagemQuadrada.GetComponent<Image>().color = cor;
    }

void Start()
{
    if (GameManager.Instance == null)
    {
        Debug.LogError("[Festival] GameManager não encontrado na pré-visualização.", this);
        return;
    }
    GameManager.Instance.onNewOrder += LimparPreview;
    LimparPreview(GameManager.Instance.currentOrder);
}

void OnDestroy()
{
    if (GameManager.Instance != null)
        GameManager.Instance.onNewOrder -= LimparPreview;
}

void LimparPreview(LanternOrder pedido)
{
    imagemRedonda.SetActive(false);
    imagemCilindrica.SetActive(false);
    imagemQuadrada.SetActive(false);
    AtualizarCor(Color.white);
    AtualizarEstampa(null);
}

    public void AtualizarEstampa(Sprite estampa){
        estampaRedonda.sprite = estampa;
        estampaCilindrica.sprite = estampa;
        estampaQuadrada.sprite = estampa;

        estampaRedonda.enabled = estampa != null;
        estampaCilindrica.enabled = estampa != null;
        estampaQuadrada.enabled = estampa != null;
    }
}
