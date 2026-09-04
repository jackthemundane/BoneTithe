using UnityEngine;

public class Crypt
{
    public Vector2Int Cell { get; private set; }
    public bool IsDestroyed { get; private set; }
    public int LivingZombies { get; set; }

    private float spawnTimer;

    public Crypt(Vector2Int cell)
    {
        Cell = cell;
        IsDestroyed = false;
        LivingZombies = 0;
        spawnTimer = 0f;
    }

    public void Destroy()
    {
        IsDestroyed = true;
    }

    public void ResetForRespawn()
    {
        LivingZombies = 0;
        spawnTimer = 0f;
    }

    // Returns true when this crypt is ready to spawn
    public bool Tick(float deltaTime, float interval, int maxZombies)
    {
        if (IsDestroyed)
            return false;

        if (LivingZombies >= maxZombies)
            return false;

        spawnTimer += deltaTime;

        if (spawnTimer < interval)
            return false;

        spawnTimer = 0f;
        return true;
    }
}