using UnityEngine;

public class CatBehavior : MonoBehaviour
{
    public Transform titikLari; // Target posisi kucing kabur
    public float speed = 5f; // Kecepatan lari kucing
    private bool isRunning = false;

    // Fungsi ini bakal dipanggil pas player nekan E buat ngusir
    public void UsirKucing()
    {
        isRunning = true;
        // Setelah diusir, tag kucing berubah jadi Collectible biar nanti bisa dipungut
        gameObject.tag = "Collectible"; 
    }

    void Update()
    {
        // Kalau isRunning true, kucing bakal gerak ke titik lari
        if (isRunning)
        {
            // Pindahkan posisi kucing sedikit demi sedikit
            transform.position = Vector3.MoveTowards(transform.position, titikLari.position, speed * Time.deltaTime);
            
            // Bikin kucing ngadep ke arah lari
            transform.LookAt(titikLari);

            // Kalau udah nyampe (jaraknya deket banget), berhenti lari
            if (Vector3.Distance(transform.position, titikLari.position) < 0.1f)
            {
                isRunning = false;
            }
        }
    }
}