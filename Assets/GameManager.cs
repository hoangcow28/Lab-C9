using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public string playerName; // 🔥 thêm dòng này
    public int level;
    public int score;
    public float timePlayed;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Update()
    {
        timePlayed += Time.deltaTime;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            score += 10;
            Debug.Log("Score: " + score);
        }

        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            level++;
            Debug.Log("Level: " + level);
        }
    }
}