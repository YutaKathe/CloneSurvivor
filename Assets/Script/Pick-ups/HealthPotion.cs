using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthPotion : Pickup, ICollectible
{
    public int healthToRestore;

    public void Collect(PlayerStats player)
    {
        player.RestoreHealth(healthToRestore);
    }
}