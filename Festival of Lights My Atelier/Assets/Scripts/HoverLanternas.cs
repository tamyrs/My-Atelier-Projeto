using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;

public class HoverLanternas : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler
{
    public GameObject painelOpcoes;

    private bool mouseNoBotao;
    private bool mouseNoPainel;

    public void OnPointerEnter(PointerEventData eventData)
    {
        mouseNoBotao = true;
        painelOpcoes.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        mouseNoBotao = false;
        StartCoroutine(VerificarMouse());
    }

    public void EntrouNoPainel()
    {
        mouseNoPainel = true;
    }

    public void SaiuDoPainel()
    {
        mouseNoPainel = false;
        StartCoroutine(VerificarMouse());
    }

    private IEnumerator VerificarMouse()
    {
        yield return null;

        if (!mouseNoBotao && !mouseNoPainel)
        {
            painelOpcoes.SetActive(false);
        }
    }
}