
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

[Serializable]
public class ItemLoja
{
    public ProdutoLoja produto;
    public bool desativado;
    public bool animarAparecimento;
    public GameObject objetoLaboratorio;
    public GameObject objetoLaboratorio1;
    public GameObject objetoLaboratorio2;
    public GameObject objetoLaboratorio3;
    public GameObject objetoLaboratorio4;

}

public class GerenciadorLoja : MonoBehaviour
{
    [Header("Produtos disponíveis")]
    public ItemLoja[] itens;
    [SerializeField] private GameObject fliperama;
    [SerializeField] private ProdutoLoja mesaReunioes;

    [Header("Interface da loja")]
    public Transform content;
    public Button botaoProdutoPrefab;

    [Header("Dinheiro do jogador")]
    public PlayerWallet playerWallet;

    void Start()
    {
        AtualizarCatalogo();
    }

    void AtualizarCatalogo()
    {
        foreach (Transform filho in content)
        {
            Destroy(filho.gameObject);
        }

        foreach (ItemLoja item in itens)
        {
            if (item == null || item.desativado || item.produto == null) continue;
            if (item.produto == mesaReunioes && (fliperama == null || !fliperama.activeSelf)) continue;

            Button novoBotao = Instantiate(botaoProdutoPrefab, content);
            AtualizarBotao(item, novoBotao);

            novoBotao.onClick.AddListener(() => ComprarProduto(item, novoBotao));
        }
    }

    private void AtualizarBotao(ItemLoja item, Button botao)
    {
        bool comprado = item.objetoLaboratorio != null && item.objetoLaboratorio.activeSelf;
        botao.interactable = !comprado;

        TMP_Text texto = botao.GetComponentInChildren<TMP_Text>();
        if (texto == null)
            return;

        texto.text = item.produto.nome + " - " + item.produto.preco + " moedas";
        if (comprado)
            texto.fontStyle |= FontStyles.Strikethrough;
    }

    void ComprarProduto(ItemLoja item, Button botao)
    {
        if (item.objetoLaboratorio == null)
        {
            Debug.LogError("Objeto do laboratório não configurado!");
            return;
        }

        if (item.objetoLaboratorio.activeSelf)
        {
            Debug.Log("Este objeto já está ativo!");
            return;
        }

        if (playerWallet == null)
        {
            Debug.LogError("PlayerWallet não configurado!");
            return;
        }

        if (playerWallet.GastarDinheiro(item.produto.preco))
        {
            if (item.animarAparecimento)
                StartCoroutine(AnimacaoAparecimento.Executar(item.objetoLaboratorio));
            else
                item.objetoLaboratorio.SetActive(true);

            if (item.objetoLaboratorio1 != null)
                item.objetoLaboratorio1.SetActive(true);
            if (item.objetoLaboratorio2 != null)
                item.objetoLaboratorio2.SetActive(true);
            if (item.objetoLaboratorio3 != null)
                item.objetoLaboratorio3.SetActive(true);
            //item.objetoLaboratorio4.SetActive(true);
            AtualizarBotao(item, botao);
            if (item.objetoLaboratorio == fliperama)
            {
                AtualizarCatalogo();
                GetComponent<ShopUI>().MostrarAvisoMesa();
            }
            Debug.Log("Compra realizada: " + item.produto.nome);
        }
        else
        {
            Debug.Log("Dinheiro insuficiente!");
        }
    }
}
