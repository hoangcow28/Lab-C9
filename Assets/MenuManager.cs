using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MenuManager : MonoBehaviour
{
    public TMP_InputField inputName;

    public void StartGame()
    {
        GameManager.Instance.playerName = inputName.text;
        GameManager.Instance.level = 1;

        SceneManager.LoadScene("Game");
    }
}