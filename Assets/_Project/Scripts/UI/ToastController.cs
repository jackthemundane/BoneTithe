using System.Collections;
using TMPro;
using UnityEngine;

public class ToastController : MonoBehaviour
{
    [SerializeField] private GameObject toastPanel;
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private float toastDuration = 2.5f;
    [SerializeField] private string gateUnlockedMessage = "The gate is open";

    private GameContext context;
    private Coroutine activeToast;

    void Awake()
    {
        toastPanel.SetActive(false);
    }

    public void Initialize(GameContext gameContext)
    {
        Unsubscribe();

        context = gameContext;
        context.State.OnGateUnlocked += HandleGateUnlocked;
    }

    public void Unsubscribe()
    {
        if (context == null)
            return;

        context.State.OnGateUnlocked -= HandleGateUnlocked;
    }

    public void Show(string message)
    {
        if (activeToast != null)
            StopCoroutine(activeToast);

        activeToast = StartCoroutine(ShowSequence(message));
    }

    private IEnumerator ShowSequence(string message)
    {
        messageText.text = message;
        toastPanel.SetActive(true);

        yield return new WaitForSeconds(toastDuration);

        toastPanel.SetActive(false);
        activeToast = null;
    }

    private void HandleGateUnlocked()
    {
        Show(gateUnlockedMessage);
    }

    void OnDestroy()
    {
        Unsubscribe();
    }
}