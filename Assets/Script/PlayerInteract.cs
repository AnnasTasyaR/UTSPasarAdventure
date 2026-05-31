using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    [Header("Interaction Settings")]
    public float interactRange = 3f; // Jarak maksimal buat ngambil barang
    public Camera playerCamera;      // Kamera dari First Person Controller
    public GameManager gameManager;  // Referensi ke GameManager

    void Update()
    {
        RaycastHit hit;
        
        // Nembakin raycast dari posisi kamera ke arah depan
        if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out hit, interactRange))
        {
            // Kalau raycast nabrak objek dengan tag "Collectible"
            if (hit.collider.CompareTag("Collectible"))
            {
                // Munculin teks "Tekan E"
                gameManager.interactText.gameObject.SetActive(true);

                // Kalau user tekan E
                if (Input.GetKeyDown(KeyCode.E))
                {
                    // Hancurkan (ambil) objek dari scene
                    Destroy(hit.collider.gameObject);
                    
                    // Lapor ke GameManager kalau barang berhasil diambil
                    gameManager.ItemCollected();
                    
                    // Hilangkan teks "Tekan E"
                    gameManager.interactText.gameObject.SetActive(false);
                }
            }
            else
            {
                // Kalau nabrak objek lain (tembok, meja), sembunyikan teks
                gameManager.interactText.gameObject.SetActive(false);
            }
        }
        else
        {
            // Kalau gak nabrak apa-apa, sembunyikan teks
            gameManager.interactText.gameObject.SetActive(false);
        }
    }
}