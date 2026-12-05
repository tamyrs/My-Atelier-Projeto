#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Adiciona animação aos botões existentes, inclusive aos painéis fechados.</summary>
public static class ConfigurarAnimacaoBotoes
{
    [MenuItem("Festival/Configurar animação dos botões")]
    public static void Configurar()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("Animação dos botões", "Saia do Play Mode antes de configurar a cena.", "OK");
            return;
        }

        Button[] botoes = Object.FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        if (botoes.Length == 0)
        {
            Debug.LogError("[Festival] Não encontrei botões na cena.");
            return;
        }

        Undo.IncrementCurrentGroup();
        int grupo = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Configurar animação dos botões");
        int adicionados = 0;
        foreach (Button botao in botoes)
        {
            if (botao.GetComponent<AnimacaoBotao>() != null) continue;
            AnimacaoBotao animacao = Undo.AddComponent<AnimacaoBotao>(botao.gameObject);
            animacao.ConfigurarPadrao();
            EditorUtility.SetDirty(animacao);
            EditorSceneManager.MarkSceneDirty(botao.gameObject.scene);
            adicionados++;
        }
        Undo.CollapseUndoOperations(grupo);
        Debug.Log("[Festival] Animação adicionada a " + adicionados + " botões. Salve a cena.");
    }
}
#endif
