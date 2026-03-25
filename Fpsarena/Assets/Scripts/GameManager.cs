using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    int enemyCount = 0;

    void Awake()
    {
        instance = this;
    }

    public void RegisterEnemy()
    {
        enemyCount++;
        Debug.Log("Registered. Total enemies: " + enemyCount);
    }

    public void EnemyDied()
    {
        enemyCount--;

        if (enemyCount < 0)
            enemyCount = 0;

        Debug.Log("Enemies left: " + enemyCount);

        if (enemyCount == 0)
        {
            Debug.Log("Game Over. All enemies defeated.");
        }
    }
}
