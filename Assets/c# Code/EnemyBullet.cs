using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public float speed = 10f;

    void Start()
    {
        // Hancur otomatis setelah 2 detik
        Destroy(gameObject, 2f);
    }

    void Update()
    {
        // Terbang maju sesuai arah musuh menghadap
        transform.Translate(Vector2.right * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D hitInfo)
    {
        PlayerController player = hitInfo.GetComponent<PlayerController>();
        if (player != null)
        {
            player.TakeDamage(1); // Kasih damage ke player
            Destroy(gameObject);
        }
        else if (hitInfo.GetComponent<Enemy>() == null)
        {
            Destroy(gameObject);
        }
    }
}