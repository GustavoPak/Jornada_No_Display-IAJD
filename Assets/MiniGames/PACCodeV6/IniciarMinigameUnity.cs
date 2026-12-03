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

    private void OnGUI()
    {
        if (!menuAberto || objetoJogo != null || Time.frameCount == frameRetorno)
            return;

        float largura = 520;
        float altura = Mathf.Max(360, 175 + 70 * minigamesDisponiveis.Count);

        Rect painel = new Rect(
            (Screen.width - largura) / 2,
            (Screen.height - altura) / 2,
            largura,
            altura
        );

        GUI.Box(painel, "");

        GUI.Label(
            new Rect(painel.x + 20, painel.y + 20, 480, 45),
            "CENTRAL DE MINIGAMES"
        );

        GUI.Label(
            new Rect(painel.x + 20, painel.y + 65, 480, 30),
            "Escolha uma atividade:"
        );

        float posicaoY = painel.y + 115;

        foreach (MinigameDisponivel minigame in minigamesDisponiveis)
        {
            string nome = minigame.ToString().Replace("_", " ");

            if (GUI.Button(
                new Rect(painel.x + 40, posicaoY, 440, 55),
                nome))
            {
                switch (minigame)
                {
                    case MinigameDisponivel.KEYBOARD_RUSH:
                        IniciarKeyboardRush();
                        break;

                    case MinigameDisponivel.PAC_CODE:
                        IniciarPACCode();
                        break;

                    case MinigameDisponivel.PANICO_NO_LABORATORIO:
                        // Versão completa (Assets/MiniGames/PanicoNoDisplay)
                        IniciarPanicoNoDisplay();
                        break;
                }
            }

            posicaoY += 70;
        }

        if (minigamesDisponiveis.Count == 0)
        {
            GUI.Label(
                new Rect(painel.x + 40, posicaoY, 440, 40),
                "Nenhum minigame disponível."
            );
        }

        GUI.Label(
            new Rect(painel.x + 20, painel.y + altura - 45, 480, 30),
            "ESC - Voltar ao laboratório"
        );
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