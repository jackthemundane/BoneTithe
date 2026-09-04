using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraSwitcher : MonoBehaviour
{
    [SerializeField] private CinemachineCamera followCamera;
    [SerializeField] private CinemachineCamera overviewCamera;

    private bool showingOverview;

    void Update()
    {
        bool pressed = false;

        if (Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame)
            pressed = true;

        if (Gamepad.current != null && Gamepad.current.selectButton.wasPressedThisFrame)
            pressed = true;

        if (pressed)
            Toggle();
    }

    private void Toggle()
    {
        showingOverview = !showingOverview;

        followCamera.Priority = showingOverview ? 0 : 10;
        overviewCamera.Priority = showingOverview ? 10 : 0;
    }
}