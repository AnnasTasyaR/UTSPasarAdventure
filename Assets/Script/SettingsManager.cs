using UnityEngine;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    [Header("UI Components")]
    public Toggle audioToggle;
    public Slider sensitivitySlider;
    public GameObject settingsPanel;
    
    // TAMBAHAN BARU: Buat nyimpen referensi tombol settings
    public GameObject tombolBukaSettings; 

    void Start()
    {
        int audioSetting = PlayerPrefs.GetInt("AudioEnabled", 1);
        audioToggle.isOn = (audioSetting == 1);

        float savedSensitivity = PlayerPrefs.GetFloat("CameraSensitivity", 1.0f);
        sensitivitySlider.value = savedSensitivity;

        audioToggle.onValueChanged.AddListener(OnAudioToggleChanged);
        sensitivitySlider.onValueChanged.AddListener(OnSensitivityChanged);
    }

    void OnAudioToggleChanged(bool isOn)
    {
        PlayerPrefs.SetInt("AudioEnabled", isOn ? 1 : 0);
        PlayerPrefs.Save();

        if (AudioManager.instance != null)
        {
            AudioManager.instance.SetAudioMute(!isOn);
        }
    }

    void OnSensitivityChanged(float value)
    {
        PlayerPrefs.SetFloat("CameraSensitivity", value);
        PlayerPrefs.Save();
    }

    // UPDATE: Fungsi buka tutup yang otomatis ngilangin/munculin tombol
    public void OpenSettings() 
    {
        settingsPanel.SetActive(true); // Munculin Panel
        tombolBukaSettings.SetActive(false); // Hilangkan tombol buka
    }

    public void CloseSettings() 
    {
        settingsPanel.SetActive(false); // Hilangkan Panel
        tombolBukaSettings.SetActive(true); // Munculin lagi tombol buka
    }
}
