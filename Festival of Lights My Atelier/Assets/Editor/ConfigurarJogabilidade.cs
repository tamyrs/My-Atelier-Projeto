#if UNITY_EDITOR
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Conecta a indicação de escolhas sem reconstruir a bancada.</summary>
public static class ConfigurarJogabilidade
{
    [MenuItem("Festival/Configurar jogabilidade")]
    public static void Configurar()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("Configurar jogabilidade", "Saia do Play Mode antes de configurar a cena.", "OK");
            return;
        }
        ControleEntrega entrega = Object.FindFirstObjectByType<ControleEntrega>(FindObjectsInactive.Include);
        GameManager gerenciador = Object.FindFirstObjectByType<GameManager>(FindObjectsInactive.Include);
        if (entrega == null || entrega.painelBancada == null || gerenciador == null)
        {
            Debug.LogError("[Festival] Não encontrei o controle de entrega, a bancada ou o GameManager.");
            return;
        }
        Transform objetoBotao = entrega.painelBancada.transform.Find("btnEntregar");
        Button botao = objetoBotao != null ? objetoBotao.GetComponent<Button>() : null;
        if (botao == null || (entrega.botaoEntregar != null && entrega.botaoEntregar != botao))
        {
            Debug.LogError("[Festival] Confira o botão Entregar da bancada; nenhuma alteração foi feita.");
            return;
        }
        Transform existente = objetoBotao.Find("Texto_Faltando");
        TMP_Text texto = entrega.textoFaltando;
        if (texto == null && existente != null)
        {
            texto = existente.GetComponent<TMP_Text>();
            if (texto == null)
            {
                Debug.LogError("[Festival] Texto_Faltando já existe, mas não possui componente de texto.");
                return;
            }
        }

        Undo.IncrementCurrentGroup();
        int grupo = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Configurar jogabilidade");
        if (texto == null)
        {
            GameObject objeto = new GameObject("Texto_Faltando", typeof(RectTransform));
            Undo.RegisterCreatedObjectUndo(objeto, "Criar indicação de escolhas");
            objeto.transform.SetParent(objetoBotao, false);
            objeto.layer = LayerMask.NameToLayer("UI");
            RectTransform rect = objeto.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(0, 76);
            rect.sizeDelta = new Vector2(650, 50);
            TextMeshProUGUI criado = objeto.AddComponent<TextMeshProUGUI>();
            criado.fontSize = 26;
            criado.alignment = TextAlignmentOptions.Center;
            criado.color = new Color32(90, 40, 30, 255);
            criado.raycastTarget = false;
            criado.text = "Falta escolher: formato, cor, estampa";
            texto = criado;
        }
        Undo.RecordObject(entrega, "Conectar indicação e botão");
        entrega.botaoEntregar = botao;
        entrega.textoFaltando = texto;
        EditorUtility.SetDirty(entrega);
        Undo.RecordObject(botao, "Desativar entrega até completar as escolhas");
        botao.interactable = false;
        EditorUtility.SetDirty(botao);
        Undo.RecordObject(gerenciador, "Definir meta opcional");
        gerenciador.targetCoins = 280;
        EditorUtility.SetDirty(gerenciador);
        EditorSceneManager.MarkSceneDirty(entrega.gameObject.scene);
        Undo.CollapseUndoOperations(grupo);
        Debug.Log("[Festival] Jogabilidade configurada. Confira a posição da indicação e salve a cena.");
    }
}
#endif
