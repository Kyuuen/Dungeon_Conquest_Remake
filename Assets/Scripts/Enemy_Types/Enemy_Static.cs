using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Static : MonoBehaviour
{
    public float speed;
    public float maxHealth;
    public float damage;
    public int bounty;
    public float healing;

    public bool isBoss;

    float health;

    public float healthModifier;
    public float bountyModifier;
    public float healingModifier;
    public float damageModifier;

    Animator animator;

    public Transform enemyGFX;
    Rigidbody2D rb;

    EnemyAI_Type_Boss bossScripts;
    [HideInInspector] public bool isDeath;

    //heal drop rate
    float dropRate = 10f;
    private void Awake()
    {
        isDeath = false;
        animator = GetComponent<Animator>();
        animator.SetBool("isDeath", false);
        rb = GetComponent<Rigidbody2D>();
        bossScripts = GetComponent<EnemyAI_Type_Boss>();
        if (bossScripts != null) bossScripts.enabled = true;
    }

    public float GetCurrentHealth()
    {
        return health;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(health <=0) return;
        if (collision.gameObject.CompareTag("Player") && collision.gameObject.GetComponent<Player>().invincibleTime <= 0)
        {
            collision.gameObject.GetComponent<Player>().GetDamage(damage);
        }
    }

    public void GetDamage(float damage)
    {
        if(isDeath) return;
        if (isBoss)
        {
            //Debug.Log("The boss is taking damage: " + damage);
        }
        health -= damage;
        if (health <= 0)
        {
            isDeath = true;
            GameObject moneySpawn = (GameObject)Instantiate(GameAssets.I.money, transform.position, Quaternion.identity);
            moneySpawn.GetComponent<Money>().GetValue(bounty);
            Level_Spawner.enemiesKilledThisLevel++;
            rb.drag = 1000f;
            if(Random.Range(0,100) <= dropRate) Instantiate(GameAssets.I.healPortion, transform.position, Quaternion.identity);
            if (isBoss) { GameManager.playerWin = true; }
            animator.SetBool("isDeath", true);
            Destroy(gameObject, 1f);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (health <= 0) return;
        if (collision.CompareTag("Enemy"))
        {
            collision.GetComponent<Enemy_Static>().health += healing;
        }
    }
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (health <= 0) return;
        if (collision.gameObject.CompareTag("Player") && collision.gameObject.GetComponent<Player>().invincibleTime <= 0)
        {
            collision.gameObject.GetComponent<Player>().GetDamage(damage);
        }
    }

    private void FixedUpdate()
    {
        if (enemyGFX == null) return;
        if(rb.velocity.x > 0)
        {
            enemyGFX.localScale = new Vector3(1f,1f,1f);
        }else if(rb.velocity.x < 0)
        {
            enemyGFX.localScale = new Vector3(-1f, 1f, 1f);
        }
    }

    public void LevelModify(int level)
    {
        maxHealth += level * healthModifier;
        health = maxHealth;
        bounty += (int)(level * bountyModifier);
        healing += level * healingModifier;
        damage += level * damageModifier;
    }
}
