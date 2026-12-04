using UnityEngine;
using UnityEngine.EventSystems;

public class HoverPainelLanternas : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler
{
    public HoverLanternas controlador;

    public void OnPointerEnter(PointerEventData eventData)
    {
        controlador.EntrouNoPainel();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        controlador.SaiuDoPainel();
    }
}