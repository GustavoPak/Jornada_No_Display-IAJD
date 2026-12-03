using UnityEngine;
using UnityEngine.InputSystem;
using StarterAssets;

public class MotherboardRepair : MonoBehaviour
{
    public SkillCheck skillCheck;

    public PlayerWallet playerWallet;
    [SerializeField] private GameObject avisoTarefa;
    [SerializeField] private GameObject placaMae;
    [SerializeField] private GameObject computadorConsertado;
    public int recompensa = 100;

    public float progresso = 0f;
    public float progressoMaximo = 100f;

    private bool playerPerto = false;
    private bool reparando = false;
    private bool concluido = false;

    public ThirdPersonController playerController;

    void Start()
    {
        if (computadorConsertado != null)
            computadorConsertado.SetActive(false);
    }

    void Update()
    {
        if (concluido)
            return;

        if (playerPerto && !reparando && Keyboard.current.eKey.wasPressedThisFrame)
        {
            ComecarReparo();
        }
    }

    void ComecarReparo()
    {
        reparando = true;

        playerController.enabled = false;

        skillCheck.IniciarSkillCheck(this);
    }

    public void AcertouSkillCheck()
    {
        progresso += 20f;

        VerificarProgresso();
    }

    public void ErrouSkillCheck()
    {
        progresso -= 5f;

        if (progresso < 0)
            progresso = 0;

        ContinuarReparo();
    }

    void VerificarProgresso()
    {
        if (progresso >= progressoMaximo)
        {
            progresso = progressoMaximo;
            ConcluirReparo();
        }
        else
        {
            ContinuarReparo();
        }
    }

    void ContinuarReparo()
    {
        skillCheck.IniciarSkillCheck(this);
    }

    void ConcluirReparo()
    {
        concluido = true;
        reparando = false;

        skillCheck.Fechar();

        playerController.enabled = true;

        playerWallet.AdicionarDinheiro(recompensa);

        if (avisoTarefa != null)
            avisoTarefa.SetActive(false);

        if (computadorConsertado != null)
        {
            if (placaMae != null)
                placaMae.SetActive(false);

            // O gerenciador do desafio segue ativo mesmo após esconder a placa.
            skillCheck.StartCoroutine(AnimacaoAparecimento.Executar(computadorConsertado));
        }
    }

    private void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("Player"))
        {
            playerPerto = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerPerto = false;
        }
    }
}
