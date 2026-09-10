using UnityEngine;

public class PlayerAuraVisual : MonoBehaviour
{
    [SerializeField] private GameObject auraEffect;

    private GameContext context;

    public void Initialize(GameContext gameContext)
    {
        context = gameContext;
        context.State.OnAuraChanged += HandleAuraChanged;

        auraEffect.SetActive(context.State.AuraActive);
    }

    private void HandleAuraChanged()
    {
        auraEffect.SetActive(context.State.AuraActive);
    }

    void OnDestroy()
    {
        if (context == null)
            return;

        context.State.OnAuraChanged -= HandleAuraChanged;
    }
}