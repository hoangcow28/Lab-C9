using UnityEngine;
using TMPro;

public class GameUI : MonoBehaviour
{
    public TextMeshProUGUI infoText;

    void Start()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogError("GameManager bị mất!");
            return;
        }

        infoText.text = "Player: " + GameManager.Instance.playerName +
                        "\nLevel: " + GameManager.Instance.level;
    }
}