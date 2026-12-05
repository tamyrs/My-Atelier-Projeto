#if UNITY_EDITOR
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>Conecta o HUD existente sem recriar seus objetos.</summary>
public static class ConfigurarHUD
{
    [MenuItem("Festival/Configurar HUD")]
    public static void Configurar()
    {
        Canvas canvas = null;
        foreach (Canvas item in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (item.name == "Canvas") { canvas = item; break; }
        }
        if (canvas == null) { Erro("Não encontrei o Canvas."); return; }

        Transform hud = canvas.transform.Find("Painel_HUD_Superior");
        Transform resultado = canvas.transform.Find("Painel_Resultado");
        Transform atelie = canvas.transform.Find("Painel_Atelie");
        Transform bancada = canvas.transform.Find("Painel_Bancada");
        Transform menu = canvas.transform.Find("Painel_MenuInicial");
        if (hud == null || resultado == null || atelie == null || bancada == null || menu == null)
        {
            Erro("Faltam painéis no Canvas. Abra a cena principal.");
            return;
        }

        ControleHUD controle = hud.GetComponent<ControleHUD>();
        MenuInicial menuInicial = menu.GetComponent<MenuInicial>();
        Transform cartao = hud.Find("Imagem_CartaoPedido");
        Transform botaoTransform = hud.Find("btnVerPedido");
        Button botao = botaoTransform != null ? botaoTransform.GetComponent<Button>() : null;
        Image imagemHUD = hud.GetComponent<Image>();
        if (controle == null || menuInicial == null || cartao == null || botao == null ||
            imagemHUD == null || controle.textoMoedas == null || controle.textoProgressoPedidos == null)
        {
            Erro("HUD incompleto: confira o controle, os textos, o cartão e o botão Ver Pedido.");
            return;
        }

        Undo.IncrementCurrentGroup();
        int grupo = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Configurar HUD");

        Undo.RecordObject(menuInicial, "Conectar HUD ao menu");
        menuInicial.painelHUD = hud.gameObject;
        EditorUtility.SetDirty(menuInicial);
        Undo.RecordObject(controle, "Conectar cartão ao HUD");
        controle.cartaoPedido = cartao.gameObject;
        EditorUtility.SetDirty(controle);

        // A imagem raiz ocupa a tela toda e esconde ou intercepta a bancada.
        Undo.RecordObject(imagemHUD, "Desativar fundo do HUD");
        imagemHUD.enabled = false;
        foreach (Graphic grafico in hud.GetComponentsInChildren<Graphic>(true))
        {
            if (grafico.transform == botao.transform || grafico.transform.IsChildOf(botao.transform))
                continue;
            Undo.RecordObject(grafico, "Ajustar interação do HUD");
            grafico.raycastTarget = false;
        }

        Undo.RecordObject(botao, "Conectar botão do pedido");
        bool conectado = false;
        for (int i = 0; i < botao.onClick.GetPersistentEventCount(); i++)
            if (botao.onClick.GetPersistentTarget(i) == controle && botao.onClick.GetPersistentMethodName(i) == nameof(ControleHUD.AlternarCartao))
                conectado = true;
        if (!conectado)
            UnityEventTools.AddPersistentListener(botao.onClick, new UnityAction(controle.AlternarCartao));
        EditorUtility.SetDirty(botao);

        Undo.RecordObject(botao.gameObject, "Ativar botão do pedido");
        botao.gameObject.SetActive(true);
        Undo.RecordObject(cartao.gameObject, "Fechar cartão inicialmente");
        cartao.gameObject.SetActive(false);
        Undo.RecordObject(hud.gameObject, "Desativar HUD no menu");
        hud.gameObject.SetActive(false);

        // Resultado fica acima do HUD; o HUD fica acima do ateliê e da bancada.
        Undo.RecordObject(canvas.transform, "Ordenar painéis");
        resultado.SetAsLastSibling();
        hud.SetSiblingIndex(resultado.GetSiblingIndex());

        EditorSceneManager.MarkSceneDirty(canvas.gameObject.scene);
        Undo.CollapseUndoOperations(grupo);
        Debug.Log("[Festival] HUD configurado. Confira o posicionamento do cartão e salve a cena.");
    }

    private static void Erro(string mensagem)
    {
        Debug.LogError("[Festival] " + mensagem);
        EditorUtility.DisplayDialog("Configurar HUD", mensagem, "OK");
    }
}
#endif
