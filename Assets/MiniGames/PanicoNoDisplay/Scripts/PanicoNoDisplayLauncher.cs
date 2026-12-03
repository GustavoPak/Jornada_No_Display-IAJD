
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PanicoNoDisplay
{
    /// <summary>
    /// Abre e fecha o minijogo Pânico no Display.
    /// Ao vencer, o jogador recebe Pontos de Programação.
    /// </summary>
    public static class PanicoNoDisplayLauncher
    {
        // Conversão da pontuação do minijogo em PP
        public const float ProgrammingPointsPerPoint = 0.1f;

        public static bool IsRunning { get; private set; }

        // Pontos acumulados nesta sessão
        public static int PendingProgrammingPoints { get; private set; }

        // Disparado ao fechar, informando os PP recebidos
        public static event System.Action<int> OnClosed;

        static Scene originScene;
        static Scene miniScene;

        static readonly List<GameObject> disabledRoots =
            new List<GameObject>();

        static CursorLockMode prevLock;
        static bool prevCursorVisible;
        static float prevTimeScale = 1f;
        static float prevFixedDelta = 0.02f;
        static float prevListenerVolume = 1f;
        static bool prevListenerPause;

        static void Log(string msg)
        {
            Debug.Log("[Pânico no Display] " + msg);
        }

        public static void Launch()
        {
            if (IsRunning)
            {
                Log("O minijogo já está aberto.");
                return;
            }

            Log("Abrindo o minijogo...");

            IsRunning = true;
            PendingProgrammingPoints = 0;

            originScene = SceneManager.GetActiveScene();

            // Salva o estado do jogo principal
            prevLock = Cursor.lockState;
            prevCursorVisible = Cursor.visible;
            prevTimeScale = Time.timeScale;
            prevFixedDelta = Time.fixedDeltaTime;
            prevListenerVolume = AudioListener.volume;
            prevListenerPause = AudioListener.pause;

            // Desativa temporariamente os objetos do jogo principal
            disabledRoots.Clear();

            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                var sc = SceneManager.GetSceneAt(i);

                if (!sc.isLoaded)
                    continue;

                foreach (var go in sc.GetRootGameObjects())
                {
                    if (go.activeSelf)
                    {
                        disabledRoots.Add(go);
                        go.SetActive(false);
                    }
                }
            }

            // Configura o tempo e a física do minijogo
            Time.timeScale = 1f;
            Time.fixedDeltaTime = 1f / 60f;

            AudioListener.pause = false;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            // Cria a cena temporária do minijogo
            miniScene = SceneManager.CreateScene(
                "PanicoNoDisplay_" + System.DateTime.Now.Ticks
            );

            SceneManager.SetActiveScene(miniScene);

            var root = new GameObject("PanicoNoDisplay");

            SceneManager.MoveGameObjectToScene(root, miniScene);

            root.AddComponent<PNDGame>();

            Log("Minijogo aberto com sucesso.");
        }

        /// <summary>
        /// Registra a vitória e calcula os Pontos de Programação.
        /// </summary>
        public static int RegisterVictory(int points)
        {
            int reward = Mathf.Max(
                0,
                Mathf.RoundToInt(points * ProgrammingPointsPerPoint)
            );

            PendingProgrammingPoints += reward;

            Log(
                "Vitória! Pontuação: " + points +
                " | Recompensa: +" + reward + " PP"
            );

            return reward;
        }

        public static void Exit()
        {
            if (!IsRunning)
                return;

            IsRunning = false;

            Log("Fechando minijogo...");

            // Desativa os objetos do minijogo
            if (miniScene.IsValid() && miniScene.isLoaded)
            {
                foreach (var go in miniScene.GetRootGameObjects())
                {
                    go.SetActive(false);
                }
            }

            // Restaura o estado do jogo principal
            Time.timeScale = prevTimeScale <= 0f
                ? 1f
                : prevTimeScale;

            Time.fixedDeltaTime = prevFixedDelta;

            AudioListener.volume = prevListenerVolume;
            AudioListener.pause = prevListenerPause;

            // Reativa os objetos do jogo principal
            foreach (var go in disabledRoots)
            {
                if (go != null)
                {
                    go.SetActive(true);
                }
            }

            disabledRoots.Clear();

            // Restaura a cena principal
            if (originScene.IsValid() && originScene.isLoaded)
            {
                SceneManager.SetActiveScene(originScene);
            }

            // Descarrega a cena temporária
            if (miniScene.IsValid() && miniScene.isLoaded)
            {
                SceneManager.UnloadSceneAsync(miniScene);
            }

            // Restaura o cursor
            Cursor.lockState = prevLock;
            Cursor.visible = prevCursorVisible;

            // ENTREGA DOS PONTOS DE PROGRAMAÇÃO
            int pontos = PendingProgrammingPoints;

            PendingProgrammingPoints = 0;

            if (pontos > 0)
            {
                var manager =
                    Object.FindAnyObjectByType<ProgrammingPointsManager>();

                if (manager != null)
                {
                    manager.AdicionarPontos(pontos);

                    Log(
                        "Recompensa entregue: +" +
                        pontos + " Pontos de Programação."
                    );
                }
                else
                {
                    Debug.LogWarning(
                        "[Pânico no Display] " +
                        "ProgrammingPointsManager não encontrado!"
                    );
                }
            }
            else
            {
                Log("Nenhum ponto recebido nesta sessão.");
            }

            OnClosed?.Invoke(pontos);

            Log("Retorno ao jogo principal concluído.");
        }
    }
}
