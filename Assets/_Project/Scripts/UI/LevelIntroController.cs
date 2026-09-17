using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class LevelIntroController : MonoBehaviour
{
    [SerializeField] private GameObject introPanel;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text bodyText;
    [SerializeField] private Image introImage;
    [SerializeField] private GameObject continueButton;

    private bool dismissed;

    void Awake()
    {
        introPanel.SetActive(false);
    }

    public IEnumerator Show(LevelIntro intro)
    {
        dismissed = false;

        titleText.text = intro.title;
        bodyText.text = intro.body;

        introImage.sprite = intro.image;
        introImage.gameObject.SetActive(intro.image != null);

        introPanel.SetActive(true);
        Time.timeScale = 0f;

        EventSystem.current.SetSelectedGameObject(continueButton);

        while (!dismissed)
            yield return null;

        introPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void Dismiss()
    {
        dismissed = true;
    }
}