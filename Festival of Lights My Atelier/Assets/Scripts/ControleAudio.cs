using UnityEngine;

/// <summary>Reproduz músicas e efeitos quando os arquivos forem atribuídos no Inspector.</summary>
public class ControleAudio : MonoBehaviour
{
    public AudioSource musica;
    public AudioSource efeitos;
    public AudioClip musicaMenu;
    public AudioClip musicaAtelie;
    public AudioClip musicaFestival;
    public AudioClip somClique;
    public AudioClip somAcerto;
    public AudioClip somErro;

    private GameManager gerenciador;

    private void Start()
    {
        gerenciador = GameManager.Instance;
        if (gerenciador == null || musica == null || efeitos == null)
        {
            Debug.LogError("[Festival] Configure o GameManager e as fontes de áudio.", this);
            return;
        }
        gerenciador.onStateChanged += AtualizarMusica;
        gerenciador.onDeliveryResult += TocarResultado;
        AtualizarMusica(gerenciador.currentState);
    }

    private void OnDestroy()
    {
        if (gerenciador != null)
        {
            gerenciador.onStateChanged -= AtualizarMusica;
            gerenciador.onDeliveryResult -= TocarResultado;
        }
    }

    public void TocarClique()
    {
        if (somClique != null && efeitos != null) efeitos.PlayOneShot(somClique);
    }

    private void TocarResultado(bool correto, int moedas)
    {
        AudioClip som = correto ? somAcerto : somErro;
        if (som != null && efeitos != null) efeitos.PlayOneShot(som);
    }

    private void AtualizarMusica(GameState estado)
    {
        AudioClip faixa = estado == GameState.Menu ? musicaMenu :
            estado == GameState.FestivalFinal ? musicaFestival : musicaAtelie;
        if (musica.clip == faixa) return;
        musica.Stop();
        musica.clip = faixa;
        musica.loop = true;
        if (faixa != null) musica.Play();
    }
}
