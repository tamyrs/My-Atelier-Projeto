
using UnityEngine;
using UnityEngine.UI;
using FestivalOfLights;

public class SelecaoTinta : MonoBehaviour
{
    public Button btnVermelho;
    public Button btnAmarelo;
    public Button btnAzul;
    public Button btnVerde;
    public Button btnRosa;

    public string tintaSelecionada;

    public PreviewLanterna preview;

    public Color corNormal = Color.white;
    public Color corSelecionado = Color.yellow;

    void Start()
    {
        btnVermelho.onClick.AddListener(SelecionarVermelho);
        btnAmarelo.onClick.AddListener(SelecionarAmarelo);
        btnAzul.onClick.AddListener(SelecionarAzul);
        btnVerde.onClick.AddListener(SelecionarVerde);
        btnRosa.onClick.AddListener(SelecionarRosa);
        if (GameManager.Instance == null)
        {
            Debug.LogError("[Festival] GameManager não encontrado na seleção de tinta.", this);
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
        tintaSelecionada = "";
        AtualizarDestaque();
    }

    
void SelecionarVermelho()
{
    tintaSelecionada = "Vermelho";
    AtualizarDestaque();
    preview.AtualizarCor(Color.red);
    GameManager.Instance.SelectColor(LanternColor.Red);
}

void SelecionarAmarelo()
{
    tintaSelecionada = "Amarelo";
    AtualizarDestaque();
    preview.AtualizarCor(Color.yellow);
    GameManager.Instance.SelectColor(LanternColor.Yellow);
}

void SelecionarAzul()
{
    tintaSelecionada = "Azul";
    AtualizarDestaque();
    preview.AtualizarCor(Color.blue);
    GameManager.Instance.SelectColor(LanternColor.Blue);
}

void SelecionarVerde()
{
    tintaSelecionada = "Verde";
    AtualizarDestaque();
    preview.AtualizarCor(Color.green);
    GameManager.Instance.SelectColor(LanternColor.Green);
}

void SelecionarRosa()
{
    tintaSelecionada = "Rosa";
    AtualizarDestaque();
    preview.AtualizarCor(new Color(1f, 0.4f, 0.7f));
    GameManager.Instance.SelectColor(LanternColor.Pink);
}


    void AtualizarDestaque()
    {
        btnVermelho.image.color = corNormal;
        btnAmarelo.image.color = corNormal;
        btnAzul.image.color = corNormal;
        btnVerde.image.color = corNormal;
        btnRosa.image.color = corNormal;

        if (tintaSelecionada == "Vermelho")
            btnVermelho.image.color = corSelecionado;

        else if (tintaSelecionada == "Amarelo")
            btnAmarelo.image.color = corSelecionado;

        else if (tintaSelecionada == "Azul")
            btnAzul.image.color = corSelecionado;

        else if (tintaSelecionada == "Verde")
            btnVerde.image.color = corSelecionado;

        else if (tintaSelecionada == "Rosa")
            btnRosa.image.color = corSelecionado;
    }
}
