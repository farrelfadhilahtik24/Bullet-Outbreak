using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int health = 3;
    public int coinValue = 10;

    [Header("AI Settings")]
    public float speed = 2f;
    public float stoppingDistance = 5f; // Jarak aman (musuh berhenti mendekat)
    public float retreatDistance = 3f;  // Kalau player nekat maju, musuh mundur!

    [Header("Shooting")]
    public GameObject enemyBulletPrefab; // Peluru musuh
    public float timeBtwShots = 2f;      // Jeda nembak 2 detik
    private float nextShotTime;

    private Transform player;

    void Start()
    {
        // Otomatis mencari objek bernama "Player" di dalam game
        player = GameObject.Find("Player").transform;
    }

    void Update()
    {
        if (player == null) return;

        // 1. NGADAP KE PLAYER
        if (player.position.x > transform.position.x) transform.eulerAngles = new Vector3(0, 0, 0);
        else transform.eulerAngles = new Vector3(0, 180, 0);

        // 2. JAGA JARAK
        float distance = Vector2.Distance(transform.position, player.position);

        if (distance > stoppingDistance)
        {
            // Maju ngedeketin Player
            transform.position = Vector2.MoveTowards(transform.position, player.position, speed * Time.deltaTime);
        }
        else if (distance < retreatDistance)
        {
            // Mundur ketakutan kalau Player terlalu dekat
            transform.position = Vector2.MoveTowards(transform.position, player.position, -speed * Time.deltaTime);
        }

        // 3. NEMBAK
        if (Time.time > nextShotTime && enemyBulletPrefab != null)
        {
            Instantiate(enemyBulletPrefab, transform.position, transform.rotation);
            nextShotTime = Time.time + timeBtwShots;
        }
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        if (health <= 0) Die();
    }

    void Die()
    {
        PlayerController p = Object.FindFirstObjectByType<PlayerController>();
        if (p != null) p.AddCoins(coinValue);
        Destroy(gameObject);
    }
}