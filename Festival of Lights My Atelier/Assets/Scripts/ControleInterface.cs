using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Controla as janelas compartilhadas e a pausa sem alterar o progresso.</summary>
public class ControleInterface : MonoBehaviour
{
    public GameObject camadaJanelas;
    public GameObject janelaPausa;
    public GameObject janelaConfiguracoes;
    public GameObject janelaInstrucoes;
    public GameObject janelaConfirmacao;
    public GameObject janelaPedido;
    public GameObject botaoPedido;
    public MenuInicial menuInicial;
    public ControleEntrega entrega;

    private enum Janela { Nenhuma, Pausa, Configuracoes, Instrucoes, Confirmacao, Pedido }
    private Janela atual;
    private bool origemPausa;
    private bool pausado;
    private float escalaAnterior;
    private GameManager gerenciador;

    private void Start()
    {
        gerenciador = GameManager.Instance;
        if (gerenciador == null || camadaJanelas == null || janelaPausa == null ||
            janelaConfiguracoes == null || janelaInstrucoes == null || janelaConfirmacao == null ||
            janelaPedido == null || botaoPedido == null || menuInicial == null || entrega == null)
        {
            Debug.LogError("[Festival] Configure todas as referências do controle de interface.", this);
            enabled = false;
            return;
        }
        gerenciador.onStateChanged += AtualizarEstado;
        AtualizarEstado(gerenciador.currentState);
    }

    private void OnDestroy()
    {
        if (gerenciador != null) gerenciador.onStateChanged -= AtualizarEstado;
        RetomarTempo();
    }

    private void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;
        if (atual != Janela.Nenhuma) FecharJanela();
        else if (entrega.painelResultado != null && entrega.painelResultado.activeInHierarchy)
            entrega.Continuar();
        else if (gerenciador.currentState == GameState.Atelier || gerenciador.currentState == GameState.Customization ||
            gerenciador.currentState == GameState.FestivalFinal)
            AbrirPausa();
    }

    public void AbrirPausa()
    {
        if (gerenciador.currentState != GameState.Atelier && gerenciador.currentState != GameState.Customization &&
            gerenciador.currentState != GameState.FestivalFinal) return;
        if (!pausado)
        {
            escalaAnterior = Time.timeScale;
            Time.timeScale = 0f;
            pausado = true;
        }
        Mostrar(Janela.Pausa);
        TocarSom(true, false);
    }

    public void AbrirConfiguracoes()
    {
        origemPausa = pausado;
        Mostrar(Janela.Configuracoes);
    }

    public void AbrirInstrucoes()
    {
        origemPausa = pausado;
        Mostrar(Janela.Instrucoes);
    }

    public void AbrirConfirmacao()
    {
        Mostrar(Janela.Confirmacao);
    }

    public void AbrirPedido()
    {
        if (gerenciador.currentState != GameState.Customization) return;
        Mostrar(Janela.Pedido);
        TocarSom(true, true);
    }

    public void FecharJanela()
    {
        Janela anterior = atual;
        if (atual == Janela.Confirmacao ||
            ((atual == Janela.Configuracoes || atual == Janela.Instrucoes) && origemPausa))
            Mostrar(Janela.Pausa);
        else
        {
            Mostrar(Janela.Nenhuma);
            RetomarTempo();
        }
        if (anterior == Janela.Pausa || anterior == Janela.Pedido)
            TocarSom(false, anterior == Janela.Pedido);
        else if (ControleAudio.Instance != null)
            ControleAudio.Instance.TocarClique();
    }

    public void VoltarAoMenu()
    {
        Mostrar(Janela.Nenhuma);
        RetomarTempo();
        menuInicial.VoltarAoMenu();
    }

    private void AtualizarEstado(GameState estado)
    {
        Mostrar(Janela.Nenhuma);
        RetomarTempo();
        botaoPedido.SetActive(estado == GameState.Customization);
    }

    private void Mostrar(Janela janela)
    {
        atual = janela;
        janelaPausa.SetActive(janela == Janela.Pausa);
        janelaConfiguracoes.SetActive(janela == Janela.Configuracoes);
        janelaInstrucoes.SetActive(janela == Janela.Instrucoes);
        janelaConfirmacao.SetActive(janela == Janela.Confirmacao);
        janelaPedido.SetActive(janela == Janela.Pedido);
        camadaJanelas.SetActive(janela != Janela.Nenhuma);
    }

    private void RetomarTempo()
    {
        if (!pausado) return;
        Time.timeScale = escalaAnterior;
        pausado = false;
    }

    private static void TocarSom(bool abrir, bool cartao)
    {
        ControleAudio audio = ControleAudio.Instance;
        if (audio == null) return;
        audio.TocarEfeito(cartao
            ? (abrir ? audio.somAbrirCartao : audio.somFecharCartao)
            : (abrir ? audio.somAbrirMenu : audio.somFecharMenu));
    }
}
