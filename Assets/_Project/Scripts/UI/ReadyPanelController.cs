using UnityEngine;

public class ReadyPanelController : MonoBehaviour
{
    [SerializeField] private GameObject readyPanel;

    private GameContext context;

    public void Initialize(GameContext gameContext)
    {
        Unsubscribe();

        context = gameContext;
        context.State.OnReadyChanged += HandleReadyChanged;

        readyPanel.SetActive(!context.State.IsReady);
    }

    public void Unsubscribe()
    {
        if (context == null)
            return;

        context.State.OnReadyChanged -= HandleReadyChanged;
    }

    private void HandleReadyChanged()
    {
        readyPanel.SetActive(!context.State.IsReady);
    }

    void OnDestroy()
    {
        Unsubscribe();
    }
}