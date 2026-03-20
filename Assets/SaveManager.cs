using UnityEngine;
using System.IO;

public class SaveManager : MonoBehaviour
{
    string path;

    void Start()
    {
        // Đường dẫn lưu file
        path = Application.persistentDataPath + "/playerdata.json";
        Debug.Log("Save Path: " + path);
    }

    void Update()
    {
        // Nhấn S để save
        if (Input.GetKeyDown(KeyCode.S))
        {
            SaveGame();
        }

        // Nhấn L để load
        if (Input.GetKeyDown(KeyCode.L))
        {
            LoadGame();
        }
    }

    // 🔥 SAVE
    public void SaveGame()
    {
        PlayerData data = new PlayerData();

        data.playerName = "Trung";
        data.level = 10;
        data.highScore = 200;

        string json = JsonUtility.ToJson(data, true);

        File.WriteAllText(path, json);

        Debug.Log("Đã lưu file JSON!");
    }

    // 🔥 LOAD
    public void LoadGame()
    {
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);

            PlayerData data = JsonUtility.FromJson<PlayerData>(json);

            Debug.Log("Name: " + data.playerName);
            Debug.Log("Level: " + data.level);
            Debug.Log("HighScore: " + data.highScore);
        }
        else
        {
            Debug.Log("Chưa có file!");
        }
    }
}