using System.Collections;
using UnityEngine;

/// <summary>Faz uma entrada suave sem alterar a escala ou a posição do painel.</summary>
[RequireComponent(typeof(CanvasGroup))]
public class AnimacaoPainel : MonoBehaviour
{
    public float duracao = 0.25f;

    private void OnEnable()
    {
        StartCoroutine(Aparecer());
    }

    private IEnumerator Aparecer()
    {
        CanvasGroup grupo = GetComponent<CanvasGroup>();
        float tempo = 0f;
        grupo.alpha = 0f;
        while (tempo < duracao)
        {
            tempo += Time.unscaledDeltaTime;
            grupo.alpha = Mathf.Clamp01(tempo / duracao);
            yield return null;
        }
        grupo.alpha = 1f;
    }
}
