// SplashScreenManager.cs
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class SplashScreenManager : MonoBehaviour
{
    [Header("UI Elements")]
    public Image backgroundImage;
    public Slider loadingBar;
    public CanvasGroup canvasGroup;

    [Header("Settings")]
    public string nextSceneName = "MainMenu";
    public float displayDuration = 3f;
    public float fadeDuration = 1f;

    void Start()
    {
        if (loadingBar != null)
            loadingBar.value = 0;

        StartCoroutine(SplashSequence());
    }

    IEnumerator SplashSequence()
    {
        // Fade In
        yield return StartCoroutine(Fade(0f, 1f));

        // Loading bar bergerak otomatis
        float elapsed = 0f;
        while (elapsed < displayDuration)
        {
            elapsed += Time.deltaTime;
            if (loadingBar != null)
                loadingBar.value = elapsed / displayDuration;
            yield return null;
        }

        if (loadingBar != null)
            loadingBar.value = 1f;

        // Fade Out
        yield return StartCoroutine(Fade(1f, 0f));

        // Pindah scene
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