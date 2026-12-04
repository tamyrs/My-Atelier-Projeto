using UnityEngine;

public class MenuInicial : MonoBehaviour
{
    public GameObject painelMenu;
    public GameObject painelInstrucoes;
    public GameObject painelAtelie;

    public void Jogar()
{
    painelMenu.SetActive(false);
    painelAtelie.SetActive(true);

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
