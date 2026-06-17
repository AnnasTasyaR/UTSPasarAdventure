using UnityEngine;
using UnityEngine.InputSystem; // Wajib ditambahin buat input system baru

public class PlayerInteract : MonoBehaviour
{
    [Header("Interaction Settings")]
    public float interactRange = 5f; // Gw gedein ke 5f biar di HP lebih gampang sentuhnya
    public Camera playerCamera;      
    public GameManager gameManager;  

    // FUNGSI BARU KHUSUS ANDROID:
    // Fungsi ini bakal dipanggil pas jempol lu ngetap tombol "AMBIL" di layar HP
    public void AmbilBarangViaHP()
    {
        RaycastHit hit;
        
        if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out hit, interactRange))
        {
            if (hit.collider.CompareTag("Collectible"))
            {
                Destroy(hit.collider.gameObject);
                gameManager.ItemCollected();
                gameManager.interactText.gameObject.SetActive(false);
            }
        }
    }

    void Update()
    {
        RaycastHit hit;
        
        if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out hit, interactRange))
        {
            if (hit.collider.CompareTag("Collectible"))
            {
                // Teks bantuan diganti biar relevan buat PC dan HP
                gameManager.interactText.text = "Tap AMBIL / Tekan E";
                gameManager.interactText.gameObject.SetActive(true);

                // Input khusus PC (Keyboard E) pake sistem baru biar gak error merah
                if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
                {
                    AmbilBarangViaHP(); // Manggil fungsi yang sama
                }
            }
            else
            {
                gameManager.interactText.gameObject.SetActive(false);
            }
        }
        else
        {
            gameManager.interactText.gameObject.SetActive(false);
        }
    }
}