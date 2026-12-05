#if UNITY_EDITOR
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>Reorganiza a interface existente e cria uma única camada de janelas.</summary>
public static class ReorganizarInterface
{
    [MenuItem("Festival/Reorganizar interface")]
    public static void Configurar()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("Reorganizar interface", "Saia do Play Mode antes de configurar a cena.", "OK");
            return;
        }
        MenuInicial menu = Object.FindFirstObjectByType<MenuInicial>(FindObjectsInactive.Include);
        ControleHUD hud = Object.FindFirstObjectByType<ControleHUD>(FindObjectsInactive.Include);
        ControleEntrega entrega = Object.FindFirstObjectByType<ControleEntrega>(FindObjectsInactive.Include);
        Canvas canvas = menu != null ? menu.GetComponentInParent<Canvas>() : null;
        if (canvas != null && canvas.GetComponent<ControleInterface>() != null)
        {
            Debug.Log("[Festival] A interface já foi reorganizada; os ajustes existentes foram preservados.");
            return;
        }
        if (menu == null || hud == null || entrega == null || menu.painelMenu == null ||
            menu.painelInstrucoes == null || entrega.painelAtelie == null || entrega.painelBancada == null ||
            hud.placaMenu == null || hud.cartaoPedido == null || hud.confirmacaoMenu == null ||
            hud.textoMoedas == null || hud.textoProgressoPedidos == null)
        {
            Erro("Configure os painéis, o HUD e a entrega antes de reorganizar a interface.");
            return;
        }
        if (canvas == null) { Erro("Não encontrei o Canvas do menu."); return; }
        Transform menuTransform = menu.painelMenu.transform;
        Transform bancada = entrega.painelBancada.transform;
        Transform atelie = entrega.painelAtelie.transform;
        Transform placa = hud.placaMenu.transform;
        Transform grupoHUD = placa.parent;
        Transform abrir = grupoHUD.Find("btnVoltarMenu");
        Transform pedido = placa.Find("btnVerPedido");
        Transform moeda = placa.Find("Imagem_moeda");
        Transform controles = menuTransform.Find("Controles_Audio");
        Transform controlesDuplicados = placa.Find("Controles_Audio");
        Transform fecharPedido = hud.cartaoPedido.transform.Find("btnFecharCartao");
        Transform fecharInstrucoes = menu.painelInstrucoes.transform.Find("painel_Janela/btnFecharInstrucoes");
        Transform sim = hud.confirmacaoMenu.transform.Find("btnSim");
        Transform nao = hud.confirmacaoMenu.transform.Find("btnNao");
        Transform areaOpcoes = bancada.Find("Area_personalizacao");
        Transform areaPreview = bancada.Find("Area_PreVisualizacao");
        Transform[] grupos = areaOpcoes == null ? null : new[] {
            areaOpcoes.Find("Grupo_lanternas"), areaOpcoes.Find("Grupo_Tintas"), areaOpcoes.Find("Grupo_Padroes") };
        Transform irBancada = atelie.Find("btnIrBancada");
        Transform voltar = bancada.Find("btnVoltarAtelie");
        Transform entregar = bancada.Find("btnEntregar");
        Transform fundoBancada = bancada.Find("imagem_bancada");
        Transform instrucoesMenu = menuTransform.Find("btnInstrucoes");
        Transform fundoMenu = menuTransform.Find("Imagem_background");
        if (abrir == null || pedido == null || moeda == null || controles == null || controlesDuplicados == null ||
            fecharPedido == null || fecharInstrucoes == null || sim == null || nao == null ||
            grupos == null || grupos[0] == null || grupos[1] == null || grupos[2] == null || areaPreview == null ||
            irBancada == null || voltar == null || entregar == null || !(fundoBancada is RectTransform) ||
            !(menuTransform is RectTransform) || !(fundoMenu is RectTransform) || instrucoesMenu == null ||
            controles.GetComponent<ControlesAudioUI>() == null ||
            abrir.GetComponent<Button>() == null || pedido.GetComponent<Button>() == null ||
            fecharPedido.GetComponent<Button>() == null || fecharInstrucoes.GetComponent<Button>() == null ||
            sim.GetComponent<Button>() == null || nao.GetComponent<Button>() == null ||
            instrucoesMenu.GetComponent<Button>() == null)
        {
            Erro("A interface existente está incompleta. Nada foi alterado.");
            return;
        }
        foreach (Transform grupo in grupos)
            if (grupo.GetComponent<HoverLanternas>() == null || grupo.GetComponent<HoverLanternas>().painelOpcoes == null)
            {
                Erro("Um grupo da bancada não possui seu painel de opções. Nada foi alterado.");
                return;
            }
        const string caminhoBotao = "Assets/Sprites/botao_creme_ui.png";
        const string caminhoIcone = "Assets/Sprites/icone_configuracoes.png";
        TextureImporter importador = AssetImporter.GetAtPath(caminhoBotao) as TextureImporter;
        if (importador == null || AssetDatabase.LoadAssetAtPath<Texture2D>(caminhoIcone) == null)
        {
            Erro("Não encontrei os sprites da nova interface.");
            return;
        }
        // O sprite é exclusivo dos novos botões; alterar a borda não afeta outros assets.
        if (importador.textureType != TextureImporterType.Sprite || importador.spriteImportMode != SpriteImportMode.Single ||
            importador.spriteBorder != new Vector4(24, 24, 24, 24))
        {
            importador.textureType = TextureImporterType.Sprite;
            importador.spriteImportMode = SpriteImportMode.Single;
            importador.spriteBorder = new Vector4(24, 24, 24, 24);
            importador.SaveAndReimport();
        }
        TextureImporter importadorIcone = AssetImporter.GetAtPath(caminhoIcone) as TextureImporter;
        if (importadorIcone.textureType != TextureImporterType.Sprite || importadorIcone.spriteImportMode != SpriteImportMode.Single)
        {
            importadorIcone.textureType = TextureImporterType.Sprite;
            importadorIcone.spriteImportMode = SpriteImportMode.Single;
            importadorIcone.SaveAndReimport();
        }
        Sprite spriteBotao = AssetDatabase.LoadAssetAtPath<Sprite>(caminhoBotao);
        Sprite icone = AssetDatabase.LoadAssetAtPath<Sprite>(caminhoIcone);
        Sprite moldura = CarregarMaior("Assets/Sprites/IMG_3333.PNG");
        if (spriteBotao == null || icone == null || moldura == null) { Erro("Não foi possível carregar os sprites da interface."); return; }

        Undo.IncrementCurrentGroup();
        int undo = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Reorganizar interface");
        CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
        if (scaler != null)
        {
            Undo.RecordObject(scaler, "Ajustar escala da interface");
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 1f;
        }

        ControleInterface interfaceUI = Undo.AddComponent<ControleInterface>(canvas.gameObject);
        Esticar((RectTransform)menuTransform);
        Esticar((RectTransform)fundoMenu);
        GameObject camada = CriarImagem("Janelas_Interface", canvas.transform, null, new Color(0, 0, 0, 0.65f));
        Esticar((RectTransform)camada.transform);
        camada.transform.SetAsLastSibling();
        GameObject pausa = CriarPainel("Janela_Pausa", camada.transform, moldura);
        GameObject configuracoes = CriarPainel("Janela_Configuracoes", camada.transform, moldura);
        CriarTexto("Titulo", configuracoes.transform, "Configurações", new Vector2(0, 180), new Vector2(500, 60), 38);
        CriarTexto("Titulo", pausa.transform, "Pausa", new Vector2(0, 190), new Vector2(500, 60), 40);
        CriarBotao("btnContinuarPausa", pausa.transform, "Continuar", spriteBotao, new Vector2(0, 90), interfaceUI.FecharJanela);
        CriarBotao("btnInstrucoesPausa", pausa.transform, "Instruções", spriteBotao, new Vector2(0, 10), interfaceUI.AbrirInstrucoes);
        CriarBotao("btnConfiguracoesPausa", pausa.transform, "Configurações", spriteBotao, new Vector2(0, -70), interfaceUI.AbrirConfiguracoes);
        CriarBotao("btnMenuPausa", pausa.transform, "Menu inicial", spriteBotao, new Vector2(0, -150), interfaceUI.AbrirConfirmacao);
        CriarBotao("btnVoltarConfiguracoes", configuracoes.transform, "Voltar", spriteBotao, new Vector2(0, -170), interfaceUI.FecharJanela);

        Reparentar(controles, configuracoes.transform);
        Posicionar((RectTransform)controles, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(540, 160));
        Image fundoControles = controles.GetComponent<Image>();
        if (fundoControles != null) { Undo.RecordObject(fundoControles, "Ocultar fundo dos controles"); fundoControles.enabled = false; }
        foreach (Button botao in controles.GetComponentsInChildren<Button>(true)) Estilizar(botao, spriteBotao);
        Undo.DestroyObjectImmediate(controlesDuplicados.gameObject);

        Reparentar(menu.painelInstrucoes.transform, camada.transform);
        Esticar((RectTransform)menu.painelInstrucoes.transform);
        Reparentar(hud.cartaoPedido.transform, camada.transform);
        Posicionar((RectTransform)hud.cartaoPedido.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(420, 220));
        Reparentar(hud.confirmacaoMenu.transform, camada.transform);
        Posicionar((RectTransform)hud.confirmacaoMenu.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(700, 440));
        Estilizar(fecharPedido.GetComponent<Button>(), spriteBotao);
        Estilizar(sim.GetComponent<Button>(), spriteBotao);
        Estilizar(nao.GetComponent<Button>(), spriteBotao);

        Reparentar(moeda, grupoHUD);
        GameObject seloMoedas = CriarImagem("Selo_Moedas", grupoHUD, spriteBotao, Color.white);
        seloMoedas.GetComponent<Image>().type = Image.Type.Sliced;
        seloMoedas.GetComponent<Image>().raycastTarget = false;
        Posicionar((RectTransform)seloMoedas.transform, new Vector2(0, 1), new Vector2(232, -110), new Vector2(320, 75));
        seloMoedas.transform.SetAsFirstSibling();
        GameObject seloPedidos = CriarImagem("Selo_Pedidos", grupoHUD, spriteBotao, Color.white);
        seloPedidos.GetComponent<Image>().type = Image.Type.Sliced;
        seloPedidos.GetComponent<Image>().raycastTarget = false;
        Posicionar((RectTransform)seloPedidos.transform, new Vector2(0, 1), new Vector2(565, -110), new Vector2(240, 75));
        seloPedidos.transform.SetAsFirstSibling();
        Posicionar((RectTransform)moeda, new Vector2(0, 1), new Vector2(105, -100), new Vector2(55, 55));
        Reparentar(hud.textoMoedas.transform, grupoHUD);
        Posicionar((RectTransform)hud.textoMoedas.transform, new Vector2(0, 1), new Vector2(260, -110), new Vector2(240, 60));
        Reparentar(hud.textoProgressoPedidos.transform, grupoHUD);
        Posicionar((RectTransform)hud.textoProgressoPedidos.transform, new Vector2(0, 1), new Vector2(565, -110), new Vector2(230, 60));
        Reparentar(pedido, grupoHUD);
        Posicionar((RectTransform)pedido, new Vector2(1, 1), new Vector2(-325, -110), new Vector2(250, 70));
        Estilizar(pedido.GetComponent<Button>(), spriteBotao);
        Posicionar((RectTransform)abrir, new Vector2(1, 1), new Vector2(-120, -110), new Vector2(70, 70));
        Estilizar(abrir.GetComponent<Button>(), spriteBotao);
        CriarTexto("Texto_Pausa", abrir, "II", Vector2.zero, new Vector2(55, 55), 30);
        CriarBotao("btnConfiguracoesMenu", menuTransform, "", spriteBotao, new Vector2(0, 0), interfaceUI.AbrirConfiguracoes);
        Transform engrenagem = menuTransform.Find("btnConfiguracoesMenu");
        Posicionar((RectTransform)engrenagem, new Vector2(1, 1), new Vector2(-120, -110), new Vector2(70, 70));
        GameObject iconeObj = CriarImagem("Icone", engrenagem, icone, Color.white);
        Posicionar((RectTransform)iconeObj.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(38, 38));
        iconeObj.GetComponent<Image>().raycastTarget = false;

        Vincular(abrir.GetComponent<Button>(), hud, nameof(ControleHUD.AlternarMenu), interfaceUI.AbrirPausa);
        Vincular(pedido.GetComponent<Button>(), hud, nameof(ControleHUD.AlternarCartao), interfaceUI.AbrirPedido);
        Vincular(fecharPedido.GetComponent<Button>(), hud, nameof(ControleHUD.FecharPeloUsuario), interfaceUI.FecharJanela);
        Vincular(fecharInstrucoes.GetComponent<Button>(), menu, nameof(MenuInicial.FecharInstrucoes), interfaceUI.FecharJanela);
        Vincular(instrucoesMenu.GetComponent<Button>(), menu, nameof(MenuInicial.AbrirInstrucoes), interfaceUI.AbrirInstrucoes);
        Vincular(sim.GetComponent<Button>(), hud, nameof(ControleHUD.ConfirmarMenu), interfaceUI.VoltarAoMenu);
        Vincular(nao.GetComponent<Button>(), hud, nameof(ControleHUD.FecharTudo), interfaceUI.FecharJanela);

        Posicionar((RectTransform)irBancada, new Vector2(0.5f, 0), new Vector2(0, 130), new Vector2(320, 95));
        Posicionar((RectTransform)voltar, new Vector2(0, 0), new Vector2(220, 110), new Vector2(280, 65));
        if (voltar.GetComponent<Button>() != null) Estilizar(voltar.GetComponent<Button>(), spriteBotao);
        Posicionar((RectTransform)entregar, new Vector2(0.5f, 0), new Vector2(0, 120), new Vector2(310, 92));
        Esticar((RectTransform)fundoBancada);

        Undo.RecordObject(hud, "Conectar novo controle de janelas");
        hud.controleDeJanelasExterno = true;
        hud.placaMenu = null;
        if (hud.fundoClique != null) Undo.DestroyObjectImmediate(hud.fundoClique);
        hud.fundoClique = null;
        Undo.DestroyObjectImmediate(placa.gameObject);
        interfaceUI.camadaJanelas = camada;
        interfaceUI.janelaPausa = pausa;
        interfaceUI.janelaConfiguracoes = configuracoes;
        interfaceUI.janelaInstrucoes = menu.painelInstrucoes;
        interfaceUI.janelaConfirmacao = hud.confirmacaoMenu;
        interfaceUI.janelaPedido = hud.cartaoPedido;
        interfaceUI.botaoPedido = pedido.gameObject;
        interfaceUI.menuInicial = menu;
        interfaceUI.entrega = entrega;
        AjustarTextos(hud, voltar);
        AjustarAviso(entrega);
        EditorUtility.SetDirty(hud);
        EditorUtility.SetDirty(interfaceUI);
        pausa.SetActive(false);
        configuracoes.SetActive(false);
        menu.painelInstrucoes.SetActive(false);
        hud.cartaoPedido.SetActive(false);
        hud.confirmacaoMenu.SetActive(false);
        camada.SetActive(false);
        EditorSceneManager.MarkSceneDirty(canvas.gameObject.scene);
        Undo.CollapseUndoOperations(undo);
        Debug.Log("[Festival] Interface reorganizada. Confira as posições e salve a cena.");
    }

    [MenuItem("Festival/Ajustar detalhes da interface")]
    public static void AjustarDetalhes()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("Ajustar interface", "Saia do Play Mode antes de ajustar a cena.", "OK");
            return;
        }
        ControleHUD hud = Object.FindFirstObjectByType<ControleHUD>(FindObjectsInactive.Include);
        ControleInterface interfaceUI = Object.FindFirstObjectByType<ControleInterface>(FindObjectsInactive.Include);
        if (hud == null || interfaceUI == null || interfaceUI.botaoPedido == null ||
            interfaceUI.entrega == null || interfaceUI.entrega.painelBancada == null ||
            hud.textoMoedas == null || hud.textoProgressoPedidos == null ||
            interfaceUI.entrega.textoFaltando == null)
        {
            Erro("Reorganize a interface antes de ajustar seus detalhes.");
            return;
        }
        Transform seloPedidos = hud.textoProgressoPedidos.transform.parent.Find("Selo_Pedidos");
        Transform bancada = interfaceUI.entrega.painelBancada.transform;
        Transform fundoBancada = bancada.Find("imagem_bancada");
        Transform entregar = bancada.Find("btnEntregar");
        Transform menu = interfaceUI.menuInicial != null && interfaceUI.menuInicial.painelMenu != null
            ? interfaceUI.menuInicial.painelMenu.transform : null;
        Transform fundoMenu = menu != null ? menu.Find("Imagem_background") : null;
        if (!(seloPedidos is RectTransform) || !(fundoBancada is RectTransform) ||
            !(entregar is RectTransform) || !(menu is RectTransform) || !(fundoMenu is RectTransform))
        {
            Erro("Confira o selo, os fundos e o botão de entrega; nenhum detalhe foi alterado.");
            return;
        }
        Transform voltar = bancada.Find("btnVoltarAtelie");
        Undo.IncrementCurrentGroup();
        int grupo = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Ajustar detalhes da interface");
        Posicionar((RectTransform)interfaceUI.botaoPedido.transform, new Vector2(1, 1), new Vector2(-325, -110), new Vector2(250, 70));
        Posicionar((RectTransform)seloPedidos, new Vector2(0, 1), new Vector2(565, -110), new Vector2(240, 75));
        Posicionar(hud.textoMoedas.rectTransform, new Vector2(0, 1), new Vector2(260, -110), new Vector2(240, 60));
        Posicionar((RectTransform)hud.textoProgressoPedidos.transform, new Vector2(0, 1), new Vector2(565, -110), new Vector2(230, 60));
        Posicionar((RectTransform)entregar, new Vector2(0.5f, 0), new Vector2(0, 120), new Vector2(310, 92));
        Esticar((RectTransform)menu);
        Esticar((RectTransform)fundoMenu);
        Esticar((RectTransform)fundoBancada);
        AjustarTextos(hud, voltar);
        AjustarAviso(interfaceUI.entrega);
        EditorSceneManager.MarkSceneDirty(hud.gameObject.scene);
        Undo.CollapseUndoOperations(grupo);
        Debug.Log("[Festival] Detalhes da interface ajustados.");
    }

    private static void AjustarAviso(ControleEntrega entrega)
    {
        if (entrega.textoFaltando == null) return;
        Posicionar(entrega.textoFaltando.rectTransform, new Vector2(0.5f, 0.5f),
            new Vector2(0, 76), new Vector2(600, 50));
    }

    private static void AjustarTextos(ControleHUD hud, Transform voltar)
    {
        Undo.RecordObject(hud.textoMoedas, "Ajustar texto das moedas");
        hud.textoMoedas.fontSize = 26;
        hud.textoMoedas.fontSizeMin = 18;
        hud.textoMoedas.fontSizeMax = 26;
        hud.textoMoedas.enableAutoSizing = true;
        hud.textoMoedas.alignment = TextAlignmentOptions.Center;
        hud.textoMoedas.margin = Vector4.zero;
        Undo.RecordObject(hud.textoProgressoPedidos, "Ajustar texto dos pedidos");
        hud.textoProgressoPedidos.fontSize = 26;
        if (voltar != null)
        {
            TMP_Text texto = voltar.GetComponentInChildren<TMP_Text>(true);
            if (texto != null)
            {
                Undo.RecordObject(texto, "Ajustar texto do botão de retorno");
                texto.color = new Color32(90, 40, 30, 255);
            }
        }
    }

    [MenuItem("Festival/Alinhar opções da bancada")]
    public static void AlinharOpcoesBancada()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Erro("Saia do Play Mode antes de alinhar a bancada.");
            return;
        }
        ControleEntrega entrega = Object.FindFirstObjectByType<ControleEntrega>(FindObjectsInactive.Include);
        Transform area = entrega != null && entrega.painelBancada != null
            ? entrega.painelBancada.transform.Find("Area_personalizacao") : null;
        if (area == null) { Erro("Não encontrei as opções da bancada."); return; }
        string[] nomes = { "Grupo_Tintas", "Grupo_lanternas", "Grupo_Padroes" };
        string[] principais = { "Btn_Tintas", "btn_lanternas", "Btn_Padroes" };
        var grupos = new RectTransform[nomes.Length];
        var botoes = new RectTransform[nomes.Length];
        var paineis = new RectTransform[nomes.Length];
        for (int i = 0; i < nomes.Length; i++)
        {
            grupos[i] = area.Find(nomes[i]) as RectTransform;
            HoverLanternas hover = grupos[i] != null ? grupos[i].GetComponent<HoverLanternas>() : null;
            botoes[i] = grupos[i] != null ? grupos[i].Find(principais[i]) as RectTransform : null;
            paineis[i] = hover != null && hover.painelOpcoes != null
                ? hover.painelOpcoes.transform as RectTransform : null;
            if (grupos[i] == null || botoes[i] == null || paineis[i] == null ||
                botoes[i].GetComponent<Button>() == null ||
                paineis[i].GetComponentsInChildren<Button>(true).Length == 0)
            {
                Erro("Confira o grupo " + nomes[i] + "; nada foi alinhado.");
                return;
            }
        }

        // Posições dos recortes na imagem da mesa, em pixels da arte original.
        Rect[] recortes = {
            new Rect(123, 66, 451, 340),
            new Rect(1254, 60, 300, 346),
            new Rect(1311, 534, 351, 340)
        };
        Undo.IncrementCurrentGroup();
        int grupoUndo = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Alinhar opções da bancada");
        for (int i = 0; i < grupos.Length; i++)
        {
            Rect recorte = recortes[i];
            RectTransform grupo = grupos[i];
            Undo.RecordObject(grupo, "Alinhar grupo à mesa");
            grupo.anchorMin = new Vector2(recorte.xMin / 1672f, 1f - recorte.yMax / 941f);
            grupo.anchorMax = new Vector2(recorte.xMax / 1672f, 1f - recorte.yMin / 941f);
            grupo.pivot = new Vector2(.5f, .5f);
            grupo.sizeDelta = Vector2.zero;
            grupo.anchoredPosition = Vector2.zero;
            grupo.localScale = Vector3.one;
            Esticar(botoes[i]);

            float deslocamentoX = i == 0 ? 0 : -45;
            float deslocamentoY = i == 2 ? 190 : -190;
            Posicionar(paineis[i], new Vector2(.5f, .5f),
                new Vector2(deslocamentoX, deslocamentoY), new Vector2(410, 85));
            Button[] opcoes = paineis[i].GetComponentsInChildren<Button>(true);
            for (int j = 0; j < opcoes.Length; j++)
                Posicionar((RectTransform)opcoes[j].transform, new Vector2(.5f, .5f),
                    new Vector2((j - (opcoes.Length - 1) * .5f) * 76f, 0), new Vector2(65, 65));
        }
        EditorSceneManager.MarkSceneDirty(area.gameObject.scene);
        Undo.CollapseUndoOperations(grupoUndo);
        Debug.Log("[Festival] Opções alinhadas à imagem da bancada. Confira e salve a cena.");
    }

    [MenuItem("Festival/Restaurar visual da bancada")]
    public static void RestaurarBancada()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Erro("Saia do Play Mode antes de restaurar a bancada.");
            return;
        }
        ControleEntrega entrega = Object.FindFirstObjectByType<ControleEntrega>(FindObjectsInactive.Include);
        Transform area = entrega != null && entrega.painelBancada != null
            ? entrega.painelBancada.transform.Find("Area_personalizacao") : null;
        if (area == null) { Erro("Não encontrei as opções da bancada."); return; }

        // Medidas da bancada salva antes da reorganização, sem recriar objetos ou eventos.
        var medidas = new[] {
            new Medida("Grupo_lanternas", 134, 307, 1500, 1000, .78749996f, .2421875f, 1),
            new Medida("Grupo_lanternas/btn_lanternas", 672, -84, 302.165f, 435.539f, 1.4907573f, 4.129141f, 2.0562172f),
            new Medida("Grupo_lanternas/Painel_OpcoesLanternas", -186.67621f, 48.13262f, -1243.716f, -876.83997f, 4.8610263f, 8.363446f, 2.0926123f, true),
            new Medida("Grupo_lanternas/Painel_OpcoesLanternas/Btn_Redondo", -68.3f, 3.2853f, 45.6525f, 49.389f, 1.2213113f, 2.3055058f, 1.9414786f),
            new Medida("Grupo_lanternas/Painel_OpcoesLanternas/Btn_Cilindrico", 4.3f, 2.3587f, 139.0548f, 61.931f, .3650908f, 2.0536854f, .88509f),
            new Medida("Grupo_lanternas/Painel_OpcoesLanternas/Btn_Quadrado", 84.3f, 3.2853f, 130.3428f, 63.7842f, .48344797f, 1.873361f, .69064f),
            new Medida("Grupo_Tintas", -582, 276, 950, 574.87f, .53751f, .63508594f, 1),
            new Medida("Grupo_Tintas/Btn_Tintas", 23, 14.725f, 158.844f, 29.451f, 6.178925f, 22.770437f, 2.528137f),
            new Medida("Grupo_Tintas/Painel_OpcoesTintas", 0, .35009766f, 160, 30, 6.1875f, -23.14125f, 1),
            new Medida("Grupo_Tintas/Painel_OpcoesTintas/Btn_Vermelho", -52, -8.2f, 189.0963f, 37.9488f, .20135641f, .2156651f, .5664582f),
            new Medida("Grupo_Tintas/Painel_OpcoesTintas/Btn_Amarelo", 45.9f, -8.5f, 189.0963f, 37.9488f, .21805803f, .22762588f, .7709371f),
            new Medida("Grupo_Tintas/Painel_OpcoesTintas/Btn_Azul", -1.1f, -.2f, 189.0963f, 37.9488f, .20977776f, .21952133f, .6582254f),
            new Medida("Grupo_Tintas/Painel_OpcoesTintas/Btn_Verde", -51.5f, 8.2f, 189.0963f, 37.9488f, .21104145f, .22241698f, .6540153f),
            new Medida("Grupo_Tintas/Painel_OpcoesTintas/Btn_Rosa", 51.2f, 7.8f, 189.0963f, 37.9488f, .20190047f, .22718036f, .5893103f),
            new Medida("Grupo_Padroes", 14, -356.27f, 1250, 500, 1, .63508594f, 1),
            new Medida("Grupo_Padroes/Btn_Padroes", 752, 52, 415.13f, 431.697f, 1.0265f, 1.7707125f, 1.0265f),
            new Medida("Grupo_Padroes/Painel_OpcoesPadroes", -28.140068f, 52.172333f, -883.11f, -68.30298f, 2.602416f, .9764881f, 1.044669f, true),
            new Medida("Grupo_Padroes/Painel_OpcoesPadroes/Btn_Flores", -104, 1, 42.2938f, 83.196f, 2.0304296f, 8.161851f, 1),
            new Medida("Grupo_Padroes/Painel_OpcoesPadroes/Btn_Estrelas", 4, 1, 219.566f, 251.714f, .39310652f, 1.60875f, 1),
            new Medida("Grupo_Padroes/Painel_OpcoesPadroes/Btn_Lua", 116, 6, 217.216f, 237.41f, .41248f, 1.5951563f, 1)
        };
        foreach (Medida medida in medidas)
            if (!(area.Find(medida.caminho) is RectTransform))
            {
                Erro("Não encontrei " + medida.caminho + "; nada foi restaurado.");
                return;
            }
        Undo.IncrementCurrentGroup();
        int grupo = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Restaurar visual da bancada");
        foreach (Medida medida in medidas)
        {
            RectTransform rect = (RectTransform)area.Find(medida.caminho);
            Undo.RecordObject(rect, "Restaurar posição da bancada");
            rect.anchorMin = medida.esticado ? Vector2.zero : new Vector2(.5f, .5f);
            rect.anchorMax = medida.esticado ? Vector2.one : new Vector2(.5f, .5f);
            rect.pivot = new Vector2(.5f, .5f);
            rect.sizeDelta = medida.tamanho;
            rect.anchoredPosition = medida.posicao;
            rect.localScale = medida.escala;
        }
        EditorSceneManager.MarkSceneDirty(area.gameObject.scene);
        Undo.CollapseUndoOperations(grupo);
        Debug.Log("[Festival] Visual anterior das opções da bancada restaurado. Confira e salve a cena.");
    }

    private struct Medida
    {
        public readonly string caminho;
        public readonly Vector2 posicao, tamanho;
        public readonly Vector3 escala;
        public readonly bool esticado;

        public Medida(string caminho, float x, float y, float largura, float altura,
            float escalaX, float escalaY, float escalaZ, bool esticado = false)
        {
            this.caminho = caminho;
            posicao = new Vector2(x, y);
            tamanho = new Vector2(largura, altura);
            escala = new Vector3(escalaX, escalaY, escalaZ);
            this.esticado = esticado;
        }
    }

    private static void Vincular(Button botao, Object alvo, string metodo, UnityAction acao)
    {
        Undo.RecordObject(botao, "Atualizar ação do botão");
        for (int i = botao.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
            if (botao.onClick.GetPersistentTarget(i) == alvo && botao.onClick.GetPersistentMethodName(i) == metodo)
                UnityEventTools.RemovePersistentListener(botao.onClick, i);
        UnityEventTools.AddPersistentListener(botao.onClick, acao);
        EditorUtility.SetDirty(botao);
    }

    private static void Reparentar(Transform objeto, Transform pai)
    {
        Undo.SetTransformParent(objeto, pai, "Reorganizar interface");
    }

    private static void Posicionar(RectTransform rect, Vector2 ancora, Vector2 posicao, Vector2 tamanho)
    {
        Undo.RecordObject(rect, "Posicionar interface");
        rect.anchorMin = rect.anchorMax = ancora;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = posicao;
        rect.sizeDelta = tamanho;
        rect.localScale = Vector3.one;
    }

    private static void Esticar(RectTransform rect)
    {
        Undo.RecordObject(rect, "Ajustar área da interface");
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        rect.localScale = Vector3.one;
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

    private static GameObject CriarPainel(string nome, Transform pai, Sprite moldura)
    {
        GameObject painel = CriarImagem(nome, pai, moldura, Color.white);
        painel.GetComponent<Image>().preserveAspect = true;
        Posicionar((RectTransform)painel.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(850, 600));
        return painel;
    }

    private static void CriarBotao(string nome, Transform pai, string texto, Sprite sprite, Vector2 posicao, UnityAction acao)
    {
        GameObject objeto = CriarImagem(nome, pai, sprite, Color.white);
        objeto.GetComponent<Image>().type = Image.Type.Sliced;
        Posicionar((RectTransform)objeto.transform, new Vector2(0.5f, 0.5f), posicao, new Vector2(320, 64));
        Button botao = objeto.AddComponent<Button>();
        UnityEventTools.AddPersistentListener(botao.onClick, acao);
        if (!string.IsNullOrEmpty(texto)) CriarTexto("Texto", objeto.transform, texto, Vector2.zero, new Vector2(300, 55), 28);
    }

    private static void Estilizar(Button botao, Sprite sprite)
    {
        Image imagem = botao.GetComponent<Image>();
        if (imagem == null) return;
        Undo.RecordObject(imagem, "Estilizar botão");
        imagem.sprite = sprite;
        imagem.type = Image.Type.Sliced;
        imagem.preserveAspect = false;
        imagem.color = Color.white;
    }

    private static void CriarTexto(string nome, Transform pai, string conteudo, Vector2 posicao, Vector2 tamanho, int fonte)
    {
        GameObject objeto = new GameObject(nome, typeof(RectTransform), typeof(TextMeshProUGUI));
        Undo.RegisterCreatedObjectUndo(objeto, "Criar " + nome);
        objeto.transform.SetParent(pai, false);
        objeto.layer = LayerMask.NameToLayer("UI");
        Posicionar((RectTransform)objeto.transform, new Vector2(0.5f, 0.5f), posicao, tamanho);
        TextMeshProUGUI texto = objeto.GetComponent<TextMeshProUGUI>();
        texto.text = conteudo;
        texto.fontSize = fonte;
        texto.color = new Color32(90, 40, 30, 255);
        texto.alignment = TextAlignmentOptions.Center;
        texto.raycastTarget = false;
    }

    private static Sprite CarregarMaior(string caminho)
    {
        Sprite maior = null;
        foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath(caminho))
            if (asset is Sprite sprite && (maior == null || sprite.rect.width * sprite.rect.height > maior.rect.width * maior.rect.height))
                maior = sprite;
        return maior;
    }

    private static void Erro(string mensagem)
    {
        Debug.LogError("[Festival] " + mensagem);
        EditorUtility.DisplayDialog("Reorganizar interface", mensagem, "OK");
    }
}
#endif
