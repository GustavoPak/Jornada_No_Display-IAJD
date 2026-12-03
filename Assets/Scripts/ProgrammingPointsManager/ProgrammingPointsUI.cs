
using UnityEngine;
using TMPro;

public class ProgrammingPointsUI : MonoBehaviour
{
    public ProgrammingPointsManager pointsManager;
    public TMP_Text pointsText;

    private void Update()
    {
        if (pointsManager != null && pointsText != null)
        {
            pointsText.text = pointsManager.Pontos + " PP";
        }
    }
}
