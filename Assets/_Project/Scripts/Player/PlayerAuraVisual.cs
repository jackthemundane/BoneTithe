using UnityEngine;

public class PlayerAuraVisual : MonoBehaviour
{
    [SerializeField] private GameObject auraEffect;
    [SerializeField] private GameObject carriedKeg;

    private GameContext context;

    public void Initialize(GameContext gameContext)
    {
        context = gameContext;
        context.State.OnAuraChanged += HandleAuraChanged;

        context.State.OnKegChanged += HandleKegChanged;
        carriedKeg.SetActive(context.State.HasKeg);

        auraEffect.SetActive(context.State.AuraActive);
    }

    private void HandleAuraChanged()
    {
        auraEffect.SetActive(context.State.AuraActive);
    }

    private void HandleKegChanged()
    {
        carriedKeg.SetActive(context.State.HasKeg);
    }

    void OnDestroy()
    {
        if (context == null)
            return;

        context.State.OnAuraChanged -= HandleAuraChanged;
        context.State.OnKegChanged -= HandleKegChanged;
    }
}