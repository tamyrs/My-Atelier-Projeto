using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;

/// <summary>Reproduz músicas e efeitos quando os arquivos forem atribuídos no Inspector.</summary>
public class ControleAudio : MonoBehaviour
{
    public static ControleAudio Instance { get; private set; }
    public AudioSource musica;
    public AudioSource efeitos;
    public AudioClip musicaMenu;
    public AudioClip musicaAtelie;
    public AudioClip musicaFestival;
    public AudioClip somClique;
    public AudioClip somPassarMouse;
    public AudioClip somAbrirMenu;
    public AudioClip somFecharMenu;
    public AudioClip somAbrirCartao;
    public AudioClip somFecharCartao;
    public AudioClip somFormato;
    public AudioClip somTinta;
    public AudioClip somEstampa;
    public AudioClip somAcerto;
    public AudioClip somErro;
    public AudioClip somMoedas;
    public AudioClip somNovoPedido;
    public AudioClip somFestival;

    private const string VolumeMusicaChave = "Festival.VolumeMusica";
    private const string VolumeEfeitosChave = "Festival.VolumeEfeitos";
    private const string MusicaAtivaChave = "Festival.MusicaAtiva";
    private const string EfeitosAtivosChave = "Festival.EfeitosAtivos";
    private readonly Queue<AudioClip> filaResultados = new Queue<AudioClip>();
    private Coroutine reproducaoResultados;
    private float proximoSomMouse;
    public float VolumeMusica { get; private set; }
    public float VolumeEfeitos { get; private set; }
    public bool MusicaAtiva { get; private set; }
    public bool EfeitosAtivos { get; private set; }

    private GameManager gerenciador;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        VolumeMusica = Mathf.Clamp01(PlayerPrefs.GetFloat(VolumeMusicaChave, 0.35f));
        VolumeEfeitos = Mathf.Clamp01(PlayerPrefs.GetFloat(VolumeEfeitosChave, 0.8f));
        MusicaAtiva = PlayerPrefs.GetInt(MusicaAtivaChave, 1) != 0;
        EfeitosAtivos = PlayerPrefs.GetInt(EfeitosAtivosChave, 1) != 0;
        AplicarVolumes();
    }

    private void Start()
    {
        gerenciador = GameManager.Instance;
        if (gerenciador == null || musica == null || efeitos == null)
        {
            Debug.LogError("[Festival] Configure o GameManager e as fontes de áudio.", this);
            return;
        }
        gerenciador.onDeliveryResult += TocarResultado;
        gerenciador.onNewOrder += TocarNovoPedido;
        gerenciador.onFestivalUnlocked += TocarFestival;
        musica.clip = musicaMenu;
        musica.loop = true;
        if (musica.clip != null && !musica.isPlaying) musica.Play();
        StartCoroutine(PrepararBotoes());
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
        if (gerenciador != null)
        {
            gerenciador.onDeliveryResult -= TocarResultado;
            gerenciador.onNewOrder -= TocarNovoPedido;
            gerenciador.onFestivalUnlocked -= TocarFestival;
        }
    }

    public void TocarClique()
    {
        if (somClique != null && efeitos != null) efeitos.PlayOneShot(somClique);
    }

    public void TocarEfeito(AudioClip clip)
    {
        if (clip != null && efeitos != null) efeitos.PlayOneShot(clip);
    }

    public void TocarMouse()
    {
        if (Time.unscaledTime < proximoSomMouse) return;
        proximoSomMouse = Time.unscaledTime + 0.15f;
        if (somPassarMouse != null && efeitos != null) efeitos.PlayOneShot(somPassarMouse, 0.3f);
    }

    public void TocarErro()
    {
        Enfileirar(somErro);
    }

    private IEnumerator PrepararBotoes()
    {
        while (true)
        {
            foreach (Button botao in Object.FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (botao.GetComponent<SomBotaoAudio>() == null)
                    botao.gameObject.AddComponent<SomBotaoAudio>();
            yield return new WaitForSecondsRealtime(1f);
        }
    }

    private void TocarResultado(bool correto, int moedas)
    {
        Enfileirar(correto ? somAcerto : somErro);
        if (correto) Enfileirar(somMoedas);
    }

    private void TocarNovoPedido(FestivalOfLights.LanternOrder pedido)
    {
        Enfileirar(somNovoPedido);
    }

    private void TocarFestival()
    {
        Enfileirar(somFestival);
    }

    private void Enfileirar(AudioClip clip)
    {
        if (clip == null || efeitos == null) return;
        filaResultados.Enqueue(clip);
        if (reproducaoResultados == null) reproducaoResultados = StartCoroutine(ReproduzirFila());
    }

    private IEnumerator ReproduzirFila()
    {
        while (filaResultados.Count > 0)
        {
            AudioClip clip = filaResultados.Dequeue();
            efeitos.PlayOneShot(clip);
            yield return new WaitForSecondsRealtime(clip.length);
        }
        reproducaoResultados = null;
    }

    public void DefinirVolumeMusica(float valor)
    {
        VolumeMusica = Mathf.Clamp01(valor);
        PlayerPrefs.SetFloat(VolumeMusicaChave, VolumeMusica);
        PlayerPrefs.Save();
        AplicarVolumes();
    }

    public void DefinirVolumeEfeitos(float valor)
    {
        VolumeEfeitos = Mathf.Clamp01(valor);
        PlayerPrefs.SetFloat(VolumeEfeitosChave, VolumeEfeitos);
        PlayerPrefs.Save();
        AplicarVolumes();
    }

    public void DefinirMusicaAtiva(bool ativa)
    {
        MusicaAtiva = ativa;
        PlayerPrefs.SetInt(MusicaAtivaChave, ativa ? 1 : 0);
        PlayerPrefs.Save();
        AplicarVolumes();
    }

    public void DefinirEfeitosAtivos(bool ativos)
    {
        EfeitosAtivos = ativos;
        PlayerPrefs.SetInt(EfeitosAtivosChave, ativos ? 1 : 0);
        PlayerPrefs.Save();
        AplicarVolumes();
    }

    private void AplicarVolumes()
    {
        if (musica != null) musica.volume = MusicaAtiva ? VolumeMusica : 0f;
        if (efeitos != null) efeitos.volume = EfeitosAtivos ? VolumeEfeitos : 0f;
    }
}
