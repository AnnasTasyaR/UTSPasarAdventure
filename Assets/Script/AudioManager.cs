using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    private AudioSource audioSource;

    void Awake()
    {
        // Trik agar objek ini tidak hancur saat pindah scene (Singleton Pattern)
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            audioSource = GetComponent<AudioSource>();
        }
        else
        {
            Destroy(gameObject); // Hancurkan duplikat jika kembali ke Main Menu
        }
    }

    void Start()
    {
        // Cek pengaturan audio terakhir yang disimpan player (default: 1 / Nyala)
        int audioSetting = PlayerPrefs.GetInt("AudioEnabled", 1);
        SetAudioMute(audioSetting == 0);
    }

    public void SetAudioMute(bool isMuted)
    {
        if (audioSource != null)
        {
            audioSource.mute = isMuted;
        }
    }
}