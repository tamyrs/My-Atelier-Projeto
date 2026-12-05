#if UNITY_EDITOR
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>Reorganiza o HUD existente sem apagar seus elementos.</summary>
public static class AjustarMenuHUD
{
    [MenuItem("Festival/Redesenhar HUD")]
    public static void Configurar()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("Redesenhar HUD", "Saia do Play Mode antes de configurar a cena.", "OK");
            return;
        }
        ControleHUD hud = Object.FindFirstObjectByType<ControleHUD>(FindObjectsInactive.Include);
        MenuInicial menu = Object.FindFirstObjectByType<MenuInicial>(FindObjectsInactive.Include);
        ControleEntrega entrega = Object.FindFirstObjectByType<ControleEntrega>(FindObjectsInactive.Include);
        if (hud == null || menu == null || entrega == null || hud.textoMoedas == null ||
            hud.textoProgressoPedidos == null || hud.cartaoPedido == null || entrega.painelResultado == null)
        {
            Erro("Configure o HUD, o menu, a entrega e o cartão antes de redesenhar.");
            return;
        }
        Transform raiz = hud.transform;
        Transform antigoFundo = raiz.Find("Imagem_fundoHUD");
        Transform moeda = raiz.Find("Imagem_moeda");
        Transform abrir = raiz.Find("btnVoltarMenu");
        Transform pedido = raiz.Find("btnVerPedido");
        if (raiz.Find("HUD_Recolhivel") != null)
        {
            Debug.Log("[Festival] O HUD recolhível já foi criado; os ajustes existentes foram preservados.");
            return;
        }
        if (antigoFundo == null || moeda == null || abrir == null || pedido == null ||
            abrir.GetComponent<Button>() == null || pedido.GetComponent<Button>() == null)
        {
            Erro("Não encontrei os elementos originais do HUD. Nada foi alterado.");
            return;
        }
        Sprite moldura = CarregarMaior("IMG_3333.PNG");
        Sprite lanterna = CarregarMaior("lanterna_redonda.png");
        Sprite botaoSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        if (moldura == null || lanterna == null || botaoSprite == null)
        {
            Erro("Não encontrei os sprites necessários para o HUD.");
            return;
        }

        Undo.IncrementCurrentGroup();
        int grupo = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Redesenhar HUD");
        RectTransform raizRect = (RectTransform)raiz;
        Undo.RecordObject(raizRect, "Ajustar área do HUD");
        raizRect.anchorMin = Vector2.zero;
        raizRect.anchorMax = Vector2.one;
        raizRect.offsetMin = raizRect.offsetMax = Vector2.zero;
        raizRect.localScale = Vector3.one;
        Undo.RecordObject(antigoFundo.gameObject, "Ocultar faixa antiga");
        antigoFundo.gameObject.SetActive(false);
        Image imagemRaiz = raiz.GetComponent<Image>();
        if (imagemRaiz != null) { Undo.RecordObject(imagemRaiz, "Ocultar fundo antigo"); imagemRaiz.enabled = false; }

        GameObject grupoHUD = Criar("HUD_Recolhivel", raiz);
        Esticar((RectTransform)grupoHUD.transform);
        GameObject fundo = CriarImagem("Fundo_Clique", grupoHUD.transform, null, new Color(0, 0, 0, 0.001f));
        Esticar((RectTransform)fundo.transform);
        Button fundoBotao = Undo.AddComponent<Button>(fundo);
        UnityEventTools.AddPersistentListener(fundoBotao.onClick, new UnityAction(hud.FecharPeloUsuario));
        fundo.SetActive(false);

        GameObject painel = CriarImagem("Placa_Menu", grupoHUD.transform, moldura, Color.white);
        RectTransform painelRect = (RectTransform)painel.transform;
        Posicionar(painelRect, new Vector2(0, 1), new Vector2(25, -115), new Vector2(520, 327), new Vector2(0, 1));
        painel.GetComponent<Image>().preserveAspect = true;
        CanvasGroup painelGrupo = Undo.AddComponent<CanvasGroup>(painel);
        painelGrupo.alpha = 0;
        painel.SetActive(false);

        Mover(moeda, painel.transform, new Vector2(-105, 75), new Vector2(50, 50));
        Mover(hud.textoMoedas.transform, painel.transform, new Vector2(35, 75), new Vector2(240, 46));
        Mover(hud.textoProgressoPedidos.transform, painel.transform, new Vector2(0, 25), new Vector2(320, 46));
        FormatarTexto(hud.textoMoedas, 32);
        FormatarTexto(hud.textoProgressoPedidos, 32);
        Mover(pedido, painel.transform, new Vector2(0, -30), new Vector2(250, 50));
        EstilizarBotao(pedido.GetComponent<Button>(), botaoSprite, "Ver pedido");

        Transform opcaoAntiga = abrir.Find("btnMenuInicial");
        GameObject opcao;
        if (opcaoAntiga != null && opcaoAntiga.GetComponent<Button>() != null)
        {
            opcao = opcaoAntiga.gameObject;
            Mover(opcaoAntiga, painel.transform, new Vector2(0, -90), new Vector2(250, 50));
            Undo.RecordObject(opcao, "Ativar opção de menu");
            opcao.SetActive(true);
            Button botaoOpcao = opcao.GetComponent<Button>();
            Undo.RecordObject(botaoOpcao, "Atualizar ação de retorno");
            RemoverAcao(botaoOpcao, menu, nameof(MenuInicial.VoltarAoMenu));
            RemoverAcao(botaoOpcao, hud, nameof(ControleHUD.PedirConfirmacaoMenu));
            EstilizarBotao(botaoOpcao, botaoSprite, "Menu inicial");
        }
        else
        {
            opcao = CriarBotao("btnMenuInicialHUD", painel.transform, "Menu inicial", botaoSprite, new Vector2(0, -90), new Vector2(250, 50));
        }
        UnityEventTools.AddPersistentListener(opcao.GetComponent<Button>().onClick, new UnityAction(hud.PedirConfirmacaoMenu));

        Undo.SetTransformParent(abrir, grupoHUD.transform, "Reposicionar botão de menu");
        RectTransform abrirRect = (RectTransform)abrir;
        PosicionarComUndo(abrirRect, new Vector2(0, 1), new Vector2(25, -20), new Vector2(82, 82), new Vector2(0, 1));
        Button abrirBotao = abrir.GetComponent<Button>();
        Undo.RecordObject(abrirBotao, "Configurar botão de menu");
        RemoverAcao(abrirBotao, menu, nameof(MenuInicial.VoltarAoMenu));
        RemoverAcao(abrirBotao, hud, nameof(ControleHUD.AlternarMenu));
        UnityEventTools.AddPersistentListener(abrirBotao.onClick, new UnityAction(hud.AlternarMenu));
        Image abrirImagem = abrir.GetComponent<Image>();
        Undo.RecordObject(abrirImagem, "Usar lanterna no botão de menu");
        abrirImagem.sprite = lanterna;
        abrirImagem.type = Image.Type.Simple;
        abrirImagem.preserveAspect = true;
        abrirImagem.color = Color.white;
        Transform legenda = abrir.Find("Texto");
        if (legenda != null) { Undo.RecordObject(legenda.gameObject, "Ocultar legenda antiga"); legenda.gameObject.SetActive(false); }

        Undo.SetTransformParent(hud.cartaoPedido.transform, grupoHUD.transform, "Reposicionar cartão");
        PosicionarComUndo((RectTransform)hud.cartaoPedido.transform, new Vector2(1, 1), new Vector2(-260, -165), new Vector2(420, 220), new Vector2(0.5f, 0.5f));
        GameObject fechar = CriarBotao("btnFecharCartao", hud.cartaoPedido.transform, "X", botaoSprite, new Vector2(185, 90), new Vector2(55, 45));
        UnityEventTools.AddPersistentListener(fechar.GetComponent<Button>().onClick, new UnityAction(hud.FecharPeloUsuario));
        Undo.RecordObject(hud.cartaoPedido, "Fechar cartão inicialmente");
        hud.cartaoPedido.SetActive(false);

        GameObject confirmacao = CriarImagem("Confirmacao_Menu", grupoHUD.transform, moldura, Color.white);
        Posicionar((RectTransform)confirmacao.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(700, 440), new Vector2(0.5f, 0.5f));
        confirmacao.GetComponent<Image>().preserveAspect = true;
        CriarTexto("Texto", confirmacao.transform, "Voltar ao menu?\nO progresso será perdido.", new Vector2(0, 45), new Vector2(530, 130), 34);
        GameObject sim = CriarBotao("btnSim", confirmacao.transform, "Sim", botaoSprite, new Vector2(-110, -90), new Vector2(180, 55));
        GameObject nao = CriarBotao("btnNao", confirmacao.transform, "Não", botaoSprite, new Vector2(110, -90), new Vector2(180, 55));
        UnityEventTools.AddPersistentListener(sim.GetComponent<Button>().onClick, new UnityAction(hud.ConfirmarMenu));
        UnityEventTools.AddPersistentListener(nao.GetComponent<Button>().onClick, new UnityAction(hud.FecharTudo));
        confirmacao.SetActive(false);

        TextMeshProUGUI aviso = CriarTexto("Aviso_MoedasHUD", entrega.painelResultado.transform, "", new Vector2(0, 400), new Vector2(400, 60), 38);
        aviso.color = new Color32(90, 40, 30, 255);
        aviso.gameObject.SetActive(false);
        Undo.RecordObject(entrega, "Conectar aviso de moedas");
        entrega.avisoMoedas = aviso;
        EditorUtility.SetDirty(entrega);
        Undo.RecordObject(hud, "Conectar HUD recolhível");
        hud.placaMenu = painelGrupo;
        hud.fundoClique = fundo;
        hud.confirmacaoMenu = confirmacao;
        hud.menuInicial = menu;
        EditorUtility.SetDirty(hud);
        Undo.RecordObject(raiz.parent, "Ordenar HUD");
        Transform resultado = entrega.painelResultado.transform;
        resultado.SetAsLastSibling();
        raiz.SetSiblingIndex(resultado.GetSiblingIndex() - 1);
        EditorSceneManager.MarkSceneDirty(raiz.gameObject.scene);
        Undo.CollapseUndoOperations(grupo);
        Debug.Log("[Festival] HUD recolhível criado. Confira o layout e salve a cena.");
    }

    private static void Mover(Transform objeto, Transform pai, Vector2 posicao, Vector2 tamanho)
    {
        Undo.SetTransformParent(objeto, pai, "Reorganizar HUD");
        PosicionarComUndo((RectTransform)objeto, new Vector2(0.5f, 0.5f), posicao, tamanho, new Vector2(0.5f, 0.5f));
    }

    private static void PosicionarComUndo(RectTransform rect, Vector2 ancora, Vector2 posicao, Vector2 tamanho, Vector2 pivo)
    {
        Undo.RecordObject(rect, "Posicionar elemento do HUD");
        Posicionar(rect, ancora, posicao, tamanho, pivo);
    }

    private static void Posicionar(RectTransform rect, Vector2 ancora, Vector2 posicao, Vector2 tamanho, Vector2 pivo)
    {
        rect.anchorMin = rect.anchorMax = ancora;
        rect.pivot = pivo;
        rect.anchoredPosition = posicao;
        rect.sizeDelta = tamanho;
        rect.localScale = Vector3.one;
    }

    private static void Esticar(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }

    private static GameObject Criar(string nome, Transform pai)
    {
        GameObject objeto = new GameObject(nome, typeof(RectTransform));
        Undo.RegisterCreatedObjectUndo(objeto, "Criar " + nome);
        objeto.transform.SetParent(pai, false);
        objeto.layer = LayerMask.NameToLayer("UI");
        return objeto;
    }

    private static GameObject CriarImagem(string nome, Transform pai, Sprite sprite, Color cor)
    {
        GameObject objeto = Criar(nome, pai);
        Image imagem = objeto.AddComponent<Image>();
        imagem.sprite = sprite;
        imagem.color = cor;
        return objeto;
    }

    private static GameObject CriarBotao(string nome, Transform pai, string rotulo, Sprite sprite, Vector2 posicao, Vector2 tamanho)
    {
        GameObject objeto = CriarImagem(nome, pai, sprite, Color.white);
        Posicionar((RectTransform)objeto.transform, new Vector2(0.5f, 0.5f), posicao, tamanho, new Vector2(0.5f, 0.5f));
        Button botao = objeto.AddComponent<Button>();
        CriarTexto("Texto", objeto.transform, rotulo, Vector2.zero, tamanho, 27);
        EstilizarBotao(botao, sprite, rotulo);
        return objeto;
    }

    private static TextMeshProUGUI CriarTexto(string nome, Transform pai, string conteudo, Vector2 posicao, Vector2 tamanho, float fonte)
    {
        GameObject objeto = Criar(nome, pai);
        TextMeshProUGUI texto = objeto.AddComponent<TextMeshProUGUI>();
        texto.text = conteudo;
        Posicionar((RectTransform)objeto.transform, new Vector2(0.5f, 0.5f), posicao, tamanho, new Vector2(0.5f, 0.5f));
        FormatarTexto(texto, fonte);
        return texto;
    }

    private static void FormatarTexto(TMP_Text texto, float fonte)
    {
        Undo.RecordObject(texto, "Formatar texto do HUD");
        texto.fontSize = fonte;
        texto.color = new Color32(90, 40, 30, 255);
        texto.alignment = TextAlignmentOptions.Center;
        texto.raycastTarget = false;
        EditorUtility.SetDirty(texto);
    }

    private static void EstilizarBotao(Button botao, Sprite sprite, string rotulo)
    {
        Image imagem = botao.GetComponent<Image>();
        Undo.RecordObject(imagem, "Estilizar botão do HUD");
        imagem.sprite = sprite;
        imagem.type = Image.Type.Sliced;
        imagem.color = new Color32(230, 154, 116, 255);
        TMP_Text texto = botao.GetComponentInChildren<TMP_Text>(true);
        if (texto != null)
        {
            Undo.RecordObject(texto, "Atualizar rótulo");
            texto.text = rotulo;
            FormatarTexto(texto, 27);
        }
    }

    private static void RemoverAcao(Button botao, Object alvo, string metodo)
    {
        for (int i = botao.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
            if (botao.onClick.GetPersistentTarget(i) == alvo && botao.onClick.GetPersistentMethodName(i) == metodo)
                UnityEventTools.RemovePersistentListener(botao.onClick, i);
    }

    private static Sprite CarregarMaior(string arquivo)
    {
        Sprite maior = null;
        foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath("Assets/Sprites/" + arquivo))
            if (asset is Sprite sprite && (maior == null || sprite.rect.width * sprite.rect.height > maior.rect.width * maior.rect.height))
                maior = sprite;
        return maior;
    }

    private static void Erro(string mensagem)
    {
        Debug.LogError("[Festival] " + mensagem);
        EditorUtility.DisplayDialog("Redesenhar HUD", mensagem, "OK");
    }
}
#endif
