using UnityEngine;

public class TestSave : MonoBehaviour
{
    public SaveSystem saveSystem;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.S))
        {
            saveSystem.SaveGame(1, 100, 20f); // ✔ sửa
        }

        if (Input.GetKeyDown(KeyCode.L))
        {
            GameData data = saveSystem.LoadGame(); // ✔ sửa

            if (data != null)
            {
                Debug.Log("Level: " + data.level);
                Debug.Log("Score: " + data.score);
                Debug.Log("Time: " + data.timePlayed);
            }
        }

        if (Input.GetKeyDown(KeyCode.D))
        {
            saveSystem.DeleteSave(); // ✔ phải có hàm
        }
    }
}