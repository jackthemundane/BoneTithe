using UnityEngine;

public interface IPlayerInput
{
    Vector2Int ReadDirection();
    bool WasDropPressed();
}