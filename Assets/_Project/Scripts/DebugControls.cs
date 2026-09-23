using UnityEngine;
using UnityEngine.InputSystem;

public class DebugControls : MonoBehaviour
{
    [SerializeField] private bool enableCheats;

    private GameContext context;

    public void Initialize(GameContext gameContext)
    {
        context = gameContext;
    }

    void Update()
    {
#if UNITY_EDITOR
        if (!enableCheats || context == null)
            return;

        Keyboard kb = Keyboard.current;

        if (kb == null)
            return;

        if (kb.kKey.wasPressedThisFrame)
            ToggleAura();

        if (kb.lKey.wasPressedThisFrame)
            context.State.CompleteLevel();
#endif
    }

    private void ToggleAura()
    {
        if (context.State.AuraActive)
            context.State.EndAura();
        else
            context.State.ActivateAura();
    }
}