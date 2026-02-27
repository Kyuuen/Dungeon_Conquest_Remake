using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Bullet : Bullet
{
    private float damage;

    public void GetDamageStats(float damage)
    {
        this.damage = damage;
    }
    public override void OnTriggerEnter2D(Collider2D collision)
    {
        base.OnTriggerEnter2D(collision);
        if (collision.CompareTag("Player") && !collision.isTrigger) {
            collision.GetComponent<Player>().GetDamage(damage);
            Destroy(gameObject);
        }
    }
}
