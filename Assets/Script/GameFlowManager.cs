using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameFlowManager : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject splashPanel;
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject loadingPanel;

    [Header("Splash Settings")]
    [SerializeField] private CanvasGroup splashCanvasGroup;
    [SerializeField] private Slider splashLoadingBar;
    [SerializeField] private float splashDisplayDuration = 3f;
    [SerializeField] private float splashFadeDuration = 1f;

    [Header("Level Loading")]
    [SerializeField] private Slider levelLoadingBar;
    [SerializeField] private string levelSceneName = "lvl1";

    private bool isLoadingLevel = false;
    private Coroutine levelLoadRoutine;

    private void Start()
    {
        // State awal: hanya splash yang aktif
        splashPanel.SetActive(true);
        mainMenuPanel.SetActive(false);
        loadingPanel.SetActive(false);

        StartCoroutine(SplashSequence());
    }

    // ---------------- SPLASH ----------------

    private IEnumerator SplashSequence()
    {
        if (splashLoadingBar != null)
            splashLoadingBar.value = 0f;

        yield return StartCoroutine(Fade(splashCanvasGroup, 0f, 1f, splashFadeDuration));

        float elapsed = 0f;
        while (elapsed < splashDisplayDuration)
        {
            elapsed += Time.deltaTime;
            if (splashLoadingBar != null)
                splashLoadingBar.value = elapsed / splashDisplayDuration;
            yield return null;
        }

        if (splashLoadingBar != null)
            splashLoadingBar.value = 1f;

        yield return StartCoroutine(Fade(splashCanvasGroup, 1f, 0f, splashFadeDuration));

        // Pindah dari splash ke menu (tanpa ganti scene)
        splashPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    private IEnumerator Fade(CanvasGroup group, float from, float to, float duration)
    {
        float elapsed = 0f;
        group.alpha = from;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            group.alpha = Mathf.Lerp(from, to, elapsed / duration);
            yield return null;
        }

        group.alpha = to;
    }

    // ---------------- MAIN MENU ----------------

    // Pasang di PlayButton -> OnClick()
    public void OnPlayButtonClicked()
    {
        if (isLoadingLevel) return;

        isLoadingLevel = true;
        mainMenuPanel.SetActive(false);
        loadingPanel.SetActive(true);

        if (levelLoadingBar != null)
            levelLoadingBar.value = 0f;

        levelLoadRoutine = StartCoroutine(LoadLevelAsync(levelSceneName));
    }

    // Pasang di QuitButton -> OnClick()
    public void OnQuitButtonClicked()
    {
        if (isLoadingLevel)
        {
            StopLevelLoading();
        }

        QuitApplication();
    }

    private void StopLevelLoading()
    {
        if (levelLoadRoutine != null)
        {
            StopCoroutine(levelLoadRoutine);
            levelLoadRoutine = null;
        }

        isLoadingLevel = false;

        if (levelLoadingBar != null)
            levelLoadingBar.value = 0f;

        loadingPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    private void QuitApplication()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private IEnumerator LoadLevelAsync(string sceneName)
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        operation.allowSceneActivation = false;

        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress / 0.9f);

            if (levelLoadingBar != null)
                levelLoadingBar.value = progress;

            if (operation.progress >= 0.9f)
            {
                if (levelLoadingBar != null)
                    levelLoadingBar.value = 1f;

                operation.allowSceneActivation = true;
            }

            yield return null;
        }

        isLoadingLevel = false;
    }
}