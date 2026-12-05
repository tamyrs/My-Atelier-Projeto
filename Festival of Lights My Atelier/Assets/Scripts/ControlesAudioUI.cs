using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Sincroniza os controles visuais com as preferências de áudio.</summary>
public class ControlesAudioUI : MonoBehaviour
{
    public Slider volumeMusica;
    public Slider volumeEfeitos;
    public TMP_Text textoMusica;
    public TMP_Text textoEfeitos;

    private void LateUpdate()
    {
        ControleAudio audio = ControleAudio.Instance;
        if (audio == null) return;
        volumeMusica.SetValueWithoutNotify(audio.VolumeMusica);
        volumeEfeitos.SetValueWithoutNotify(audio.VolumeEfeitos);
        textoMusica.text = audio.MusicaAtiva ? "Música: ligada" : "Música: desligada";
        textoEfeitos.text = audio.EfeitosAtivos ? "Efeitos: ligados" : "Efeitos: desligados";
    }

    public void AlternarMusica()
    {
        if (ControleAudio.Instance != null)
            ControleAudio.Instance.DefinirMusicaAtiva(!ControleAudio.Instance.MusicaAtiva);
    }

    public void AlternarEfeitos()
    {
        if (ControleAudio.Instance != null)
            ControleAudio.Instance.DefinirEfeitosAtivos(!ControleAudio.Instance.EfeitosAtivos);
    }

    public void AlterarVolumeMusica(float valor)
    {
        if (ControleAudio.Instance != null) ControleAudio.Instance.DefinirVolumeMusica(valor);
    }

    public void AlterarVolumeEfeitos(float valor)
    {
        if (ControleAudio.Instance != null) ControleAudio.Instance.DefinirVolumeEfeitos(valor);
    }
}
