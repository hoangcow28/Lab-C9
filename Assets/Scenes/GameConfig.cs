using UnityEngine;

[CreateAssetMenu(fileName = "GameConfig", menuName = "Game/GameConfig")]
public class GameConfig : ScriptableObject
{
    public float playerSpeed = 5f;
    public int playerHealth = 100;
    public int damage = 10;
}