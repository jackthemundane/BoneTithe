using UnityEngine;
using UnityEngine.InputSystem;

public class KeyboardSchemeInput : IPlayerInput
{
    private readonly Key up;
    private readonly Key down;
    private readonly Key left;
    private readonly Key right;
    private readonly Key drop;

    public KeyboardSchemeInput(Key up, Key down, Key left, Key right, Key drop)
    {
        this.up = up;
        this.down = down;
        this.left = left;
        this.right = right;
        this.drop = drop;
    }

    public Vector2Int ReadDirection()
    {
        Keyboard kb = Keyboard.current;

        if (kb == null)
        {
            return Vector2Int.zero;
        }

        if (kb[up].isPressed)
        {
            return Vector2Int.up;
        }

        if (kb[down].isPressed)
        {
            return Vector2Int.down;
        }

        if (kb[left].isPressed)
        {
            return Vector2Int.left;
        }

        if (kb[right].isPressed)
        {
            return Vector2Int.right;
        }

        return Vector2Int.zero;
    }

    public bool WasDropPressed()
    {
        Keyboard kb = Keyboard.current;

        return kb != null && kb[drop].wasPressedThisFrame;
    }
}