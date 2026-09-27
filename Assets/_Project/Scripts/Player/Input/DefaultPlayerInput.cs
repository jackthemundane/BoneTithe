using UnityEngine;
using UnityEngine.InputSystem;

public class DefaultPlayerInput : IPlayerInput
{
    public Vector2Int ReadDirection()
    {
        Vector2Int fromKeyboard = ReadKeyboard();

        if (fromKeyboard != Vector2Int.zero)
        {
            return fromKeyboard;
        }

        return ReadGamepad();
    }

    public bool WasDropPressed()
    {
        Keyboard kb = Keyboard.current;

        if (kb != null && kb.spaceKey.wasPressedThisFrame)
        {
            return true;
        }

        Gamepad pad = Gamepad.current;

        return pad != null && pad.buttonSouth.wasPressedThisFrame;
    }

    private Vector2Int ReadKeyboard()
    {
        Keyboard kb = Keyboard.current;

        if (kb == null)
        {
            return Vector2Int.zero;
        }

        if (kb.wKey.isPressed || kb.upArrowKey.isPressed)
        {
            return Vector2Int.up;
        }

        if (kb.sKey.isPressed || kb.downArrowKey.isPressed)
        {
            return Vector2Int.down;
        }

        if (kb.aKey.isPressed || kb.leftArrowKey.isPressed)
        {
            return Vector2Int.left;
        }

        if (kb.dKey.isPressed || kb.rightArrowKey.isPressed)
        {
            return Vector2Int.right;
        }

        return Vector2Int.zero;
    }

    private Vector2Int ReadGamepad()
    {
        Gamepad pad = Gamepad.current;

        if (pad == null)
        {
            return Vector2Int.zero;
        }

        // D-pad first — it's already discrete, which suits a grid
        if (pad.dpad.up.isPressed)
        {
            return Vector2Int.up;
        }

        if (pad.dpad.down.isPressed)
        {
            return Vector2Int.down;
        }

        if (pad.dpad.left.isPressed)
        {
            return Vector2Int.left;
        }

        if (pad.dpad.right.isPressed)
        {
            return Vector2Int.right;
        }

        // Left stick, with a deadzone and a dominant-axis rule
        Vector2 stick = pad.leftStick.ReadValue();

        if (stick.magnitude < 0.4f)
        {
            return Vector2Int.zero;
        }

        if (Mathf.Abs(stick.x) > Mathf.Abs(stick.y))
        {
            return stick.x > 0 ? Vector2Int.right : Vector2Int.left;
        }

        return stick.y > 0 ? Vector2Int.up : Vector2Int.down;
    }
}