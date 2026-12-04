
using UnityEngine;
using UnityEngine.UI;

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
    }

    void SelecionarFlores()
    {
        padraoSelecionado = "Flores";
        previewLanterna.AtualizarEstampa(estampaFlores);
        AtualizarDestaque();
    }

    void SelecionarEstrelas()
    {
        padraoSelecionado = "Estrelas";
        previewLanterna.AtualizarEstampa(estampaEstrelas);
        AtualizarDestaque();
    }

    void SelecionarLua()
    {
        padraoSelecionado = "Lua";
        previewLanterna.AtualizarEstampa(estampaLua);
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
