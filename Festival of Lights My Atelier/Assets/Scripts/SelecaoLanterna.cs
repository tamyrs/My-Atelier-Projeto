
using UnityEngine;
using UnityEngine.UI;
using FestivalOfLights;

public class SelecaoLanterna : MonoBehaviour
{
    public Button btnRedondo;
    public Button btnCilindrico;
    public Button btnQuadrado;

    public string formatoSelecionado;

    public PreviewLanterna preview;

    public Color corNormal = Color.white;
    public Color corSelecionado = Color.yellow;

    void Start()
    {
        btnRedondo.onClick.AddListener(SelecionarRedondo);
        btnCilindrico.onClick.AddListener(SelecionarCilindrico);
        btnQuadrado.onClick.AddListener(SelecionarQuadrado);
        if (GameManager.Instance == null)
        {
            Debug.LogError("[Festival] GameManager não encontrado na seleção de formato.", this);
            return;
        }
        GameManager.Instance.onNewOrder += LimparSelecao;
        LimparSelecao(GameManager.Instance.currentOrder);
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.onNewOrder -= LimparSelecao;
    }

    void LimparSelecao(LanternOrder pedido)
    {
        formatoSelecionado = "";
        AtualizarDestaque();
    }

    void SelecionarRedondo()
    {
        formatoSelecionado = "Redondo";
        AtualizarDestaque();
        preview.AtualizarFormato("Redondo");
        GameManager.Instance.SelectFormat(LanternFormat.Round);
    }

    void SelecionarCilindrico()
    {
        formatoSelecionado = "Cilindrico";
        AtualizarDestaque();
        preview.AtualizarFormato("Cilindrico");
        GameManager.Instance.SelectFormat(LanternFormat.Cylinder);
    }

    void SelecionarQuadrado()
    {
        formatoSelecionado = "Quadrado";
        AtualizarDestaque();
        preview.AtualizarFormato("Quadrado");
        GameManager.Instance.SelectFormat(LanternFormat.Square);
    }

    void AtualizarDestaque()
    {
        btnRedondo.image.color = corNormal;
        btnCilindrico.image.color = corNormal;
        btnQuadrado.image.color = corNormal;

        if (formatoSelecionado == "Redondo")
            btnRedondo.image.color = corSelecionado;

        else if (formatoSelecionado == "Cilindrico")
            btnCilindrico.image.color = corSelecionado;

        else if (formatoSelecionado == "Quadrado")
            btnQuadrado.image.color = corSelecionado;
    }
}
