using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public int currentScore = 0;

    void Start()
    {
        // Lấy điểm cao nhất khi vào game
        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        Debug.Log("HighScore: " + highScore);
    }

    void Update()
    {
        // Nhấn SPACE → tăng điểm
        if (Input.GetKeyDown(KeyCode.Space))
        {
            currentScore += 10;
            Debug.Log("Current Score: " + currentScore);
        }

        // Nhấn S → lưu điểm
        if (Input.GetKeyDown(KeyCode.S))
        {
            SaveHighScore();
        }
    }

    void SaveHighScore()
    {
        int highScore = PlayerPrefs.GetInt("HighScore", 0);

        if (currentScore > highScore)
        {
            PlayerPrefs.SetInt("HighScore", currentScore);
            PlayerPrefs.Save(); // 🔥 QUAN TRỌNG
            Debug.Log("New HighScore: " + currentScore);
        }
        else
        {
            Debug.Log("Không vượt HighScore");
        }
    }
}