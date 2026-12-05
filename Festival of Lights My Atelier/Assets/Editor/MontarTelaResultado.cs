#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using TMPro;

/// <summary>
/// Ferramenta de editor: monta automaticamente a tela de resultado da entrega.
///
/// Como usar:
///   1. Coloque este arquivo em Assets/Editor/ (crie a pasta "Editor" se não existir).
///   2. Abra a cena SampleScene.
///   3. No menu superior da Unity: Festival > Montar tela de resultado.
///   4. Salve a cena (Ctrl+S).
///
/// O que ela faz:
///   - Cria o Painel_Resultado dentro do Canvas, com moldura, gato,
///     faixa de feedback, texto de moedas e botão Continuar.
///   - Cria o objeto ControleEntrega e preenche todos os campos dele.
///   - Liga o botão Entregar (btnEntregar) -> ControleEntrega.Entregar
///     e o botão Continuar -> ControleEntrega.Continuar.
///
/// Se já houver uma tela de resultado ou controle, preserva a configuração existente.
/// </summary>
public static class MontarTelaResultado
{
    const string PastaSprites = "Assets/Sprites/";

    [MenuItem("Festival/Montar tela de resultado")]
    public static void Montar()
    {
        // ---------- Encontrar objetos existentes ----------
        Canvas canvas = null;
        foreach (var c in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (c.name == "Canvas") { canvas = c; break; }
        }
        if (canvas == null) { Erro("Não encontrei o objeto 'Canvas' na cena. Abra a SampleScene."); return; }

        Transform bancada  = canvas.transform.Find("Painel_Bancada");
        Transform atelie   = canvas.transform.Find("Painel_Atelie");
        Transform festival = canvas.transform.Find("Painel_Festival");
        if (bancada == null) { Erro("Não encontrei Canvas/Painel_Bancada."); return; }
        if (canvas.transform.Find("Painel_Resultado") != null ||
            Object.FindFirstObjectByType<ControleEntrega>(FindObjectsInactive.Include) != null)
        {
            Erro("Já existe uma tela de resultado ou controle de entrega. Nada foi alterado.");
            return;
        }

        // Se o botão Entregar ainda não existe na bancada, cria um.
        Transform btnEntregarT = bancada.Find("btnEntregar");
        if (btnEntregarT == null)
        {
            GameObject goEntregar = CriarImagem("btnEntregar", bancada, CarregarSprite("botao_entregar.png"), Color.white);
            Posicionar(goEntregar, 0, -380, 275, 82);
            goEntregar.GetComponent<Image>().preserveAspect = true;
            goEntregar.AddComponent<Button>();
            btnEntregarT = goEntregar.transform;
        }

        // ---------- Carregar sprites ----------
        Sprite moldura          = CarregarSprite("IMG_3333.PNG", true);
        Sprite gatoFeliz        = CarregarSprite("gato_feliz.png");
        Sprite gatoSurpreso     = CarregarSprite("gato_surpreso.png");
        Sprite feedbackCorreto  = CarregarSprite("feedback_correto.png");
        Sprite feedbackIncorreto= CarregarSprite("feedback_incorreto.png");

        // ---------- Painel escuro de fundo (tela inteira) ----------
        GameObject painel = CriarImagem("Painel_Resultado", canvas.transform, null, new Color(0, 0, 0, 0.6f));
        Esticar(painel.GetComponent<RectTransform>());
        painel.transform.SetAsLastSibling(); // fica na frente de tudo

        // ---------- Moldura ----------
        GameObject goMoldura = CriarImagem("Imagem_Moldura", painel.transform, moldura, Color.white);
        Posicionar(goMoldura, 0, 0, 900, 600);
        goMoldura.GetComponent<Image>().preserveAspect = true;

        // ---------- Gato ----------
        GameObject goGato = CriarImagem("Imagem_Gato", painel.transform, gatoFeliz, Color.white);
        Posicionar(goGato, 0, 140, 230, 230);
        goGato.GetComponent<Image>().preserveAspect = true;

        // ---------- Faixa de feedback ----------
        GameObject goFeedback = CriarImagem("Imagem_Feedback", painel.transform, feedbackCorreto, Color.white);
        Posicionar(goFeedback, 0, -20, 440, 85);
        goFeedback.GetComponent<Image>().preserveAspect = true;

        // ---------- Texto ----------
        GameObject goTexto = new GameObject("Texto_Resultado", typeof(RectTransform));
        goTexto.transform.SetParent(painel.transform, false);
        var texto = goTexto.AddComponent<TextMeshProUGUI>();
        texto.text = "Pedido correto!\n+20 moedas";
        texto.fontSize = 32;
        texto.alignment = TextAlignmentOptions.Center;
        texto.color = new Color32(90, 40, 30, 255);
        texto.raycastTarget = false;
        Posicionar(goTexto, 0, -115, 700, 90);

        // ---------- Botão Continuar ----------
        Sprite uiSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        GameObject goBtn = CriarImagem("btnContinuar", painel.transform, uiSprite, new Color32(214, 120, 90, 255));
        goBtn.GetComponent<Image>().type = Image.Type.Sliced;
        Posicionar(goBtn, 0, -215, 260, 70);
        var btnContinuar = goBtn.AddComponent<Button>();

        GameObject goBtnTxt = new GameObject("Texto", typeof(RectTransform));
        goBtnTxt.transform.SetParent(goBtn.transform, false);
        var btnTxt = goBtnTxt.AddComponent<TextMeshProUGUI>();
        btnTxt.text = "Continuar";
        btnTxt.fontSize = 30;
        btnTxt.alignment = TextAlignmentOptions.Center;
        btnTxt.color = Color.white;
        btnTxt.raycastTarget = false;
        Esticar(goBtnTxt.GetComponent<RectTransform>());

        // ---------- ControleEntrega ----------
        ControleEntrega ce = Object.FindFirstObjectByType<ControleEntrega>(FindObjectsInactive.Include);
        if (ce == null)
        {
            var goCE = new GameObject("ControleEntrega");
            Undo.RegisterCreatedObjectUndo(goCE, "Criar ControleEntrega");
            ce = goCE.AddComponent<ControleEntrega>();
        }
        Undo.RecordObject(ce, "Configurar ControleEntrega");
        ce.painelBancada    = bancada.gameObject;
        ce.painelAtelie     = atelie != null ? atelie.gameObject : null;
        ce.painelResultado  = painel;
        ce.painelFestival   = festival != null ? festival.gameObject : null;
        ce.imagemResultado  = goFeedback.GetComponent<Image>();
        ce.imagemGato       = goGato.GetComponent<Image>();
        ce.textoResultado   = texto;
        ce.spriteCorreto    = feedbackCorreto;
        ce.spriteIncorreto  = feedbackIncorreto;
        ce.gatoFeliz        = gatoFeliz;
        ce.gatoSurpreso     = gatoSurpreso;
        EditorUtility.SetDirty(ce);

        // ---------- Ligar os botões ----------
        var btnEntregar = btnEntregarT.GetComponent<Button>();
        if (btnEntregar != null)
        {
            Undo.RecordObject(btnEntregar, "Ligar Entregar");
            UnityEventTools.AddPersistentListener(btnEntregar.onClick, new UnityAction(ce.Entregar));
            EditorUtility.SetDirty(btnEntregar);
        }
        UnityEventTools.AddPersistentListener(btnContinuar.onClick, new UnityAction(ce.Continuar));

        // O painel começa escondido; ele só aparece depois de clicar em Entregar.
        painel.SetActive(false);

        EditorSceneManager.MarkSceneDirty(canvas.gameObject.scene);
        Selection.activeGameObject = painel;
        Debug.Log("[Festival] Tela de resultado montada e botões ligados! Salve a cena com Ctrl+S.");
    }

    /// <summary>
    /// Cria no Painel_Atelie o botão "Ir para Bancada" (sprite botao_bancada)
    /// e liga ele em ControleEntrega.IrParaBancada.
    /// Rode DEPOIS de "Montar tela de resultado".
    /// </summary>
    [MenuItem("Festival/Criar botão Ir para Bancada")]
    public static void CriarBotaoBancada()
    {
        Canvas canvas = null;
        foreach (var c in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (c.name == "Canvas") { canvas = c; break; }
        }
        if (canvas == null) { Erro("Não encontrei o objeto 'Canvas' na cena. Abra a SampleScene."); return; }

        Transform atelie = canvas.transform.Find("Painel_Atelie");
        if (atelie == null) { Erro("Não encontrei Canvas/Painel_Atelie."); return; }

        ControleEntrega ce = Object.FindFirstObjectByType<ControleEntrega>(FindObjectsInactive.Include);
        if (ce == null) { Erro("Rode primeiro: Festival > Montar tela de resultado."); return; }

        Transform antigo = atelie.Find("btnIrBancada");
        if (antigo != null) { Erro("O botão de bancada já existe. Nada foi alterado."); return; }

        GameObject go = CriarImagem("btnIrBancada", atelie, CarregarSprite("botao_bancada.png"), Color.white);
        Posicionar(go, 0, -380, 320, 95);
        go.GetComponent<Image>().preserveAspect = true;
        var btn = go.AddComponent<Button>();
        UnityEventTools.AddPersistentListener(btn.onClick, new UnityAction(ce.IrParaBancada));

        EditorSceneManager.MarkSceneDirty(canvas.gameObject.scene);
        Selection.activeGameObject = go;
        Debug.Log("[Festival] Botão 'Ir para Bancada' criado no ateliê! Salve a cena com Ctrl+S.");
    }

    // ================= Funções auxiliares =================

    static GameObject CriarImagem(string nome, Transform pai, Sprite sprite, Color cor)
    {
        var go = new GameObject(nome, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        Undo.RegisterCreatedObjectUndo(go, "Criar " + nome);
        go.transform.SetParent(pai, false);
        go.layer = LayerMask.NameToLayer("UI");
        var img = go.GetComponent<Image>();
        img.sprite = sprite;
        img.color = cor;
        return go;
    }

    static void Posicionar(GameObject go, float x, float y, float largura, float altura)
    {
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(x, y);
        rt.sizeDelta = new Vector2(largura, altura);
    }

    static void Esticar(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    static Sprite CarregarSprite(string arquivo, bool maiorSprite = false)
    {
        Sprite maior = null;
        foreach (var obj in AssetDatabase.LoadAllAssetsAtPath(PastaSprites + arquivo))
        {
            if (!(obj is Sprite sprite)) continue;
            if (!maiorSprite) return sprite;
            if (maior == null || sprite.rect.width * sprite.rect.height > maior.rect.width * maior.rect.height)
                maior = sprite;
        }
        if (maior != null) return maior;
        Debug.LogWarning("[Festival] Sprite não encontrado: " + PastaSprites + arquivo);
        return null;
    }

    static void Erro(string msg)
    {
        Debug.LogError("[Festival] " + msg);
        EditorUtility.DisplayDialog("Montar tela de resultado", msg, "OK");
    }
}
#endif
