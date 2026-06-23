// SplashScreenManager.cs
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class SplashScreenManager : MonoBehaviour
{
    [Header("UI Elements")]
    public Image backgroundImage;
    public Slider loadingBar;        // opsional
    public CanvasGroup canvasGroup;  // untuk fade effect

    [Header("Settings")]
    public string nextSceneName = "MainMenu";
    public float displayDuration = 3f;  // berapa lama splash ditampilkan
    public float fadeDuration = 1f;

    void Start()
    {
        StartCoroutine(SplashSequence());
    }

    IEnumerator SplashSequence()
    {
        // Fade In
        yield return StartCoroutine(Fade(0f, 1f));

        // Tahan beberapa detik
        yield return new WaitForSeconds(displayDuration);

        // Fade Out
        yield return StartCoroutine(Fade(1f, 0f));

        // Pindah ke Main Menu
        SceneManager.LoadScene(nextSceneName);
    }

    IEnumerator Fade(float from, float to)
    {
        float elapsed = 0f;
        canvasGroup.alpha = from;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(from, to, elapsed / fadeDuration);
            yield return null;
        }

        canvasGroup.alpha = to;
    }
}