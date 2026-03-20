using UnityEngine;
using System.IO;

public class SaveSystem : MonoBehaviour
{
    string path;

    void Awake()
    {
        path = Application.persistentDataPath + "/gamedata.json";
        Debug.Log("Save Path: " + path);
    }

    // 🔥 SAVE
    public void SaveGame(int level, int score, float timePlayed)
    {
        GameData data = new GameData();

        data.level = level;
        data.score = score;
        data.timePlayed = timePlayed;

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(path, json);

        Debug.Log("Game Saved!");
    }

    // 🔥 LOAD
    public GameData LoadGame()
    {
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            GameData data = JsonUtility.FromJson<GameData>(json);

            Debug.Log("Game Loaded!");
            return data;
        }
        else
        {
            Debug.Log("No Save File!");
            return null;
        }
    }
    public void DeleteSave()
    {
        if (File.Exists(path))
        {
            File.Delete(path);
            Debug.Log("Save Deleted!");
        }
        else
        {
            Debug.Log("Không có file để xóa!");
        }
    }
}