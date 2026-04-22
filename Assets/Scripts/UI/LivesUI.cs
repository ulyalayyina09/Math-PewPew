using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class LivesUI : MonoBehaviour
{
    public Health playerHealth; // Taruh Player di sini
    public GameObject heartPrefab; // Taruh Prefab HeartIcon di sini
    
    private List<GameObject> hearts = new List<GameObject>();

    void Update()
    {
        // Pastikan jumlah icon jantung di layar sama dengan currentLives
        SyncHearts();
    }

    void SyncHearts()
    {
        float spacing = 70f; // Jarak antar jantung, sesuaikan dengan lebar gambar kamu

        while (hearts.Count < playerHealth.currentLives)
        {
            float xPos = hearts.Count * spacing;
            GameObject newHeart = Instantiate(heartPrefab, transform);
            
            // Atur posisi manual: jantung ke-1 di 0, ke-2 di 70, ke-3 di 140, dst.
            RectTransform rt = newHeart.GetComponent<RectTransform>();
            rt.anchoredPosition = new Vector3(hearts.Count * spacing, 0, 0);
            
            hearts.Add(newHeart);
        }

        while (hearts.Count > playerHealth.currentLives)
        {
            GameObject lastHeart = hearts[hearts.Count - 1];
            hearts.Remove(lastHeart);
            Destroy(lastHeart);
        }
    }
}