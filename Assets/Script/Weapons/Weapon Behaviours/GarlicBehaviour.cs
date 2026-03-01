using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GarlicBehaviour : MeleeWeaponBehaviour
{
    public float damageTickRate = 0.5f;
    Dictionary<GameObject, float> enemyTimers;

    protected override void Start()
    {
        base.Start();
        enemyTimers = new Dictionary<GameObject, float>();
    }

    protected override void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Enemy"))
        {
            EnemyStats enemy = col.GetComponent<EnemyStats>();
            enemy.TakeDamage(GetCurrentDamage());
            enemyTimers[col.gameObject] = Time.time + damageTickRate;
        }
    }

    void OnTriggerStay2D(Collider2D col)
    {
        if (col.CompareTag("Enemy"))
        {
            if (enemyTimers.ContainsKey(col.gameObject) && Time.time >= enemyTimers[col.gameObject])
            {
                EnemyStats enemy = col.GetComponent<EnemyStats>();
                enemy.TakeDamage(GetCurrentDamage());
                enemyTimers[col.gameObject] = Time.time + damageTickRate;
            }
        }
    }
}