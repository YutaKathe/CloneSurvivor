using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExperienceGem : Pickup, ICollectible
{
    public int experienceGranted;

    public void Collect(PlayerStats player)
    {
        player.IncreaseExperience(experienceGranted);
    }
}