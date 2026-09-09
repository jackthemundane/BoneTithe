using UnityEngine;

public class Crypt
{
    public Vector2Int Cell { get; private set; }
    public bool IsDestroyed { get; private set; }
    public int LivingZombies { get; set; }

    private float spawnTimer;
    private bool hasSpawned;

    public Crypt(Vector2Int cell)
    {
        Cell = cell;
        IsDestroyed = false;
        LivingZombies = 0;
        spawnTimer = 0f;
        hasSpawned = false;
    }

    public void Destroy()
    {
        IsDestroyed = true;
    }

    public void ResetForRespawn()
    {
        LivingZombies = 0;
        spawnTimer = 0f;
        hasSpawned = false;
    }

    public bool Tick(float deltaTime, float firstInterval, float repeatInterval, int maxZombies)
    {
        if (IsDestroyed)
            return false;

        if (LivingZombies >= maxZombies)
            return false;

        spawnTimer += deltaTime;

        float interval = hasSpawned ? repeatInterval : firstInterval;

        if (spawnTimer < interval)
            return false;

        spawnTimer = 0f;
        hasSpawned = true;
        return true;
    }
}