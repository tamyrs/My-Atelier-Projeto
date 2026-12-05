#if UNITY_EDITOR
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>Acrescenta botões de retorno sem substituir objetos existentes.</summary>
public static class ConfigurarNavegacao
{
    [MenuItem("Festival/Configurar navegação")]
    public static void Configurar()
    {
        Canvas canvas = null;
        foreach (Canvas item in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (item.name == "Canvas") { canvas = item; break; }
        if (canvas == null) { Erro("Não encontrei o Canvas."); return; }
        Transform hud = canvas.transform.Find("Painel_HUD_Superior");
        Transform bancada = canvas.transform.Find("Painel_Bancada");
        Transform menu = canvas.transform.Find("Painel_MenuInicial");
        ControleEntrega entrega = Object.FindFirstObjectByType<ControleEntrega>(FindObjectsInactive.Include);
        MenuInicial menuInicial = menu != null ? menu.GetComponent<MenuInicial>() : null;
        if (hud == null || bancada == null || entrega == null || menuInicial == null ||
            menuInicial.painelFestival == null || menuInicial.painelBancada == null)
        {
            Erro("Configure o HUD e monte o festival antes da navegação.");
            return;
        }
        if (hud.Find("btnVoltarMenu") != null || bancada.Find("btnVoltarAtelie") != null)
        {
            Erro("Já existe um botão de retorno. Nada foi alterado para preservar seus ajustes.");
            return;
        }
        Undo.IncrementCurrentGroup();
        int grupo = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Configurar navegação");
        CriarBotao("btnVoltarMenu", hud, "Menu", new Vector2(0, 1), new Vector2(150, -60), menuInicial.VoltarAoMenu);
        CriarBotao("btnVoltarAtelie", bancada, "Voltar ao ateliê", new Vector2(0, 0), new Vector2(180, 90), entrega.VoltarParaAtelie);
        EditorSceneManager.MarkSceneDirty(canvas.gameObject.scene);
        Undo.CollapseUndoOperations(grupo);
        Debug.Log("[Festival] Botões de retorno adicionados. Confira o posicionamento e salve a cena.");
    }

    private static void CriarBotao(string nome, Transform pai, string rotulo, Vector2 ancora, Vector2 posicao, UnityAction acao)
    {
        GameObject objeto = new GameObject(nome, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        Undo.RegisterCreatedObjectUndo(objeto, "Criar " + nome);
        objeto.transform.SetParent(pai, false);
        objeto.layer = LayerMask.NameToLayer("UI");
        RectTransform rt = objeto.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = ancora;
        rt.anchoredPosition = posicao;
        rt.sizeDelta = new Vector2(280, 65);
        Image imagem = objeto.GetComponent<Image>();
        imagem.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        imagem.color = new Color32(214, 120, 90, 255);
        UnityEventTools.AddPersistentListener(objeto.GetComponent<Button>().onClick, acao);
        GameObject textoObjeto = new GameObject("Texto", typeof(RectTransform));
        Undo.RegisterCreatedObjectUndo(textoObjeto, "Criar texto do botão");
        textoObjeto.transform.SetParent(objeto.transform, false);
        TextMeshProUGUI texto = textoObjeto.AddComponent<TextMeshProUGUI>();
        texto.text = rotulo;
        texto.fontSize = 26;
        texto.color = Color.white;
        texto.alignment = TextAlignmentOptions.Center;
        texto.raycastTarget = false;
        RectTransform tr = textoObjeto.GetComponent<RectTransform>();
        tr.anchorMin = Vector2.zero;
        tr.anchorMax = Vector2.one;
        tr.offsetMin = tr.offsetMax = Vector2.zero;
    }

    private static void Erro(string mensagem)
    {
        Debug.LogError("[Festival] " + mensagem);
        EditorUtility.DisplayDialog("Configurar navegação", mensagem, "OK");
    }
}
#endif
