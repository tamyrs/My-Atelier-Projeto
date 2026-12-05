using UnityEngine;

public class MenuInicial : MonoBehaviour
{
    public GameObject painelMenu;
    public GameObject painelInstrucoes;
    public GameObject painelAtelie;
    public GameObject painelHUD;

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

    public void FecharInstrucoes()
    {
        painelInstrucoes.SetActive(false);
    }

    public void Sair()
    {
        Application.Quit();
    }
}
