using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractLvl2 : MonoBehaviour
{
    public float interactRange = 3f;
    public Camera playerCamera;
    public Level2Manager levelManager;

    void Update()
    {
        RaycastHit hit;
        
        if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out hit, interactRange))
        {
            // SKENARIO 1: Kalau yang ditatap itu Kucing yang mau diusir
            if (hit.collider.CompareTag("Cat"))
            {
                levelManager.interactText.text = "Tekan E untuk mengusir kucing";
                levelManager.interactText.gameObject.SetActive(true);

                if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
                {
                    // Panggil fungsi lari dari kucing yang lagi ditatap
                    CatBehavior cat = hit.collider.GetComponent<CatBehavior>();
                    if (cat != null)
                    {
                        cat.UsirKucing();
                        levelManager.CatShooed(); // Lapor ke Manager
                    }
                    levelManager.interactText.gameObject.SetActive(false);
                }
            }
            // SKENARIO 2: Kalau yang ditatap itu Ikan atau Kucing yang udah jadi barang
            else if (hit.collider.CompareTag("Collectible"))
            {
                levelManager.interactText.text = "Tekan E untuk mengambil";
                levelManager.interactText.gameObject.SetActive(true);

                if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
                {
                    Destroy(hit.collider.gameObject);
                    levelManager.ItemCollected(); // Lapor ke Manager
                    levelManager.interactText.gameObject.SetActive(false);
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