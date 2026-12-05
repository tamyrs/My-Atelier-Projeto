#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>Prepara fontes de áudio e liga os botões sem substituir ações existentes.</summary>
public static class ConfigurarAudio
{
    [MenuItem("Festival/Configurar áudio")]
    public static void Configurar()
    {
        if (Object.FindFirstObjectByType<ControleAudio>(FindObjectsInactive.Include) != null)
        {
            EditorUtility.DisplayDialog("Configurar áudio", "Já existe um ControleAudio. Nada foi alterado.", "OK");
            return;
        }
        Canvas canvas = null;
        foreach (Canvas item in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (item.name == "Canvas") { canvas = item; break; }
        if (canvas == null)
        {
            Debug.LogError("[Festival] Não encontrei o Canvas para configurar o áudio.");
            return;
        }
        Undo.IncrementCurrentGroup();
        int grupo = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Configurar áudio");
        GameObject objeto = new GameObject("ControleAudio");
        Undo.RegisterCreatedObjectUndo(objeto, "Criar controle de áudio");
        ControleAudio controle = objeto.AddComponent<ControleAudio>();
        AudioSource musica = objeto.AddComponent<AudioSource>();
        AudioSource efeitos = objeto.AddComponent<AudioSource>();
        musica.playOnAwake = false;
        efeitos.playOnAwake = false;
        controle.musica = musica;
        controle.efeitos = efeitos;
        foreach (Button botao in canvas.GetComponentsInChildren<Button>(true))
        {
            Undo.RecordObject(botao, "Adicionar som ao botão");
            UnityEventTools.AddPersistentListener(botao.onClick, new UnityAction(controle.TocarClique));
            EditorUtility.SetDirty(botao);
        }
        EditorSceneManager.MarkSceneDirty(canvas.gameObject.scene);
        Undo.CollapseUndoOperations(grupo);
        Selection.activeGameObject = objeto;
        Debug.Log("[Festival] Áudio preparado. Atribua as músicas e efeitos no Inspector e salve a cena.");
    }
}
#endif
