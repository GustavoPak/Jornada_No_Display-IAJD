using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public enum MinigameDisponivel
{
    PAC_CODE,
    PANICO_NO_LABORATORIO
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

    private GameObject objetoJogo;

    private float escalaAnterior;
    private CursorLockMode cursorAnterior;
    private bool cursorVisivelAnterior;

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (jogo != null)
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
        if (objetoJogo != null)
            Destroy(objetoJogo);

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

    private Texture2D sirene;
    private GUIStyle tituloMenu, tituloJogo, legenda, acao;

    private static GUIStyle Texto(int tamanho, FontStyle peso, Color cor)
    {
        var estilo = new GUIStyle(GUI.skin.label);
        estilo.fontSize = tamanho;
        estilo.fontStyle = peso;
        estilo.normal.textColor = cor;
        estilo.alignment = TextAnchor.MiddleLeft;
        return estilo;
    }

    private static void Bloco(Rect area, Color cor)
    {
        var anterior = GUI.color;
        GUI.color = cor;
        GUI.DrawTexture(area, Texture2D.whiteTexture);
        GUI.color = anterior;
    }

    private void OnGUI()
    {
        if (!menuAberto || jogo != null)
            return;

        if (tituloMenu == null)
        {
            tituloMenu = Texto(32, FontStyle.Bold, Color.white);
            tituloJogo = Texto(22, FontStyle.Bold, Color.white);
            legenda = Texto(14, FontStyle.Normal, new Color32(192, 211, 219, 255));
            acao = Texto(15, FontStyle.Bold, new Color32(16, 34, 41, 255));
            acao.alignment = TextAnchor.MiddleCenter;
            sirene = Resources.Load<Texture2D>("PanicoNoDisplay/art/cutscene/alarm_siren");
        }

        const float largura = 572;
        float altura = 148 + 90 * Mathf.Max(1, minigamesDisponiveis.Count);
        float escala = Mathf.Min(Screen.width / (largura + 48), Screen.height / (altura + 48), 1.5f);
        Bloco(new Rect(0, 0, Screen.width, Screen.height), new Color(0.02f, 0.04f, 0.07f, 0.78f));
        var matriz = GUI.matrix;
        GUI.matrix = Matrix4x4.TRS(new Vector3((Screen.width - largura * escala) / 2,
            (Screen.height - altura * escala) / 2, 0), Quaternion.identity, Vector3.one * escala);
        var menta = new Color32(110, 239, 194, 255);
        Bloco(new Rect(0, 0, largura, altura), new Color32(17, 34, 45, 255));
        Bloco(new Rect(0, 0, largura, 4), menta);
        GUI.Label(new Rect(24, 20, 510, 48), "Biblioteca de jogos", tituloMenu);

        float y = 82;
        foreach (var minigame in minigamesDisponiveis)
        {
            bool pac = minigame == MinigameDisponivel.PAC_CODE;
            var destaque = pac ? new Color32(255, 209, 101, 255) : new Color32(255, 153, 146, 255);
            var area = new Rect(24, y, largura - 48, 78);
            bool sobre = area.Contains(Event.current.mousePosition);
            Bloco(area, sobre ? new Color32(48, 77, 85, 255) : new Color32(31, 52, 64, 255));
            Bloco(new Rect(24, y, 4, 78), destaque);
            Bloco(new Rect(39, y + 9, 60, 60), new Color32(15, 29, 42, 255));
            if (pac)
            {
                Bloco(new Rect(48, y + 21, 38, 4), destaque);
                Bloco(new Rect(48, y + 21, 4, 29), destaque);
                Bloco(new Rect(61, y + 36, 27, 4), destaque);
                for (int i = 0; i < 3; i++)
                    Bloco(new Rect(61 + 11 * i, y + 51, 4, 4), destaque);
            }
            else if (sirene != null)
                GUI.DrawTexture(new Rect(42, y + 12, 54, 54), sirene, ScaleMode.ScaleToFit);

            GUI.Label(new Rect(115, y + 9, 290, 34), pac ? "PAC-CODE" : "Pânico no Display", tituloJogo);
            GUI.Label(new Rect(115, y + 42, 290, 25), pac ? "Labirinto" : "Corrida de obstáculos", legenda);
            Bloco(new Rect(444, y + 22, 84, 34), sobre ? Color.white : destaque);
            GUI.Label(new Rect(444, y + 22, 84, 34), "Jogar", acao);
            if (GUI.Button(area, GUIContent.none, GUIStyle.none))
            {
                if (pac)
                    IniciarPACCode();
                else
                    IniciarPanicoNoDisplay();
            }
            y += 90;
        }
        if (minigamesDisponiveis.Count == 0)
            GUI.Label(new Rect(24, y, 500, 60), "Nenhum jogo disponível neste computador.", legenda);

        if (GUI.Button(new Rect(24, altura - 50, 230, 32), "ESC   Voltar ao laboratório", legenda))
            FecharMenu();
        GUI.matrix = matriz;
    }

    private void OnDisable()
    {
        if (objetoJogo != null)
            Destroy(objetoJogo);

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