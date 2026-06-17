using UnityEngine;
using UnityEngine.InputSystem; 

public class PlayerInteractLvl2 : MonoBehaviour
{
    [Header("Interaction Settings")]
    public float interactRange = 5f;
    public Camera playerCamera;
    public Level2Manager levelManager;

    // Fungsi khusus yang dicolok ke Tombol "AKSI" di layar HP
    public void ActionViaHP()
    {
        RaycastHit hit;
        if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out hit, interactRange))
        {
            // Kalau laser nembak objek ber-tag Cat (Kucing)
            if (hit.collider.CompareTag("Cat"))
            {
                CatBehavior cat = hit.collider.GetComponent<CatBehavior>();
                if (cat != null)
                {
                    cat.UsirKucing(); // Perintahkan kucing buat lari
                    levelManager.CatShooed(); // Lapor ke manager kalau kucing berkurang
                    levelManager.interactText.gameObject.SetActive(false); // Matikan teks
                }
            }
        }
    }

    void Update()
    {
        RaycastHit hit;
        
        // Nembakin laser dari pandangan player
        if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out hit, interactRange))
        {
            // Cek apakah objek yang ditatap punya tag "Cat"
            if (hit.collider.CompareTag("Cat"))
            {
                levelManager.interactText.text = "Tap AKSI / Tekan E (Usir Kucing)";
                levelManager.interactText.gameObject.SetActive(true);

                // Kontrol buat di PC Desktop (Tombol E)
                if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
                {
                    ActionViaHP(); // Jalankan fungsi usir
                }
            }
            else
            {
                levelManager.interactText.gameObject.SetActive(false);
            }
        }
        else
        {
            levelManager.interactText.gameObject.SetActive(false);
        }
    }
}