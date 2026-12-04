
using UnityEngine;
using UnityEngine.UI;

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
