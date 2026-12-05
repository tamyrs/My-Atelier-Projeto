using UnityEngine;

/// <summary>Move suavemente uma lanterna decorativa para cima.</summary>
public class LanternaFlutuante : MonoBehaviour
{
    public float velocidade = 35f;
    public float altura = 600f;
    private RectTransform retangulo;
    private Vector2 inicio;

    private void Awake()
    {
        retangulo = GetComponent<RectTransform>();
        inicio = retangulo.anchoredPosition;
    }

    private void OnEnable()
    {
        if (retangulo != null) retangulo.anchoredPosition = inicio;
    }

    private void Update()
    {
        Vector2 posicao = retangulo.anchoredPosition;
        posicao.y += velocidade * Time.deltaTime;
        if (posicao.y > inicio.y + altura) posicao.y = inicio.y;
        retangulo.anchoredPosition = posicao;
    }
}
