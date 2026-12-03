
using System;
using UnityEngine;

public class ProgrammingPointsManager : MonoBehaviour
{
    public static ProgrammingPointsManager Instance { get; private set; }

    [SerializeField] private int pontos = 0;

    public int Pontos => pontos;

    public event Action<int> OnPointsChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void AdicionarPontos(int quantidade)
    {
        if (quantidade <= 0) return;

        pontos += quantidade;
        OnPointsChanged?.Invoke(pontos);

        Debug.Log("Pontos de Programação: " + pontos);
    }

    public bool GastarPontos(int quantidade)
    {
        if (quantidade < 0 || pontos < quantidade)
            return false;

        pontos -= quantidade;
        OnPointsChanged?.Invoke(pontos);
        return true;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
