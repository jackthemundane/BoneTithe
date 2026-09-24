using UnityEngine;

public class PlayerAuraVisual : MonoBehaviour
{
    [SerializeField] private GameObject auraEffect;
    [SerializeField] private GameObject carriedKeg;
    [SerializeField] private AudioSource auraAudio;

    private GameContext context;

    public void Initialize(GameContext gameContext)
    {
        context = gameContext;
        context.State.OnAuraChanged += HandleAuraChanged;
        context.State.OnKegChanged += HandleKegChanged;
        context.State.OnPlayerDied += StopAuraAudio;
        context.State.OnGameOver += StopAuraAudio;
        context.State.OnLevelComplete += StopAuraAudio;

        carriedKeg.SetActive(context.State.HasKeg);
        auraEffect.SetActive(context.State.AuraActive);
    }

    private void HandleAuraChanged()
    {
        auraEffect.SetActive(context.State.AuraActive);

        if (context.State.AuraActive)
        {
            auraAudio.Play();
        }
        else
        {
            auraAudio.Stop();
        }
    }

    private void HandleKegChanged()
    {
        carriedKeg.SetActive(context.State.HasKeg);
    }

    private void StopAuraAudio()
    {
        auraAudio.Stop();
    }

    void OnDestroy()
    {
        if (context == null)
        {
            return;
        }

        context.State.OnAuraChanged -= HandleAuraChanged;
        context.State.OnKegChanged -= HandleKegChanged;
        context.State.OnPlayerDied -= StopAuraAudio;
        context.State.OnGameOver -= StopAuraAudio;
        context.State.OnLevelComplete -= StopAuraAudio;
    }
}