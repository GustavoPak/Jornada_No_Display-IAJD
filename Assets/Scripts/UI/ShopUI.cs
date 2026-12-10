using UnityEngine;
using StarterAssets;

public class ShopUI : MonoBehaviour
{
    public GameObject painelLoja;
    public GameObject player;
    public ThirdPersonController playerController;
    [SerializeField] private TutorialInicial dialogoProfessora;
    private bool avisoMesa;

    void Start()
    {
        painelLoja.SetActive(false);

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void AbrirLoja()
    {
        if (avisoMesa)
            return;

        painelLoja.SetActive(true);

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        playerController.enabled = false;
    }

    public void FecharLoja()
    {
        avisoMesa = false;
        painelLoja.SetActive(false);

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        playerController.enabled = true;
    }

    public void MostrarAvisoMesa()
    {
        avisoMesa = true;
        painelLoja.SetActive(false);
        dialogoProfessora.MostrarDicaMesa(() =>
        {
            avisoMesa = false;
            AbrirLoja();
        });
    }
}
