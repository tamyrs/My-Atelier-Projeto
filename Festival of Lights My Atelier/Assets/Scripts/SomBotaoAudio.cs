using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Associa um único efeito a cada botão, inclusive aos criados depois.</summary>
public class SomBotaoAudio : MonoBehaviour, IPointerEnterHandler
{
    private Button botao;

    private void Awake()
    {
        botao = GetComponent<Button>();
        botao.onClick.AddListener(Tocar);
    }

    private void OnDestroy()
    {
        if (botao != null) botao.onClick.RemoveListener(Tocar);
    }

    public void OnPointerEnter(PointerEventData evento)
    {
        if (botao != null && botao.IsInteractable() && ControleAudio.Instance != null)
            ControleAudio.Instance.TocarMouse();
    }

    private void Tocar()
    {
        ControleAudio audio = ControleAudio.Instance;
        if (audio == null) return;
        SelecaoLanterna[] formatos = Object.FindObjectsByType<SelecaoLanterna>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (SelecaoLanterna selecao in formatos)
            if (botao == selecao.btnRedondo || botao == selecao.btnCilindrico || botao == selecao.btnQuadrado)
            { audio.TocarEfeito(audio.somFormato); return; }
        SelecaoTinta[] tintas = Object.FindObjectsByType<SelecaoTinta>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (SelecaoTinta selecao in tintas)
            if (botao == selecao.btnVermelho || botao == selecao.btnAmarelo || botao == selecao.btnAzul ||
                botao == selecao.btnVerde || botao == selecao.btnRosa)
            { audio.TocarEfeito(audio.somTinta); return; }
        SelecaoPadrao[] estampas = Object.FindObjectsByType<SelecaoPadrao>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (SelecaoPadrao selecao in estampas)
            if (botao == selecao.btnFlores || botao == selecao.btnEstrelas || botao == selecao.btnLua)
            { audio.TocarEfeito(audio.somEstampa); return; }

        for (int i = 0; i < botao.onClick.GetPersistentEventCount(); i++)
        {
            Object alvo = botao.onClick.GetPersistentTarget(i);
            string metodo = botao.onClick.GetPersistentMethodName(i);
            if ((alvo is ControleEntrega && metodo == nameof(ControleEntrega.Entregar)) ||
                (alvo is ControleInterface && (metodo == nameof(ControleInterface.AbrirPausa) ||
                    metodo == nameof(ControleInterface.AbrirPedido) || metodo == nameof(ControleInterface.FecharJanela))) ||
                (alvo is ControleEntrega && metodo == nameof(ControleEntrega.Continuar) &&
                    GameManager.Instance != null && GameManager.Instance.currentState != GameState.Customization) ||
                (alvo is MenuInicial && (metodo == nameof(MenuInicial.Jogar) || metodo == nameof(MenuInicial.JogarNovamente))) ||
                (alvo is ControleHUD && (metodo == nameof(ControleHUD.AlternarMenu) ||
                    metodo == nameof(ControleHUD.AlternarCartao) || metodo == nameof(ControleHUD.FecharPeloUsuario))))
                return;
        }
        audio.TocarClique();
    }
}
