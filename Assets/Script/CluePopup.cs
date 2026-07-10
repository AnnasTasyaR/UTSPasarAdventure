using UnityEngine;
using TMPro;

public class CluePopup : MonoBehaviour
{
    public GameObject panel;       // drag CluePopupPanel ke sini
    public TextMeshProUGUI clueText;
    public float autoHideDelay = 3f; // 0 = tidak auto hide

    public void ShowClue(string message)
    {
        clueText.text = message;
        panel.SetActive(true);

        if (autoHideDelay > 0)
        {
            CancelInvoke(nameof(HideClue));
            Invoke(nameof(HideClue), autoHideDelay);
        }
    }

    public void HideClue()
    {
        panel.SetActive(false);
    }
}