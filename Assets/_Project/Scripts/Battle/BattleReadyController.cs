using TMPro;
using UnityEngine;

public class BattleReadyController : MonoBehaviour
{
    [SerializeField] private GameObject readyPanel;
    [SerializeField] private TMP_Text[] statusTexts;
    [SerializeField] private string[] promptTexts = { "Press Space", "Press Enter" };
    [SerializeField] private string readyText = "Ready!";

    void Awake()
    {
        readyPanel.SetActive(false);
    }

    public void Show()
    {
        for (int i = 0; i < statusTexts.Length; i++)
        {
            statusTexts[i].text = promptTexts[i];
        }

        readyPanel.SetActive(true);
    }

    public void SetReady(int playerIndex)
    {
        statusTexts[playerIndex].text = readyText;
    }

    public void Hide()
    {
        readyPanel.SetActive(false);
    }
}