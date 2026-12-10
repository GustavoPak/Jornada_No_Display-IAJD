using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public enum MinigameDisponivel
{
    PAC_CODE,
    PANICO_NO_LABORATORIO,
    KEYBOARD_RUSH
}

public class IniciarMinigameUnity : MonoBehaviour
{
    [Header("Referências")]
    public Transform jogador;

    [Header("Interação")]
    public float distanciaInteracao = 10f;

    [Header("Minigames deste computador")]
    public List<MinigameDisponivel> minigamesDisponiveis =
        new List<MinigameDisponivel> { MinigameDisponivel.PAC_CODE };

    private bool menuAberto;

    private PACCodeGame jogo;
    private KeyboardRushGame keyboardRush;
    private int frameRetorno = -1;

    private GameObject objetoJogo;

    private float escalaAnterior;
    private CursorLockMode cursorAnterior;
    private bool cursorVisivelAnterior;

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (objetoJogo != null || Time.frameCount == frameRetorno)
            return;

        if (menuAberto)
        {
            if (Keyboard.current.escapeKey.wasPressedThisFrame)
                FecharMenu();

            return;
        }

        if (jogador == null)
            return;

        float distancia = Vector3.Distance(
            jogador.position,
            transform.position
        );

        if (distancia <= distanciaInteracao &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            AbrirMenu();
        }
    }

    private void AbrirMenu()
    {
        escalaAnterior = Time.timeScale;
        cursorAnterior = Cursor.lockState;
        cursorVisivelAnterior = Cursor.visible;

        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        menuAberto = true;

        Debug.Log("Menu de minigames aberto.");
    }

    private void IniciarKeyboardRush()
    {
        objetoJogo = new GameObject("Keyboard Rush - Minigame Unity");
        keyboardRush = objetoJogo.AddComponent<KeyboardRushGame>();
        keyboardRush.ExitRequested += VoltarAoMenu;
    }

    private void IniciarPACCode()
    {
        objetoJogo = new GameObject("PAC-CODE - Minigame Unity");

        jogo = objetoJogo.AddComponent<PACCodeGame>();
        jogo.ExitRequested += VoltarAoMenu;

        Debug.Log("PAC-CODE V6 iniciado dentro da Unity.");
    }

    // ---------------- Pânico no Display (versão completa) ----------------
    // Fecha o menu, abre o minijogo e, quando o jogador sair dele,
    // reabre este menu (igual ao PAC-CODE). A recompensa em dinheiro
    // é entregue pelo próprio PanicoNoDisplayLauncher.
    private void IniciarPanicoNoDisplay()
    {
        FecharMenu();
        PanicoNoDisplay.PanicoNoDisplayLauncher.OnClosed -= AoFecharPanicoNoDisplay;
        PanicoNoDisplay.PanicoNoDisplayLauncher.OnClosed += AoFecharPanicoNoDisplay;
        Debug.Log("Pânico no Display (versão completa) iniciado.");
        PanicoNoDisplay.PanicoNoDisplayLauncher.Launch();
    }

    private void AoFecharPanicoNoDisplay(int dinheiroGanho)
    {
        PanicoNoDisplay.PanicoNoDisplayLauncher.OnClosed -= AoFecharPanicoNoDisplay;
        if (this != null && isActiveAndEnabled)
            AbrirMenu();
    }

    private void VoltarAoMenu()
    {
        if (keyboardRush != null) keyboardRush.ExitRequested -= VoltarAoMenu;
        if (jogo != null) jogo.ExitRequested -= VoltarAoMenu;
        if (objetoJogo != null)
        {
            objetoJogo.SetActive(false);
            Destroy(objetoJogo);
        }
        keyboardRush = null;
        frameRetorno = Time.frameCount;

        objetoJogo = null;

        jogo = null;

        // Mantém o laboratório pausado enquanto o seletor está aberto.
        Time.timeScale = 0f;

        menuAberto = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("Retornou ao menu de minigames.");
    }

    private void FecharMenu()
    {
        menuAberto = false;

        Time.timeScale = escalaAnterior;

        Cursor.lockState = cursorAnterior;
        Cursor.visible = cursorVisivelAnterior;

        Debug.Log("Menu fechado. Retornando ao laboratório.");
    }

    private GUIStyle tituloMenu;
    private GUIStyle tituloJogo;
    private GUIStyle textoMenu;
    private GUIStyle mensagemPontos;
    private GUIStyle textoBotao;

    private void OnGUI()
    {
        if (!menuAberto || objetoJogo != null || Time.frameCount == frameRetorno)
            return;

        if (tituloMenu == null)
            ConfigurarEstilos();

        const float largura = 608f;
        const float alturaLinha = 88f;
        float altura = 212f + alturaLinha * Mathf.Max(1, minigamesDisponiveis.Count);
        float escala = Mathf.Clamp(Mathf.Min(
            (Screen.width - 32f) / largura, (Screen.height - 32f) / altura), 0.05f, 1.35f);
        var origem = new Vector3((Screen.width - largura * escala) / 2f,
            (Screen.height - altura * escala) / 2f, 0f);

        Preencher(new Rect(0, 0, Screen.width, Screen.height), new Color(0.025f, 0.02f, 0.055f, 0.79f));
        Matrix4x4 matrizAnterior = GUI.matrix;
        GUI.matrix = Matrix4x4.TRS(origem, Quaternion.identity, Vector3.one * escala);

        Preencher(new Rect(0, 8, largura, altura), new Color(0f, 0f, 0f, 0.30f));
        Preencher(new Rect(0, 0, largura, altura), new Color32(22, 20, 41, 255));
        Preencher(new Rect(0, 0, largura, 4), new Color32(145, 246, 219, 255));
        GUI.Label(new Rect(28, 19, 552, 51), "Fliperama", tituloMenu);
        Preencher(new Rect(28, 80, 552, 42), new Color32(34, 55, 66, 255));
        GUI.Label(new Rect(40, 89, 528, 26), "Ganhe pontos de programação jogando", mensagemPontos);

        MinigameDisponivel? jogoSelecionado = null;
        float posicaoY = 138f;
        foreach (MinigameDisponivel minigame in minigamesDisponiveis)
        {
            if (DesenharJogo(minigame, posicaoY))
                jogoSelecionado = minigame;

            posicaoY += alturaLinha;
        }

        if (minigamesDisponiveis.Count == 0)
            GUI.Label(new Rect(28, 155, 552, 32), "Nenhum minigame disponível.", textoMenu);

        Preencher(new Rect(28, altura - 66, 552, 1), new Color32(62, 57, 84, 255));
        var voltar = new Rect(28, altura - 51, 204, 33);
        Preencher(voltar, voltar.Contains(Event.current.mousePosition)
            ? new Color32(69, 62, 97, 255)
            : new Color32(46, 42, 67, 255));
        bool voltarAoLaboratorio = GUI.Button(voltar, "Voltar ao laboratório · Esc", textoBotao);
        GUI.matrix = matrizAnterior;

        if (voltarAoLaboratorio)
            FecharMenu();

        switch (jogoSelecionado)
        {
            case MinigameDisponivel.KEYBOARD_RUSH:
                IniciarKeyboardRush();
                break;
            case MinigameDisponivel.PAC_CODE:
                IniciarPACCode();
                break;
            case MinigameDisponivel.PANICO_NO_LABORATORIO:
                IniciarPanicoNoDisplay();
                break;
        }
    }

    private void ConfigurarEstilos()
    {
        tituloMenu = new GUIStyle(GUI.skin.label) { fontSize = 37, fontStyle = FontStyle.Bold };
        tituloMenu.normal.textColor = new Color32(250, 246, 255, 255);
        tituloJogo = new GUIStyle(tituloMenu) { fontSize = 22 };
        textoMenu = new GUIStyle(GUI.skin.label) { fontSize = 15 };
        textoMenu.normal.textColor = new Color32(214, 205, 230, 255);
        mensagemPontos = new GUIStyle(textoMenu) { fontSize = 17, fontStyle = FontStyle.Bold };
        mensagemPontos.normal.textColor = new Color32(178, 255, 231, 255);
        textoBotao = new GUIStyle(GUIStyle.none)
        {
            font = GUI.skin.label.font,
            fontSize = 14,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter
        };
        textoBotao.normal.textColor = textoBotao.hover.textColor =
            textoBotao.active.textColor = textoBotao.focused.textColor = Color.white;
    }

    private bool DesenharJogo(MinigameDisponivel minigame, float posicaoY)
    {
        (string nome, string descricao, Color32 destaque) = minigame switch
        {
            MinigameDisponivel.PAC_CODE =>
                ("PAC-CODE", "Percorra o labirinto.", new Color32(255, 211, 110, 255)),
            MinigameDisponivel.PANICO_NO_LABORATORIO =>
                ("Pânico no Display", "Desvie dos obstáculos e salve seu relatório.", new Color32(253, 151, 192, 255)),
            MinigameDisponivel.KEYBOARD_RUSH =>
                ("Keyboard Rush", "Digite as palavras antes que o tempo acabe.", new Color32(145, 224, 255, 255)),
            _ => (minigame.ToString(), "", new Color32(168, 160, 209, 255))
        };

        var cartao = new Rect(28, posicaoY, 552, 76);
        bool realcado = cartao.Contains(Event.current.mousePosition);
        Preencher(cartao, realcado ? new Color32(55, 49, 81, 255) : new Color32(39, 35, 62, 255));
        Preencher(new Rect(cartao.x, cartao.y, 4, cartao.height), destaque);
        GUI.Label(new Rect(47, posicaoY + 9, 400, 32), nome, tituloJogo);
        GUI.Label(new Rect(47, posicaoY + 43, 400, 25), descricao, textoMenu);

        var jogar = new Rect(458, posicaoY + 19, 104, 38);
        Preencher(jogar, realcado ? new Color32(99, 76, 150, 255) : new Color32(72, 55, 112, 255));
        GUI.Label(jogar, "Jogar", textoBotao);
        return GUI.Button(cartao, GUIContent.none, GUIStyle.none);
    }

    private static void Preencher(Rect area, Color cor)
    {
        Color corAnterior = GUI.color;
        GUI.color = cor;
        GUI.DrawTexture(area, Texture2D.whiteTexture);
        GUI.color = corAnterior;
    }

    private void OnDisable()
    {
        if (keyboardRush != null) keyboardRush.ExitRequested -= VoltarAoMenu;
        if (jogo != null) jogo.ExitRequested -= VoltarAoMenu;
        if (objetoJogo != null)
        {
            objetoJogo.SetActive(false);
            Destroy(objetoJogo);
        }
        keyboardRush = null;
        frameRetorno = Time.frameCount;

        objetoJogo = null;
        jogo = null;
        PanicoNoDisplay.PanicoNoDisplayLauncher.OnClosed -= AoFecharPanicoNoDisplay;

        if (menuAberto)
        {
            Time.timeScale = escalaAnterior;

            Cursor.lockState = cursorAnterior;
            Cursor.visible = cursorVisivelAnterior;

            menuAberto = false;
        }
    }
}