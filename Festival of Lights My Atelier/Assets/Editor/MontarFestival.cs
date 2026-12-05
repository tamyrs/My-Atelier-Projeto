#if UNITY_EDITOR
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>Cria o festival sem remover ou substituir conteúdo existente.</summary>
public static class MontarFestival
{
    [MenuItem("Festival/Montar festival")]
    public static void Montar()
    {
        Canvas canvas = null;
        foreach (Canvas item in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (item.name == "Canvas") { canvas = item; break; }
        if (canvas == null) { Erro("Não encontrei o Canvas."); return; }
        Transform festival = canvas.transform.Find("Painel_Festival");
        Transform menu = canvas.transform.Find("Painel_MenuInicial");
        Transform instrucoes = canvas.transform.Find("Painel_Instrucoes");
        Transform atelie = canvas.transform.Find("Painel_Atelie");
        Transform bancada = canvas.transform.Find("Painel_Bancada");
        Transform resultado = canvas.transform.Find("Painel_Resultado");
        Transform hud = canvas.transform.Find("Painel_HUD_Superior");
        if (festival == null || menu == null || instrucoes == null || atelie == null ||
            bancada == null || resultado == null || hud == null)
        {
            Erro("Faltam painéis no Canvas.");
            return;
        }
        MenuInicial menuInicial = menu.GetComponent<MenuInicial>();
        if (menuInicial == null) { Erro("Não encontrei o MenuInicial."); return; }
        if (festival.childCount != 0 || festival.GetComponent<ControleFestival>() != null)
        {
            Erro("O Painel_Festival já possui conteúdo. Nada foi alterado para preservar seus ajustes.");
            return;
        }

        Sprite fundo = null;
        foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath("Assets/Sprites/cenario_festival.png"))
        {
            if (!(asset is Sprite sprite)) continue;
            if (fundo == null || sprite.rect.width * sprite.rect.height > fundo.rect.width * fundo.rect.height)
                fundo = sprite;
        }
        if (fundo == null) { Erro("Não encontrei o sprite cenario_festival.png."); return; }

        Undo.IncrementCurrentGroup();
        int grupo = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Montar festival");

        Undo.RecordObject(menuInicial, "Conectar painéis ao menu");
        menuInicial.painelMenu = menu.gameObject;
        menuInicial.painelInstrucoes = instrucoes.gameObject;
        menuInicial.painelAtelie = atelie.gameObject;
        menuInicial.painelBancada = bancada.gameObject;
        menuInicial.painelResultado = resultado.gameObject;
        menuInicial.painelFestival = festival.gameObject;
        menuInicial.painelHUD = hud.gameObject;
        EditorUtility.SetDirty(menuInicial);

        GameObject imagem = CriarImagem("Imagem_FundoFestival", festival, fundo, Color.white);
        RectTransform fundoRect = imagem.GetComponent<RectTransform>();
        fundoRect.anchorMin = Vector2.zero;
        fundoRect.anchorMax = Vector2.one;
        fundoRect.offsetMin = fundoRect.offsetMax = Vector2.zero;
        imagem.GetComponent<Image>().raycastTarget = false;

        GameObject painel = CriarImagem("Painel_MensagemFestival", festival, null, new Color(0.2f, 0.1f, 0.1f, 0.8f));
        Posicionar(painel, 0, 40, 1000, 550);
        painel.GetComponent<Image>().raycastTarget = false;
        CriarTexto("Texto_Vitoria", painel.transform, "Festival das Luzes!\nVocê iluminou a vila!", 52, 0, 150, 880, 150);
        TextMeshProUGUI progresso = CriarTexto("Texto_ProgressoFestival", painel.transform, "", 38, 0, 5, 800, 120);
        CriarBotao("btnJogarNovamente", painel.transform, "Jogar novamente", -210, -160, menuInicial.JogarNovamente);
        CriarBotao("btnMenu", painel.transform, "Menu", 210, -160, menuInicial.VoltarAoMenu);

        ControleFestival controle = Undo.AddComponent<ControleFestival>(festival.gameObject);
        Undo.RecordObject(controle, "Configurar progresso do festival");
        controle.textoProgresso = progresso;
        EditorUtility.SetDirty(controle);
        Undo.RecordObject(festival.gameObject, "Desativar festival inicialmente");
        festival.gameObject.SetActive(false);
        EditorSceneManager.MarkSceneDirty(canvas.gameObject.scene);
        Undo.CollapseUndoOperations(grupo);
        Debug.Log("[Festival] Festival montado. Salve a cena.");
    }

    private static GameObject CriarImagem(string nome, Transform pai, Sprite sprite, Color cor)
    {
        GameObject objeto = new GameObject(nome, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        Undo.RegisterCreatedObjectUndo(objeto, "Criar " + nome);
        objeto.transform.SetParent(pai, false);
        objeto.layer = LayerMask.NameToLayer("UI");
        Image imagem = objeto.GetComponent<Image>();
        imagem.sprite = sprite;
        imagem.color = cor;
        return objeto;
    }

    private static TextMeshProUGUI CriarTexto(string nome, Transform pai, string conteudo, int tamanho, float x, float y, float largura, float altura)
    {
        GameObject objeto = new GameObject(nome, typeof(RectTransform));
        Undo.RegisterCreatedObjectUndo(objeto, "Criar " + nome);
        objeto.transform.SetParent(pai, false);
        TextMeshProUGUI texto = objeto.AddComponent<TextMeshProUGUI>();
        texto.text = conteudo;
        texto.fontSize = tamanho;
        texto.alignment = TextAlignmentOptions.Center;
        texto.color = Color.white;
        texto.raycastTarget = false;
        Posicionar(objeto, x, y, largura, altura);
        return texto;
    }

    private static void CriarBotao(string nome, Transform pai, string rotulo, float x, float y, UnityAction acao)
    {
        Sprite sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        GameObject objeto = CriarImagem(nome, pai, sprite, new Color32(214, 120, 90, 255));
        Posicionar(objeto, x, y, 350, 80);
        Button botao = objeto.AddComponent<Button>();
        UnityEventTools.AddPersistentListener(botao.onClick, acao);
        CriarTexto("Texto", objeto.transform, rotulo, 32, 0, 0, 330, 70);
    }

    private static void Posicionar(GameObject objeto, float x, float y, float largura, float altura)
    {
        RectTransform rt = objeto.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(x, y);
        rt.sizeDelta = new Vector2(largura, altura);
    }

    private static void Erro(string mensagem)
    {
        Debug.LogError("[Festival] " + mensagem);
        EditorUtility.DisplayDialog("Montar festival", mensagem, "OK");
    }
}
#endif
