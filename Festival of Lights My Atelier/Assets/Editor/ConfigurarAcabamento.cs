#if UNITY_EDITOR
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Acrescenta acabamento sem recriar os painéis existentes.</summary>
public static class ConfigurarAcabamento
{
    [MenuItem("Festival/Configurar acabamento")]
    public static void Configurar()
    {
        Canvas canvas = null;
        foreach (Canvas item in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (item.name == "Canvas") { canvas = item; break; }
        if (canvas == null) { Erro("Não encontrei o Canvas."); return; }
        Transform atelie = canvas.transform.Find("Painel_Atelie");
        Transform bancada = canvas.transform.Find("Painel_Bancada");
        Transform resultado = canvas.transform.Find("Painel_Resultado");
        Transform festival = canvas.transform.Find("Painel_Festival");
        ControleAtelie controle = atelie != null ? atelie.GetComponent<ControleAtelie>() : null;
        Transform cliente = atelie != null ? atelie.Find("Atelie_Gerado/Imagem_Cliente") : null;
        if (bancada == null || resultado == null || festival == null || controle == null ||
            cliente == null || cliente.GetComponent<Image>() == null || festival.childCount == 0)
        {
            Erro("Monte o festival e confira o cliente do ateliê antes de configurar o acabamento.");
            return;
        }
        Sprite pensativo = CarregarMaior("gato_pensativo.png");
        Sprite feliz = CarregarMaior("gato_feliz.png");
        Sprite surpreso = CarregarMaior("gato_surpreso.png");
        Sprite lanterna = CarregarMaior("lanterna_redonda.png");
        if (pensativo == null || feliz == null || surpreso == null || lanterna == null)
        {
            Erro("Faltam sprites de clientes ou da lanterna.");
            return;
        }
        Undo.IncrementCurrentGroup();
        int grupo = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Configurar acabamento");
        if (controle.imagemCliente == null && (controle.expressoesCliente == null || controle.expressoesCliente.Length == 0))
        {
            Undo.RecordObject(controle, "Configurar expressões dos clientes");
            controle.imagemCliente = cliente.GetComponent<Image>();
            controle.expressoesCliente = new[] { pensativo, feliz, surpreso };
            EditorUtility.SetDirty(controle);
        }

        foreach (Transform painel in new[] { atelie, bancada, resultado, festival })
        {
            if (painel.GetComponent<AnimacaoPainel>() != null) continue;
            if (painel.GetComponent<CanvasGroup>() != null)
            {
                Debug.LogWarning("[Festival] Animação ignorada para preservar o CanvasGroup existente: " + painel.name);
                continue;
            }
            Undo.AddComponent<CanvasGroup>(painel.gameObject);
            Undo.AddComponent<AnimacaoPainel>(painel.gameObject);
        }

        if (festival.Find("Lanternas_Festival") == null)
        {
            GameObject grupoLanternas = new GameObject("Lanternas_Festival", typeof(RectTransform));
            Undo.RegisterCreatedObjectUndo(grupoLanternas, "Criar lanternas do festival");
            grupoLanternas.transform.SetParent(festival, false);
            grupoLanternas.transform.SetSiblingIndex(1);
            RectTransform grupoRect = grupoLanternas.GetComponent<RectTransform>();
            grupoRect.anchorMin = Vector2.zero;
            grupoRect.anchorMax = Vector2.one;
            grupoRect.offsetMin = grupoRect.offsetMax = Vector2.zero;
            for (int i = 0; i < 3; i++)
            {
                GameObject objeto = new GameObject("Lanterna_" + (i + 1), typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                Undo.RegisterCreatedObjectUndo(objeto, "Criar lanterna do festival");
                objeto.transform.SetParent(grupoLanternas.transform, false);
                objeto.layer = LayerMask.NameToLayer("UI");
                RectTransform rt = objeto.GetComponent<RectTransform>();
                rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = new Vector2((i - 1) * 650, -370 + i * 120);
                rt.sizeDelta = new Vector2(100, 120);
                Image imagem = objeto.GetComponent<Image>();
                imagem.sprite = lanterna;
                imagem.preserveAspect = true;
                imagem.raycastTarget = false;
                LanternaFlutuante animacao = Undo.AddComponent<LanternaFlutuante>(objeto);
                animacao.velocidade = 30 + i * 10;
            }
        }

        foreach (TextMeshProUGUI texto in canvas.GetComponentsInChildren<TextMeshProUGUI>(true))
        {
            if (!texto.text.Contains("lanternaa")) continue;
            Undo.RecordObject(texto, "Corrigir texto de instruções");
            texto.text = texto.text.Replace("lanternaa", "lanterna");
            EditorUtility.SetDirty(texto);
        }
        EditorSceneManager.MarkSceneDirty(canvas.gameObject.scene);
        Undo.CollapseUndoOperations(grupo);
        Debug.Log("[Festival] Acabamento configurado. Confira o visual e salve a cena.");
    }

    private static Sprite CarregarMaior(string arquivo)
    {
        Sprite maior = null;
        foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath("Assets/Sprites/" + arquivo))
        {
            if (!(asset is Sprite sprite)) continue;
            if (maior == null || sprite.rect.width * sprite.rect.height > maior.rect.width * maior.rect.height)
                maior = sprite;
        }
        return maior;
    }

    private static void Erro(string mensagem)
    {
        Debug.LogError("[Festival] " + mensagem);
        EditorUtility.DisplayDialog("Configurar acabamento", mensagem, "OK");
    }
}
#endif
