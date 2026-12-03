using System.Collections;
using UnityEngine;

internal static class AnimacaoAparecimento
{
    public static IEnumerator Executar(GameObject objeto)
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
