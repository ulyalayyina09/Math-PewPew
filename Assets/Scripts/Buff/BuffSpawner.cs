using UnityEngine;

public class BuffSpawner : MonoBehaviour
{
    [Header("Daftar Buff")]
    public GameObject[] buffPrefabs; // Masukkan prefab Life dan Shield di sini

    [Header("Pengaturan Spawn")]
    public float interval = 10f; // Muncul tiap 10 detik
    public float rangeX = 5f;
    public float rangeY = 5f;

    void Start()
    {
        // Jalankan fungsi SpawnBuff berulang kali
        InvokeRepeating("SpawnBuff", 5f, interval);
    }

    void SpawnBuff()
    {
        if (buffPrefabs.Length == 0) return;

        // Pilih buff secara acak dari list
        int index = Random.Range(0, buffPrefabs.Length);

        // Tentukan posisi acak di sekitar spawner
        float x = Random.Range(-rangeX, rangeX);
        float y = Random.Range(-rangeY, rangeY);
        Vector3 pos = new Vector3(transform.position.x + x, transform.position.y + y, 0);

        // Munculkan buff-nya
        Instantiate(buffPrefabs[index], pos, Quaternion.identity);
    }
}