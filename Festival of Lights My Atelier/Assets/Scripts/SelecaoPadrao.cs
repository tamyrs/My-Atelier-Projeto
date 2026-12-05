
using UnityEngine;
using UnityEngine.UI;
using FestivalOfLights;

public class SelecaoPadrao : MonoBehaviour
{
    public Button btnFlores;
    public Button btnEstrelas;
    public Button btnLua;

    public PreviewLanterna previewLanterna;

    public Sprite estampaFlores;
    public Sprite estampaEstrelas;
    public Sprite estampaLua;

    public string padraoSelecionado;

    public Color corNormal = Color.white;
    public Color corSelecionado = Color.yellow;

    void Start()
    {
        btnFlores.onClick.AddListener(SelecionarFlores);
        btnEstrelas.onClick.AddListener(SelecionarEstrelas);
        btnLua.onClick.AddListener(SelecionarLua);
        if (GameManager.Instance == null)
        {
            Debug.LogError("[Festival] GameManager não encontrado na seleção de estampa.", this);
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
        padraoSelecionado = "";
        AtualizarDestaque();
    }

    void SelecionarFlores()
    {
        padraoSelecionado = "Flores";
        previewLanterna.AtualizarEstampa(estampaFlores);
        GameManager.Instance.SelectPattern(LanternPattern.Flowers);
        AtualizarDestaque();
    }

    void SelecionarEstrelas()
    {
        padraoSelecionado = "Estrelas";
        previewLanterna.AtualizarEstampa(estampaEstrelas);
        GameManager.Instance.SelectPattern(LanternPattern.Stars);
        AtualizarDestaque();
    }

    void SelecionarLua()
    {
        padraoSelecionado = "Lua";
        previewLanterna.AtualizarEstampa(estampaLua);
        GameManager.Instance.SelectPattern(LanternPattern.Moon);
        AtualizarDestaque();
    }

    void AtualizarDestaque()
    {
        btnFlores.image.color = corNormal;
        btnEstrelas.image.color = corNormal;
        btnLua.image.color = corNormal;

        if (padraoSelecionado == "Flores")
            btnFlores.image.color = corSelecionado;

        else if (padraoSelecionado == "Estrelas")
            btnEstrelas.image.color = corSelecionado;

        else if (padraoSelecionado == "Lua")
            btnLua.image.color = corSelecionado;
    }
}
