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
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("Configurar áudio", "Saia do Play Mode antes de configurar a cena.", "OK");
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
        ControleAudio[] controles = Object.FindObjectsByType<ControleAudio>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        if (controles.Length > 1)
        {
            Debug.LogError("[Festival] Há mais de um ControleAudio. Mantenha apenas um antes de configurar.");
            EditorUtility.DisplayDialog("Configurar áudio", "Há mais de um ControleAudio na cena. Nada foi alterado.", "OK");
            return;
        }
        Undo.IncrementCurrentGroup();
        int grupo = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Configurar áudio");
        ControleAudio controle;
        if (controles.Length == 0)
        {
            GameObject objeto = new GameObject("ControleAudio");
            Undo.RegisterCreatedObjectUndo(objeto, "Criar controle de áudio");
            controle = Undo.AddComponent<ControleAudio>(objeto);
        }
        else controle = controles[0];
        Undo.RecordObject(controle, "Configurar controle de áudio");
        if (controle.musica == null) controle.musica = Undo.AddComponent<AudioSource>(controle.gameObject);
        if (controle.efeitos == null) controle.efeitos = Undo.AddComponent<AudioSource>(controle.gameObject);
        Undo.RecordObject(controle.musica, "Configurar música");
        Undo.RecordObject(controle.efeitos, "Configurar efeitos");
        controle.musica.playOnAwake = false;
        controle.musica.loop = true;
        controle.musica.volume = 0.35f;
        controle.efeitos.playOnAwake = false;
        const string musicaPreferida = "Assets/Audio/Musica/559832__migfus20__cute-music.mp3";
        const string musicaAlternativa = "Assets/Audio/Musica/bluebonnet_in_b_major_looped.ogg";
        string caminhoMusica = AssetDatabase.LoadAssetAtPath<AudioClip>(musicaPreferida) != null ? musicaPreferida : musicaAlternativa;
        AudioClip faixa = AssetDatabase.LoadAssetAtPath<AudioClip>(caminhoMusica);
        if (faixa != null)
        {
            AudioImporter importer = AssetImporter.GetAtPath(caminhoMusica) as AudioImporter;
            if (importer != null && importer.defaultSampleSettings.loadType != AudioClipLoadType.Streaming)
            {
                Undo.RecordObject(importer, "Configurar streaming");
                AudioImporterSampleSettings configuracao = importer.defaultSampleSettings;
                configuracao.loadType = AudioClipLoadType.Streaming;
                importer.defaultSampleSettings = configuracao;
                importer.SaveAndReimport();
                faixa = AssetDatabase.LoadAssetAtPath<AudioClip>(caminhoMusica);
            }
            AudioClip alternativa = AssetDatabase.LoadAssetAtPath<AudioClip>(musicaAlternativa);
            if (controle.musicaMenu == null || controle.musicaMenu == alternativa)
                controle.musicaMenu = faixa;
            if (caminhoMusica == musicaAlternativa)
                Debug.Log("[Festival] Usando Bluebonnet; Cute Music ainda não está no projeto.");
        }
        else Debug.LogWarning("[Festival] Músicas não encontradas: " + musicaPreferida + " ou " + musicaAlternativa);
        EditorUtility.SetDirty(controle);
        ControleHUD hudCena = Object.FindFirstObjectByType<ControleHUD>(FindObjectsInactive.Include);
        MenuInicial menuCena = Object.FindFirstObjectByType<MenuInicial>(FindObjectsInactive.Include);
        if (!MontarControlesAudio.Configurar(hudCena, menuCena))
            EditorUtility.DisplayDialog("Configurar áudio", "Não foi possível montar os controles. Confira o Console.", "OK");
        ConectarEfeitos(controle);
        foreach (Button botao in canvas.GetComponentsInChildren<Button>(true))
        {
            for (int i = botao.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
            {
                if (botao.onClick.GetPersistentTarget(i) == controle &&
                    botao.onClick.GetPersistentMethodName(i) == nameof(ControleAudio.TocarClique))
                {
                    Undo.RecordObject(botao, "Remover clique antigo");
                    UnityEventTools.RemovePersistentListener(botao.onClick, i);
                    EditorUtility.SetDirty(botao);
                }
                else if ((botao.name == "Fundo_Clique" || botao.name == "btnFecharCartao") &&
                    botao.onClick.GetPersistentTarget(i) is ControleHUD hud &&
                    botao.onClick.GetPersistentMethodName(i) == nameof(ControleHUD.FecharTudo))
                {
                    Undo.RecordObject(botao, "Atualizar fechamento do HUD");
                    UnityEventTools.RemovePersistentListener(botao.onClick, i);
                    UnityEventTools.AddPersistentListener(botao.onClick, new UnityAction(hud.FecharPeloUsuario));
                    EditorUtility.SetDirty(botao);
                }
            }
        }
        EditorSceneManager.MarkSceneDirty(canvas.gameObject.scene);
        Undo.CollapseUndoOperations(grupo);
        Selection.activeGameObject = controle.gameObject;
        Debug.Log("[Festival] Áudio preparado. Confira os clipes no Inspector e salve a cena.");
    }

    private static void ConectarEfeitos(ControleAudio controle)
    {
        string[,] efeitos =
        {
            { "somClique", "click-a.ogg" }, { "somPassarMouse", "click-b.ogg" },
            { "somAbrirMenu", "switch-a.ogg" }, { "somFecharMenu", "switch-b.ogg" },
            { "somAbrirCartao", "tap-a.ogg" }, { "somFecharCartao", "tap-b.ogg" },
            { "somFormato", "click-b.ogg" }, { "somTinta", "tap-a.ogg" }, { "somEstampa", "switch-a.ogg" },
            { "somAcerto", "Upper01.aif" }, { "somErro", "Downer01.aif" }, { "somMoedas", "Coin01.aif" },
            { "somNovoPedido", "tap-b.ogg" }, { "somFestival", "Rise07.aif" }
        };
        SerializedObject serializado = new SerializedObject(controle);
        for (int i = 0; i < efeitos.GetLength(0); i++)
        {
            SerializedProperty campo = serializado.FindProperty(efeitos[i, 0]);
            if (campo.objectReferenceValue != null) continue;
            string caminho = "Assets/Audio/Efeitos/" + efeitos[i, 1];
            AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(caminho);
            if (clip == null) Debug.LogWarning("[Festival] Efeito não encontrado: " + caminho);
            else campo.objectReferenceValue = clip;
        }
        serializado.ApplyModifiedProperties();
    }
}
#endif
