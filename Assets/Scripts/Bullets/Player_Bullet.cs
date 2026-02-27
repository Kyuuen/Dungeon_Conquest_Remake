using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Player_Bullet : Bullet
{
    public string type;
    private float damage;
    public int piercing;
    int piercedNum;
    [SerializeField] bool isCriticalHit;

    private void Awake()
    {
        piercedNum = 0;
        isCriticalHit = false;
    }

    public void GetDamageStatic(float damage, float critChance)
    {
        this.damage = damage;
        if ((Random.Range(0, 100) < critChance)) 
        { 
            isCriticalHit = true;
            this.damage *= 1.75f; 
        }
    }

    public override void OnTriggerEnter2D(Collider2D collision)
    {
        base.OnTriggerEnter2D(collision);
        if(piercing == 0)
        {
            if (collision.CompareTag("Enemy"))
            {
                collision.GetComponent<Enemy_Static>().GetDamage(damage);
                DamagePopup.Create(collision.gameObject.transform.position, damage, isCriticalHit);
                Destroy(gameObject);
            }
        }
        else
        {
            if (collision.CompareTag("Enemy") && piercedNum < piercing)
            {
                collision.GetComponent<Enemy_Static>().GetDamage(damage);
                DamagePopup.Create(collision.gameObject.transform.position, damage, isCriticalHit);
                piercedNum++;
            }
            if (piercedNum == piercing) { Destroy(gameObject); }
        }
    }
}
