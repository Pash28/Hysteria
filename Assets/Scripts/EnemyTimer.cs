using UnityEngine;

public class EnemyTimer : MonoBehaviour
{
    public GameObject enemy;
    public float delay = 5f;

    void Start()
    {
        Invoke(nameof(ActivateEnemy), delay);
    }

    void ActivateEnemy()
    {
        enemy.SetActive(true);
    }
}