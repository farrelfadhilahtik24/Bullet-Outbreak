using UnityEngine;

public class WaveSpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform[] spawnPoints; // Array untuk menyimpan banyak titik

    void Start()
    {
        // Munculkan musuh di setiap titik spawn secara otomatis pas game mulai
        foreach (Transform point in spawnPoints)
        {
            Instantiate(enemyPrefab, point.position, Quaternion.identity);
        }
    }
}