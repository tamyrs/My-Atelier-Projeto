#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>Fecha inicialmente os painéis de opções da bancada.</summary>
public static class ConfigurarBancada
{
    [MenuItem("Festival/Configurar bancada")]
    public static void Configurar()
    {
        HoverLanternas[] grupos = Object.FindObjectsByType<HoverLanternas>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        if (grupos.Length == 0)
        {
            Debug.LogError("[Festival] Não encontrei os grupos de opções da bancada.");
            EditorUtility.DisplayDialog("Configurar bancada", "Não encontrei os grupos de opções da bancada.", "OK");
            return;
        }
        foreach (HoverLanternas grupo in grupos)
        {
            if (grupo.painelOpcoes == null)
            {
                Debug.LogError("[Festival] Há um grupo sem painel de opções.", grupo);
                EditorUtility.DisplayDialog("Configurar bancada", "Há um grupo sem painel de opções.", "OK");
                return;
            }
        }
        Undo.IncrementCurrentGroup();
        int undo = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Configurar bancada");
        foreach (HoverLanternas grupo in grupos)
        {
            Undo.RecordObject(grupo.painelOpcoes, "Fechar opções da bancada");
            grupo.painelOpcoes.SetActive(false);
            EditorSceneManager.MarkSceneDirty(grupo.gameObject.scene);
        }
        Undo.CollapseUndoOperations(undo);
        Debug.Log("[Festival] Opções da bancada configuradas. Salve a cena.");
    }
}
#endif
