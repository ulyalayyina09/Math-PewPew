using UnityEngine;

public class BuffItem : MonoBehaviour
{
    public enum BuffType { ExtraLife, Shield }
    public BuffType type;
    public int durationBuff;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Health playerHealth = collision.GetComponent<Health>();
            
            if (playerHealth != null)
            {
                if (type == BuffType.ExtraLife)
                {
                    // Tambah nyawa (Logic Lives)
                    playerHealth.currentLives = Mathf.Min(playerHealth.currentLives + 1, playerHealth.maximumLives);
                }
                else if (type == BuffType.Shield)
                {
                    // Aktifkan invincibility bawaan script Health selama 5 detik
                    StartCoroutine(ApplyShield(playerHealth));
                    // Kita sembunyikan dulu visualnya supaya coroutine bisa selesai
                    GetComponent<SpriteRenderer>().enabled = false;
                    GetComponent<Collider2D>().enabled = false;
                    return; 
                }
            }
            Destroy(gameObject);
        }
    }

    System.Collections.IEnumerator ApplyShield(Health health)
    {
        float originalTime = health.invincibilityTime;
        health.invincibilityTime = 5f; 
        
        // Ambil sprite renderer player buat ganti warna
        SpriteRenderer sr = health.GetComponent<SpriteRenderer>();
        
        health.TakeDamage(0); // Aktifkan kebal
        
        if (sr != null) 
        {
            // Cara set opacity jadi 50% (0.5f)
            Color c = sr.color;
            c.a = 0.5f; 
            sr.color = c;
        }

        yield return new WaitForSeconds(durationBuff);

        if (sr != null) 
        {
            // Balikin ke 100% (1.0f)
            Color c = sr.color;
            c.a = 1f; 
            sr.color = c;
        }
    }
}