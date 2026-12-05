using UnityEngine;

public class MenuInicial : MonoBehaviour
{
    public GameObject painelMenu;
    public GameObject painelInstrucoes;
    public GameObject painelAtelie;
    public GameObject painelHUD;
    public GameObject painelBancada;
    public GameObject painelResultado;
    public GameObject painelFestival;

    public void Jogar()
{
    if (GameManager.Instance == null || painelMenu == null || painelAtelie == null || painelHUD == null)
    {
        Debug.LogError("[Festival] Configure o GameManager e os painéis de menu, ateliê e HUD.", this);
        return;
    }
    painelMenu.SetActive(false);
    painelAtelie.SetActive(true);
    painelHUD.SetActive(true);

    GameManager.Instance.EnterAtelier();
}

    public void AbrirInstrucoes()
    {
        painelInstrucoes.SetActive(true);
    }

    public void VoltarAoMenu()
    {
        PrepararMenu();
    }

    private bool PrepararMenu()
    {
        if (GameManager.Instance == null || painelMenu == null || painelInstrucoes == null ||
            painelAtelie == null || painelHUD == null || painelBancada == null ||
            painelResultado == null || painelFestival == null)
        {
            Debug.LogError("[Festival] Configure todos os painéis no menu inicial.", this);
            return false;
        }
        painelBancada.SetActive(false);
        painelAtelie.SetActive(false);
        painelResultado.SetActive(false);
        painelFestival.SetActive(false);
        painelInstrucoes.SetActive(false);
        painelHUD.SetActive(false);
        painelMenu.SetActive(true);
        GameManager.Instance.ResetProgress();
        return true;
    }

    public void JogarNovamente()
    {
        if (PrepararMenu())
            Jogar();
    }

    public void FecharInstrucoes()
    {
        painelInstrucoes.SetActive(false);
    }

    public void Sair()
    {
        Application.Quit();
    }
}
