using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAI_Type_Gunner : MonoBehaviour
{
    [SerializeField] Transform m_target;
    public GameObject m_bullet;
    float fireCountDown, fireRate;
    Vector2 direction;
    public float bulletSpeed = 10f;

    Enemy_Static baseStatic;
    private void Start()
    {
        baseStatic = GetComponent<Enemy_Static>();
        fireRate = 0.3f;
        fireCountDown = fireRate;
        m_target = GameObject.FindGameObjectWithTag("Player").transform;
    }
    private void Update()
    {
        if (baseStatic.isDeath) return;
        FireCount();
    }

    void FireCount()
    {
        fireCountDown -= Time.deltaTime;
        if (fireCountDown <= 0)
        {
            StartCoroutine(Fire());
            fireCountDown = 1f / fireRate;
        }
    }

    void Seeking()
    {
        direction = m_target.position - transform.position;
    }

    IEnumerator Fire()
    {
        Seeking();
        GameObject instance_Bullet = (GameObject)Instantiate(m_bullet, transform.position, Quaternion.identity);
        Bullet m_bulletOnShot = instance_Bullet.GetComponent<Bullet>();
        instance_Bullet.GetComponent<Enemy_Bullet>().GetDamageStats(baseStatic.damage);
        Rigidbody2D bulletRB = m_bulletOnShot.GetComponent<Rigidbody2D>();
        bulletRB.AddForce(bulletSpeed * direction.normalized, ForceMode2D.Impulse);
        yield return new WaitForSeconds(0.1f);
    }
}
