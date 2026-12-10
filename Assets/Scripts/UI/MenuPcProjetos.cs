using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;

public class MenuPcProjetos : MonoBehaviour
{
    [SerializeField] private ThirdPersonController jogador;
    [SerializeField] private PlayerWallet carteira;
    [SerializeField, Min(0.1f)] private float distanciaInteracao = 3.5f;
    [SerializeField, Min(0f)] private float alcanceAbaixoDoModelo = 1.5f;

    private const string NomeProjeto = "Estilizar página";
    private const int RecompensaProjeto = 10;
    private const float DuracaoProjeto = 6f;
    private enum EstadoProjeto { Disponivel, Estilizando, Concluido }

    private bool menuAberto;
    private bool projetoSelecionado;
    private EstadoProjeto estadoProjeto;
    private float fimProjeto;
    private float escalaTempoAnterior;
    private CursorLockMode bloqueioAnterior;
    private bool cursorVisivelAnterior;
    private GUIStyle titulo;
    private GUIStyle tituloProjeto;
    private GUIStyle descricao;
    private GUIStyle botao;
    private static readonly Color Verde = new Color32(143, 240, 202, 255);
    private static readonly Color Superficie = new Color32(26, 43, 55, 255);
    private Renderer[] partesDoModelo;

    private void Awake()
    {
        partesDoModelo = GetComponentsInChildren<Renderer>();
    }

    private bool PodeInteragir()
    {
        if (jogador == null || !jogador.isActiveAndEnabled || Time.timeScale <= 0f)
            return false;

        Vector3 posicaoJogador = jogador.transform.position;
        var areaDoModelo = new Bounds(transform.position, Vector3.zero);
        if (partesDoModelo.Length > 0)
        {
            areaDoModelo = partesDoModelo[0].bounds;
            foreach (Renderer parte in partesDoModelo)
                areaDoModelo.Encapsulate(parte.bounds);
        }

        Vector3 limiteInferior = areaDoModelo.min - Vector3.up * alcanceAbaixoDoModelo;
        areaDoModelo.SetMinMax(limiteInferior, areaDoModelo.max);
        return areaDoModelo.SqrDistance(posicaoJogador) <= distanciaInteracao * distanciaInteracao;
    }

    private void Update()
    {
        if (estadoProjeto == EstadoProjeto.Estilizando && Time.unscaledTime >= fimProjeto)
        {
            estadoProjeto = EstadoProjeto.Concluido;
            carteira.AdicionarDinheiro(RecompensaProjeto);
        }

        Keyboard teclado = Keyboard.current;
        if (teclado == null)
            return;

        if (menuAberto)
        {
            if (teclado.escapeKey.wasPressedThisFrame)
                Voltar();

            return;
        }

        if (teclado.eKey.wasPressedThisFrame && PodeInteragir())
            Abrir();
    }

    private void Abrir()
    {
        escalaTempoAnterior = Time.timeScale;
        bloqueioAnterior = Cursor.lockState;
        cursorVisivelAnterior = Cursor.visible;

        menuAberto = true;
        projetoSelecionado = false;
        jogador.enabled = false;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Voltar()
    {
        if (estadoProjeto == EstadoProjeto.Estilizando)
            return;

        if (projetoSelecionado)
            projetoSelecionado = false;
        else
            Fechar();
    }

    private void Fechar()
    {
        if (!menuAberto)
            return;

        menuAberto = false;
        Time.timeScale = escalaTempoAnterior;
        Cursor.lockState = bloqueioAnterior;
        Cursor.visible = cursorVisivelAnterior;

        if (jogador != null)
            jogador.enabled = true;
    }

    private void OnDisable()
    {
        Fechar();
    }

    private void OnGUI()
    {
        if (!menuAberto)
            return;

        if (titulo == null)
        {
            titulo = new GUIStyle(GUI.skin.label) { fontSize = 34, fontStyle = FontStyle.Bold };
            titulo.normal.textColor = new Color32(238, 248, 249, 255);
            tituloProjeto = new GUIStyle(titulo) { fontSize = 22 };
            descricao = new GUIStyle(GUI.skin.label) { fontSize = 16, wordWrap = true };
            descricao.normal.textColor = new Color32(183, 207, 216, 255);
            botao = new GUIStyle(GUIStyle.none)
            {
                font = GUI.skin.label.font,
                fontSize = 15,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
            botao.normal.textColor = new Color32(14, 37, 37, 255);
            botao.hover.textColor = botao.active.textColor = botao.focused.textColor = botao.normal.textColor;
        }

        const float largura = 576f;
        const float altura = 290f;
        Preencher(new Rect(0, 0, Screen.width, Screen.height), new Color(0.025f, 0.055f, 0.08f, 0.72f));

        Matrix4x4 matrizAnterior = GUI.matrix;
        float escala = Mathf.Clamp(Mathf.Min(
            (Screen.width - 32f) / largura, (Screen.height - 32f) / altura), 0.1f, 1.25f);
        var origem = new Vector3((Screen.width - largura * escala) / 2f,
            (Screen.height - altura * escala) / 2f, 0f);
        GUI.matrix = Matrix4x4.TRS(origem, Quaternion.identity, Vector3.one * escala);

        Preencher(new Rect(0, 8, largura, altura), new Color(0f, 0f, 0f, 0.28f));
        Preencher(new Rect(0, 0, largura, altura), new Color32(14, 27, 37, 255));
        Preencher(new Rect(0, 0, largura, 4f), Verde);
        GUI.Label(new Rect(28, 24, 520, 46), projetoSelecionado ? NomeProjeto : "Projetos", titulo);
        GUI.Label(new Rect(28, 74, 520, 25),
            projetoSelecionado ? "Personalize o visual de uma página." : "Escolha um projeto para ganhar moedas.",
            descricao);

        if (projetoSelecionado)
        {
            DesenharProjetoSelecionado();
        }
        else
        {
            Preencher(new Rect(28, 120, 520, 86), Superficie);
            Preencher(new Rect(28, 120, 3, 86), Verde);
            GUI.Label(new Rect(46, 132, 326, 31), NomeProjeto, tituloProjeto);
            string pagamento = estadoProjeto == EstadoProjeto.Concluido ? "Concluído" : $"{RecompensaProjeto} moedas";
            GUI.Label(new Rect(46, 166, 326, 27), pagamento, descricao);
            if (DesenharBotao(new Rect(394, 141, 136, 42), "Ver projeto", Verde))
                projetoSelecionado = true;
        }

        Preencher(new Rect(28, 224, 520, 1), new Color32(51, 75, 85, 255));
        if (estadoProjeto != EstadoProjeto.Estilizando)
        {
            if (DesenharBotao(new Rect(28, 239, 146, 34),
                projetoSelecionado ? "Voltar" : "Fechar", new Color32(202, 222, 227, 255)))
            {
                Voltar();
            }
            GUI.Label(new Rect(184, 243, 45, 26), "Esc", descricao);
        }

        GUI.matrix = matrizAnterior;
    }

    private void DesenharProjetoSelecionado()
    {
        Preencher(new Rect(28, 120, 520, 86), Superficie);

        switch (estadoProjeto)
        {
            case EstadoProjeto.Disponivel:
                GUI.Label(new Rect(46, 133, 326, 31), $"{RecompensaProjeto} moedas", tituloProjeto);
                GUI.Label(new Rect(46, 166, 326, 27),
                    carteira != null ? $"Duração: {DuracaoProjeto:0} segundos" : "Carteira indisponível.", descricao);
                if (carteira != null && DesenharBotao(new Rect(394, 141, 136, 42), "Começar", Verde))
                {
                    ComecarProjeto();
                }
                break;

            case EstadoProjeto.Estilizando:
                float progresso = Mathf.Clamp01(1f - (fimProjeto - Time.unscaledTime) / DuracaoProjeto);
                GUI.Label(new Rect(46, 132, 380, 31), "Estilizando…", tituloProjeto);
                GUI.Label(new Rect(477, 137, 53, 25), $"{Mathf.FloorToInt(progresso * 100f)}%", descricao);
                Preencher(new Rect(46, 174, 484, 10), new Color32(51, 75, 85, 255));
                Preencher(new Rect(46, 174, 484 * progresso, 10), Verde);
                break;

            case EstadoProjeto.Concluido:
                GUI.Label(new Rect(46, 132, 484, 31), "Projeto concluído", tituloProjeto);
                GUI.Label(new Rect(46, 166, 484, 27), $"+{RecompensaProjeto} moedas na carteira", descricao);
                if (DesenharBotao(new Rect(390, 141, 140, 42), "Repetir projeto", Verde))
                    ComecarProjeto();
                break;
        }
    }

    private void ComecarProjeto()
    {
        fimProjeto = Time.unscaledTime + DuracaoProjeto;
        estadoProjeto = EstadoProjeto.Estilizando;
    }

    private bool DesenharBotao(Rect area, string texto, Color cor)
    {
        Preencher(area, area.Contains(Event.current.mousePosition) ? Color.Lerp(cor, Color.white, 0.32f) : cor);
        return GUI.Button(area, texto, botao);
    }

    private static void Preencher(Rect area, Color cor)
    {
        Color corAnterior = GUI.color;
        GUI.color = cor;
        GUI.DrawTexture(area, Texture2D.whiteTexture);
        GUI.color = corAnterior;
    }
}
