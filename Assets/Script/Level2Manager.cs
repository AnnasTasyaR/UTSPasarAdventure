using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement; // Buat pindah ke scene Main Menu / Credit kalau game tamat

public class Level2Manager : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI clueText;
    public TextMeshProUGUI interactText;

    private int kucingDiusir = 0;
    private int totalKucing = 2; // Cuma perlu ngusir 2 kucing

    void Start()
    {
        interactText.gameObject.SetActive(false);
        clueText.text = "Clue: Usir 2 kucing yang ngerubungin makanan!";
    }

    public void CatShooed()
    {
        kucingDiusir++;
        clueText.text = "Kucing diusir: " + kucingDiusir + " / " + totalKucing;

        // KONDISI TAMAT: Kalau kedua kucing udah kabur semua
        if (kucingDiusir >= totalKucing)
        {
            clueText.text = "Selamat! Semua kucing kabur. GAME TAMAT!";
            
            // CONTOH: Kalau lu punya scene Credit atau Main Menu pas tamat, 
            // tinggal buka tanda garing (//) di bawah ini dan isi nama scenenya:
            // SceneManager.LoadScene("MainMenu"); 
        }
    }
}