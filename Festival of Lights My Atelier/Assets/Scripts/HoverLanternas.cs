using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections;

public class HoverLanternas : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler
{
    public GameObject painelOpcoes;

    private bool mouseNoBotao;
    private bool mouseNoPainel;
    private bool abertoPorClique;

    private void Start()
    {
        if (painelOpcoes == null)
        {
            Debug.LogError("[Festival] Painel de opções não configurado.", this);
            return;
        }
        painelOpcoes.SetActive(false);
        foreach (Button botao in GetComponentsInChildren<Button>(true))
        {
            if (!botao.transform.IsChildOf(painelOpcoes.transform))
                botao.onClick.AddListener(AlternarPorClique);
        }
    }

    private void AlternarPorClique()
    {
        abertoPorClique = !abertoPorClique;
        painelOpcoes.SetActive(abertoPorClique);
    }

    private void OnDisable()
    {
        abertoPorClique = false;
        mouseNoBotao = false;
        mouseNoPainel = false;
        if (painelOpcoes != null) painelOpcoes.SetActive(false);
    }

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

        if (!abertoPorClique && !mouseNoBotao && !mouseNoPainel)
        {
            painelOpcoes.SetActive(false);
        }
    }
}