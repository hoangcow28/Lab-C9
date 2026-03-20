using UnityEngine;

public class GameController : MonoBehaviour
{
    public SaveSystem saveSystem;

    void Update()
    {
        // SAVE
        if (Input.GetKeyDown(KeyCode.S))
        {
            saveSystem.SaveGame(
                GameManager.Instance.level,
                GameManager.Instance.score,
                GameManager.Instance.timePlayed
            );
        }

        // LOAD
        if (Input.GetKeyDown(KeyCode.L))
        {
            GameData data = saveSystem.LoadGame();

            if (data != null)
            {
                GameManager.Instance.level = data.level;
                GameManager.Instance.score = data.score;
                GameManager.Instance.timePlayed = data.timePlayed;

                Debug.Log("Loaded OK!");
            }
        }
    }
}