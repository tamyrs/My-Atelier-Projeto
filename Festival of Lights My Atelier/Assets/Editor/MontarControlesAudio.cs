#if UNITY_EDITOR
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>Acrescenta controles de áudio ao menu inicial e à placa do HUD.</summary>
public static class MontarControlesAudio
{
    public static bool Configurar(ControleHUD hud, MenuInicial menu)
    {
        ControleInterface interfaceUI = Object.FindFirstObjectByType<ControleInterface>(FindObjectsInactive.Include);
        if (interfaceUI != null && interfaceUI.janelaConfiguracoes != null &&
            interfaceUI.janelaConfiguracoes.GetComponentInChildren<ControlesAudioUI>(true) != null)
            return true;
        if (hud == null || hud.placaMenu == null || menu == null || menu.painelMenu == null)
        {
            Debug.LogError("[Festival] Execute Redesenhar HUD antes de configurar os controles de áudio.");
            return false;
        }
        Transform placa = hud.placaMenu.transform;
        Transform botaoPedido = placa.Find("btnVerPedido");
        Transform botaoMenu = placa.Find("btnMenuInicialHUD");
        if (botaoMenu == null) botaoMenu = placa.Find("btnMenuInicial");
        if (botaoPedido == null || botaoMenu == null || hud.textoMoedas == null || hud.textoProgressoPedidos == null)
        {
            Debug.LogError("[Festival] A placa do HUD está incompleta; os controles de áudio não foram alterados.");
            return false;
        }
        Sprite sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        if (sprite == null)
        {
            Debug.LogError("[Festival] Não encontrei o sprite de interface necessário aos controles de áudio.");
            return false;
        }

        if (placa.Find("Controles_Audio") == null)
        {
            RectTransform rect = (RectTransform)placa;
            Undo.RecordObject(rect, "Ampliar placa do HUD");
            rect.sizeDelta = new Vector2(650, 410);
            Reposicionar(hud.textoMoedas.transform, new Vector2(35, 135));
            Transform moeda = placa.Find("Imagem_moeda");
            if (moeda != null) Reposicionar(moeda, new Vector2(-105, 135));
            Reposicionar(hud.textoProgressoPedidos.transform, new Vector2(0, 90));
            Reposicionar(botaoPedido, new Vector2(0, 40));
            Reposicionar(botaoMenu, new Vector2(0, -10));
            CriarControles(placa, new Vector2(0, -100), sprite, false);
        }
        if (menu.painelMenu.transform.Find("Controles_Audio") == null)
            CriarControles(menu.painelMenu.transform, new Vector2(250, 140), sprite, true);
        return true;
    }

    private static void CriarControles(Transform pai, Vector2 posicao, Sprite sprite, bool noMenu)
    {
        GameObject raiz = Criar("Controles_Audio", pai);
        RectTransform rect = (RectTransform)raiz.transform;
        if (noMenu)
        {
            Posicionar(rect, new Vector2(0, 0), posicao, new Vector2(460, 145));
            Image fundo = raiz.AddComponent<Image>();
            fundo.sprite = sprite;
            fundo.type = Image.Type.Sliced;
            fundo.color = new Color32(255, 222, 181, 240);
        }
        else Posicionar(rect, new Vector2(0.5f, 0.5f), posicao, new Vector2(450, 100));
        ControlesAudioUI ui = Undo.AddComponent<ControlesAudioUI>(raiz);
        Button musica = CriarBotao("btnMusica", raiz.transform, sprite, new Vector2(-105, 25), out TMP_Text textoMusica);
        Button efeitos = CriarBotao("btnEfeitos", raiz.transform, sprite, new Vector2(-105, -25), out TMP_Text textoEfeitos);
        Slider volumeMusica = CriarSlider("Volume_Musica", raiz.transform, sprite, new Vector2(115, 25));
        Slider volumeEfeitos = CriarSlider("Volume_Efeitos", raiz.transform, sprite, new Vector2(115, -25));
        ui.volumeMusica = volumeMusica;
        ui.volumeEfeitos = volumeEfeitos;
        ui.textoMusica = textoMusica;
        ui.textoEfeitos = textoEfeitos;
        UnityEventTools.AddPersistentListener(musica.onClick, new UnityAction(ui.AlternarMusica));
        UnityEventTools.AddPersistentListener(efeitos.onClick, new UnityAction(ui.AlternarEfeitos));
        UnityEventTools.AddPersistentListener(volumeMusica.onValueChanged, new UnityAction<float>(ui.AlterarVolumeMusica));
        UnityEventTools.AddPersistentListener(volumeEfeitos.onValueChanged, new UnityAction<float>(ui.AlterarVolumeEfeitos));
        EditorUtility.SetDirty(ui);
    }

    private static Button CriarBotao(string nome, Transform pai, Sprite sprite, Vector2 posicao, out TMP_Text texto)
    {
        GameObject objeto = Criar(nome, pai);
        Posicionar((RectTransform)objeto.transform, new Vector2(0.5f, 0.5f), posicao, new Vector2(210, 40));
        Image imagem = objeto.AddComponent<Image>();
        imagem.sprite = sprite;
        imagem.type = Image.Type.Sliced;
        imagem.color = new Color32(230, 154, 116, 255);
        Button botao = objeto.AddComponent<Button>();
        GameObject textoObjeto = Criar("Texto", objeto.transform);
        RectTransform textoRect = (RectTransform)textoObjeto.transform;
        textoRect.anchorMin = Vector2.zero;
        textoRect.anchorMax = Vector2.one;
        textoRect.offsetMin = textoRect.offsetMax = Vector2.zero;
        TextMeshProUGUI tmp = textoObjeto.AddComponent<TextMeshProUGUI>();
        tmp.fontSize = 22;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = new Color32(90, 40, 30, 255);
        tmp.raycastTarget = false;
        texto = tmp;
        return botao;
    }

    private static Slider CriarSlider(string nome, Transform pai, Sprite sprite, Vector2 posicao)
    {
        GameObject objeto = Criar(nome, pai);
        Posicionar((RectTransform)objeto.transform, new Vector2(0.5f, 0.5f), posicao, new Vector2(190, 32));
        Image fundo = objeto.AddComponent<Image>();
        fundo.sprite = sprite;
        fundo.type = Image.Type.Sliced;
        fundo.color = new Color32(125, 68, 46, 255);
        GameObject area = Criar("Area", objeto.transform);
        RectTransform areaRect = (RectTransform)area.transform;
        areaRect.anchorMin = Vector2.zero;
        areaRect.anchorMax = Vector2.one;
        areaRect.offsetMin = new Vector2(14, 4);
        areaRect.offsetMax = new Vector2(-14, -4);
        GameObject preenchimento = Criar("Preenchimento", area.transform);
        Image imagemPreenchimento = preenchimento.AddComponent<Image>();
        imagemPreenchimento.sprite = sprite;
        imagemPreenchimento.type = Image.Type.Sliced;
        imagemPreenchimento.color = new Color32(245, 194, 130, 255);
        RectTransform fill = (RectTransform)preenchimento.transform;
        fill.anchorMin = Vector2.zero;
        fill.anchorMax = Vector2.one;
        fill.offsetMin = fill.offsetMax = Vector2.zero;
        GameObject alca = Criar("Alca", area.transform);
        Image imagemAlca = alca.AddComponent<Image>();
        imagemAlca.sprite = sprite;
        imagemAlca.type = Image.Type.Sliced;
        imagemAlca.color = new Color32(255, 229, 193, 255);
        RectTransform handle = (RectTransform)alca.transform;
        handle.sizeDelta = new Vector2(24, 28);
        Slider slider = objeto.AddComponent<Slider>();
        slider.fillRect = fill;
        slider.handleRect = handle;
        slider.targetGraphic = imagemAlca;
        slider.minValue = 0;
        slider.maxValue = 1;
        return slider;
    }

    private static GameObject Criar(string nome, Transform pai)
    {
        GameObject objeto = new GameObject(nome, typeof(RectTransform));
        Undo.RegisterCreatedObjectUndo(objeto, "Criar " + nome);
        objeto.transform.SetParent(pai, false);
        objeto.layer = LayerMask.NameToLayer("UI");
        return objeto;
    }

    private static void Reposicionar(Transform objeto, Vector2 posicao)
    {
        RectTransform rect = (RectTransform)objeto;
        Undo.RecordObject(rect, "Reposicionar item da placa");
        rect.anchoredPosition = posicao;
    }

    private static void Posicionar(RectTransform rect, Vector2 ancora, Vector2 posicao, Vector2 tamanho)
    {
        rect.anchorMin = rect.anchorMax = ancora;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = posicao;
        rect.sizeDelta = tamanho;
    }
}
#endif
