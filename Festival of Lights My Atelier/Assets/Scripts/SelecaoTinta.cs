
using UnityEngine;
using UnityEngine.UI;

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
    }

    
void SelecionarVermelho()
{
    tintaSelecionada = "Vermelho";
    AtualizarDestaque();
    preview.AtualizarCor(Color.red);
}

void SelecionarAmarelo()
{
    tintaSelecionada = "Amarelo";
    AtualizarDestaque();
    preview.AtualizarCor(Color.yellow);
}

void SelecionarAzul()
{
    tintaSelecionada = "Azul";
    AtualizarDestaque();
    preview.AtualizarCor(Color.blue);
}

void SelecionarVerde()
{
    tintaSelecionada = "Verde";
    AtualizarDestaque();
    preview.AtualizarCor(Color.green);
}

void SelecionarRosa()
{
    tintaSelecionada = "Rosa";
    AtualizarDestaque();
    preview.AtualizarCor(new Color(1f, 0.4f, 0.7f));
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
