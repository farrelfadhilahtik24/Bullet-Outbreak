using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Pergerakan & Peluru")]
    public float speed = 5f;
    public float jumpForce = 8f;
    public GameObject bulletPrefab;
    public Transform firePoint;

    [Header("Shop, Health & Koin")]
    public int health = 3;
    public int coins = 0;
    public GameObject shopUI;

    private Rigidbody2D rb;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // KODE BARU: Kalau nyawa habis, jangan baca tombol apa pun!
        if (health <= 0) return;

        // 1. GERAK KIRI KANAN & BALIK BADAN
        float moveInput = Input.GetAxisRaw("Horizontal");
        // ... (biarkan sisa kodenya ke bawah tetap sama) ...
        rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);

        if (moveInput > 0)
        {
            transform.eulerAngles = new Vector3(0, 0, 0);
        }
        else if (moveInput < 0)
        {
            transform.eulerAngles = new Vector3(0, 180, 0);
        }

        // 2. LOMPAT
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        // 3. MENEMBAK
        if (Input.GetKeyDown(KeyCode.J) || Input.GetMouseButtonDown(0))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }

    // --- FUNGSI KOIN YANG SEMPAT HILANG ---
    public void AddCoins(int amount)
    {
        coins += amount;
        Debug.Log("Koin bertambah! Total Koin: " + coins);
    }

    // --- FUNGSI NYAWA & TOKO ---
    public void TakeDamage(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        // Munculkan layar Toko dan Pause game-nya
        if (shopUI != null) shopUI.SetActive(true);
        Time.timeScale = 0f; // 0 artinya waktu berhenti
    }

    public void BuySpeedUpgrade()
    {
        if (coins >= 10) // Harga upgrade 10 koin
        {
            coins -= 10;     // Kurangi koin
            speed += 3f;     // Tambah kecepatan gerak
            health = 3;      // Isi nyawa penuh lagi (Revive)

            shopUI.SetActive(false); // Tutup toko
            Time.timeScale = 1f;     // Unpause game
            Debug.Log("Upgrade berhasil! Kecepatan sekarang: " + speed);
        }
        else
        {
            Debug.Log("Koin tidak cukup, Bro!");
        }
    }
}