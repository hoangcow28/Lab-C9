using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI infoText;

    void Update()
    {
        infoText.text =
            "Level: " + GameManager.Instance.level +
            "\nScore: " + GameManager.Instance.score +
            "\nTime: " + Mathf.FloorToInt(GameManager.Instance.timePlayed);
    }
}