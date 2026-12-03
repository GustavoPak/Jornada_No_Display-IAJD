
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections;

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

            Button novoBotao = Instantiate(botaoProdutoPrefab, content);

            TMP_Text texto = novoBotao.GetComponentInChildren<TMP_Text>();

            if (texto != null)
            {
                texto.text = item.produto.nome + " - $" + item.produto.preco;
            }

            ItemLoja itemSelecionado = item;

            novoBotao.onClick.AddListener(() =>
            {
                ComprarProduto(itemSelecionado);
            });
        }
    }

    void ComprarProduto(ItemLoja item)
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
                StartCoroutine(AnimarAparecimento(item.objetoLaboratorio));
            else
                item.objetoLaboratorio.SetActive(true);

            if (item.objetoLaboratorio1 != null)
                item.objetoLaboratorio1.SetActive(true);
            if (item.objetoLaboratorio2 != null)
                item.objetoLaboratorio2.SetActive(true);
            if (item.objetoLaboratorio3 != null)
                item.objetoLaboratorio3.SetActive(true);
            //item.objetoLaboratorio4.SetActive(true);
            Debug.Log("Compra realizada: " + item.produto.nome);
        }
        else
        {
            Debug.Log("Dinheiro insuficiente!");
        }
    }

    private IEnumerator AnimarAparecimento(GameObject objeto)
    {
        const float duracao = 0.45f;
        const float escalaInicial = 0.15f;
        const float intensidade = 1.35f;

        Transform modelo = objeto.transform;
        Vector3 escalaFinal = modelo.localScale;
        modelo.localScale = escalaFinal * escalaInicial;
        objeto.SetActive(true);

        float decorrido = 0f;
        while (decorrido < duracao)
        {
            yield return null;
            decorrido += Time.unscaledDeltaTime;
            float restante = Mathf.Clamp01(decorrido / duracao) - 1f;
            float progresso = 1f + restante * restante *
                ((intensidade + 1f) * restante + intensidade);
            modelo.localScale = escalaFinal * Mathf.LerpUnclamped(escalaInicial, 1f, progresso);
        }

        modelo.localScale = escalaFinal;
    }
}
