using UnityEngine;
using TMPro; // Untuk ngakses TextMeshPro
using UnityEngine.SceneManagement; // Untuk pindah scene/level

public class GameManager : MonoBehaviour
{
    [Header("Game Settings")]
    public int totalItemsToCollect; // Total barang yang harus dicari
    private int itemsCollected = 0; // Jumlah barang yang udah diambil

    [Header("UI Elements")]
    public TextMeshProUGUI clueText;
    public TextMeshProUGUI interactText;

    void Start()
    {
        // Sembunyikan tulisan "Tekan E" saat game mulai
        interactText.gameObject.SetActive(false);
        UpdateClueUI();
    }

    public void ItemCollected()
    {
        itemsCollected++;
        UpdateClueUI();

        // Cek kalau barang udah kekumpul semua
        if (itemsCollected >= totalItemsToCollect)
        {
            LoadNextLevel();
        }
    }

    void UpdateClueUI()
    {
        clueText.text = "Clue: Cari ikan dan buah pisang yang terembunyi ! \nTerkumpul: " + itemsCollected + " / " + totalItemsToCollect;
    }

    void LoadNextLevel()
    {
        // Ganti "Level2" dengan nama Scene level 2 lu yang sebenarnya
        SceneManager.LoadScene("lvl2"); 
    }
}