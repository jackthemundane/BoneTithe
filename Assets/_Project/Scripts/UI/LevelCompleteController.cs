using TMPro;
using UnityEngine;

public class LevelCompleteController : MonoBehaviour
{
    [SerializeField] private GameObject completePanel;
    [SerializeField] private TMP_Text headingText;
    [SerializeField] private TMP_Text levelScoreText;
    [SerializeField] private TMP_Text totalScoreText;

    void Awake()
    {
        completePanel.SetActive(false);
    }

    public void Show(int levelNumber, int totalLevels, int levelScore, int totalScore)
    {
        headingText.text = $"Level {levelNumber} of {totalLevels} Cleared";
        levelScoreText.text = $"Level Score: {levelScore}";
        totalScoreText.text = $"Total: {totalScore}";

        completePanel.SetActive(true);
    }

    public void Hide()
    {
        completePanel.SetActive(false);
    }
}