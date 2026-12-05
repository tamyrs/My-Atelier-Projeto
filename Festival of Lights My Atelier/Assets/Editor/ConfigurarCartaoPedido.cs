#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>Reutiliza no cartão as estampas já configuradas na bancada.</summary>
public static class ConfigurarCartaoPedido
{
    [MenuItem("Festival/Configurar cartão de pedido")]
    public static void Configurar()
    {
        ControleCartaoPedido cartao = Object.FindFirstObjectByType<ControleCartaoPedido>(FindObjectsInactive.Include);
        SelecaoPadrao padroes = Object.FindFirstObjectByType<SelecaoPadrao>(FindObjectsInactive.Include);
        if (cartao == null || padroes == null || cartao.imagemFormato == null || cartao.imagemCor == null ||
            cartao.imagemEstampa == null || padroes.estampaFlores == null ||
            padroes.estampaEstrelas == null || padroes.estampaLua == null)
        {
            const string mensagem = "Confira o cartão e as três estampas da bancada na cena antes de configurar.";
            Debug.LogError("[Festival] " + mensagem);
            EditorUtility.DisplayDialog("Configurar cartão", mensagem, "OK");
            return;
        }

        Undo.IncrementCurrentGroup();
        int grupo = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Configurar cartão de pedido");
        Undo.RecordObject(cartao, "Conectar estampas do cartão");
        cartao.estampaFlores = padroes.estampaFlores;
        cartao.estampaEstrelas = padroes.estampaEstrelas;
        cartao.estampaLua = padroes.estampaLua;
        EditorUtility.SetDirty(cartao);
        EditorSceneManager.MarkSceneDirty(cartao.gameObject.scene);
        Undo.CollapseUndoOperations(grupo);
        Debug.Log("[Festival] Estampas do cartão configuradas. Salve a cena.");
    }
}
#endif
