using UnityEngine;
using TMPro;


public class Level2Manager : MonoBehaviour
{
    [Header("Game Objects")]
    public GameObject ikan; // Tarik objek ikan ke sini
    
    [Header("UI Elements")]
    public TextMeshProUGUI clueText;
    public TextMeshProUGUI interactText;

    private int kucingDiusir = 0;
    private int barangTerkumpul = 0;
    private int totalBarang = 3; // 1 Ikan + 2 Kucing

    void Start()
    {
        interactText.gameObject.SetActive(false);
        ikan.tag = "Untagged"; // Kunci ikannya di awal
        clueText.text = "Clue: Usir 2 kucing yang ngerubungin ikan!";
    }

    public void CatShooed()
    {
        kucingDiusir++;
        // Cek kalau kedua kucing udah diusir
        if (kucingDiusir >= 2)
        {
            ikan.tag = "Collectible"; // Buka kunci ikan
            clueText.text = "Clue: Ambil ikan, lalu tangkap 2 kucing yang kabur!";
        }
    }

    public void ItemCollected()
    {
        barangTerkumpul++;
        clueText.text = "Terkumpul: " + barangTerkumpul + " / " + totalBarang;

        if (barangTerkumpul >= totalBarang)
        {
            clueText.text = "Level 2 Selesai! Lanjut bos!";
            // Pindah ke level 3 kalau ada
        }
    }
}