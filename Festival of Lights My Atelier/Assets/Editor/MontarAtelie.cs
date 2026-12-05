#if UNITY_EDITOR
using System;
using System.IO;
using System.Text;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Object = UnityEngine.Object;

/// <summary>Monta os elementos visuais do ateliê sem substituir o painel.</summary>
public static class MontarAtelie
{
    private const string PastaSprites = "Assets/Sprites";
    private const string GrupoGerado = "Atelie_Gerado";

    [MenuItem("Festival/Montar ateliê")]
    public static void Montar()
    {
        Canvas canvas = null;
        foreach (Canvas encontrado in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (encontrado.name == "Canvas")
            {
                canvas = encontrado;
                break;
            }
        }

        if (canvas == null) { Erro("Não encontrei o objeto Canvas. Abra a cena do jogo."); return; }
        Transform atelie = canvas.transform.Find("Painel_Atelie");
        if (atelie == null) { Erro("Não encontrei Canvas/Painel_Atelie."); return; }

        ControleEntrega entrega = Object.FindFirstObjectByType<ControleEntrega>(FindObjectsInactive.Include);
        if (entrega == null) { Erro("Não encontrei ControleEntrega. Rode primeiro Festival > Montar tela de resultado."); return; }

        Sprite fundo = CarregarSprite("Ateliê Aconchegante de Lanternas Sakura.png");
        if (fundo == null)
        {
            Debug.LogWarning("[Festival] Arte principal do ateliê não encontrada; usando cenario_atelie.png.");
            fundo = CarregarSprite("cenario_atelie.png");
        }
        Sprite cliente = CarregarSprite("gato_pensativo.png");
        Sprite cartao = CarregarSprite("IMG_3333.PNG", maiorSprite: true);
        Sprite botao = CarregarSprite("botao_bancada.png");

        if (fundo == null || cliente == null || cartao == null || botao == null)
        {
            Erro("Faltam sprites do ateliê. Confira o fundo, gato_pensativo, IMG_3333 e botao_bancada em Assets/Sprites.");
            return;
        }

        Undo.IncrementCurrentGroup();
        int grupoUndo = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Montar ateliê");

        // Só o grupo desta ferramenta e o botão de bancada são recriados.
        Transform grupoAntigo = atelie.Find(GrupoGerado);
        if (grupoAntigo != null) Undo.DestroyObjectImmediate(grupoAntigo.gameObject);
        Transform botaoAntigo = atelie.Find("btnIrBancada");
        if (botaoAntigo != null) Undo.DestroyObjectImmediate(botaoAntigo.gameObject);

        GameObject grupo = new GameObject(GrupoGerado, typeof(RectTransform));
        Undo.RegisterCreatedObjectUndo(grupo, "Criar elementos do ateliê");
        grupo.transform.SetParent(atelie, false);
        grupo.transform.SetAsFirstSibling();
        Esticar(grupo.GetComponent<RectTransform>());

        GameObject imagemFundo = CriarImagem("Imagem_Fundo", grupo.transform, fundo);
        Esticar(imagemFundo.GetComponent<RectTransform>());

        GameObject imagemCliente = CriarImagem("Imagem_Cliente", grupo.transform, cliente);
        Posicionar(imagemCliente, -490, -50, 500, 650);
        imagemCliente.GetComponent<Image>().preserveAspect = true;

        GameObject imagemCartao = CriarImagem("Imagem_Cartao", grupo.transform, cartao);
        Posicionar(imagemCartao, 300, 100, 800, 800 * cartao.rect.height / cartao.rect.width);
        imagemCartao.GetComponent<Image>().preserveAspect = true;

        GameObject objetoTexto = new GameObject("Texto_Pedido", typeof(RectTransform));
        Undo.RegisterCreatedObjectUndo(objetoTexto, "Criar texto do pedido");
        objetoTexto.transform.SetParent(imagemCartao.transform, false);
        TextMeshProUGUI texto = objetoTexto.AddComponent<TextMeshProUGUI>();
        texto.text = "Aguardando pedido...";
        texto.fontSize = 40;
        texto.fontStyle = FontStyles.Bold;
        texto.alignment = TextAlignmentOptions.Center;
        texto.color = new Color32(90, 40, 30, 255);
        texto.raycastTarget = false;
        Posicionar(objetoTexto, 0, 0, 680, 260);

        GameObject objetoBotao = CriarImagem("btnIrBancada", atelie, botao);
        Posicionar(objetoBotao, 0, -380, 320, 95);
        Image imagemBotao = objetoBotao.GetComponent<Image>();
        imagemBotao.preserveAspect = true;
        imagemBotao.raycastTarget = true;
        Button btnIrBancada = objetoBotao.AddComponent<Button>();
        UnityEventTools.AddPersistentListener(btnIrBancada.onClick, new UnityAction(entrega.IrParaBancada));

        ControleAtelie controle = atelie.GetComponent<ControleAtelie>();
        if (controle == null)
            controle = Undo.AddComponent<ControleAtelie>(atelie.gameObject);
        Undo.RecordObject(controle, "Configurar pedido do ateliê");
        controle.textoPedido = texto;
        EditorUtility.SetDirty(controle);

        Undo.RecordObject(atelie.gameObject, "Desligar painel do ateliê");
        atelie.gameObject.SetActive(false);
        EditorSceneManager.MarkSceneDirty(atelie.gameObject.scene);
        Selection.activeGameObject = atelie.gameObject;
        Undo.CollapseUndoOperations(grupoUndo);
        Debug.Log("[Festival] Ateliê montado. Salve a cena com Ctrl+S.");
    }

    private static GameObject CriarImagem(string nome, Transform pai, Sprite sprite)
    {
        GameObject objeto = new GameObject(nome, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        Undo.RegisterCreatedObjectUndo(objeto, "Criar " + nome);
        objeto.transform.SetParent(pai, false);
        objeto.layer = LayerMask.NameToLayer("UI");
        Image imagem = objeto.GetComponent<Image>();
        imagem.sprite = sprite;
        imagem.raycastTarget = false;
        return objeto;
    }

    private static void Posicionar(GameObject objeto, float x, float y, float largura, float altura)
    {
        RectTransform rt = objeto.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(x, y);
        rt.sizeDelta = new Vector2(largura, altura);
    }

    private static void Esticar(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    private static Sprite CarregarSprite(string nome, bool maiorSprite = false)
    {
        // Normaliza acentos compostos ou decompostos no nome do arquivo.
        string nomeNormalizado = nome.Normalize(NormalizationForm.FormC);
        foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { PastaSprites }))
        {
            string caminho = AssetDatabase.GUIDToAssetPath(guid);
            if (!string.Equals(Path.GetFileName(caminho).Normalize(NormalizationForm.FormC),
                nomeNormalizado, StringComparison.OrdinalIgnoreCase))
                continue;

            Sprite maior = null;
            foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath(caminho))
            {
                if (!(asset is Sprite sprite)) continue;
                if (!maiorSprite) return sprite;
                if (maior == null || sprite.rect.width * sprite.rect.height > maior.rect.width * maior.rect.height)
                    maior = sprite;
            }
            return maior;
        }
        return null;
    }

    private static void Erro(string mensagem)
    {
        Debug.LogError("[Festival] " + mensagem);
        EditorUtility.DisplayDialog("Montar ateliê", mensagem, "OK");
    }
}
#endif
