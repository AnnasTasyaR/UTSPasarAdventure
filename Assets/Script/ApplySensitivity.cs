using UnityEngine;
using StarterAssets; // Wajib panggil namespace Starter Assets FPC

public class ApplySensitivity : MonoBehaviour
{
    void Start()
    {
        // Cari komponen FirstPersonController yang nempel di PlayerCapsule
        FirstPersonController fpc = GetComponent<FirstPersonController>();

        if (fpc != null)
        {
            // Ambil data sensitivitas dari brankas PlayerPrefs (Default: 1.0)
            float customSensitivity = PlayerPrefs.GetFloat("CameraSensitivity", 1.0f);
            
            // Masukkan nilainya ke sistem rotasi Starter Assets
            fpc.RotationSpeed = customSensitivity;
            
            Debug.Log("Sensitivitas kamera berhasil diterapkan: " + customSensitivity);
        }
    }
}