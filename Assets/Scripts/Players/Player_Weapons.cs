using System.Collections;
using System.Net.Http.Headers;
using UnityEngine;

public class Player_Weapons : MonoBehaviour
{
    [Header("Attributes")]
    public float level;
    public float range = 10f;
    public float fireRate = 1f;
    [HideInInspector] public float fireCountDown = 0f;
    public float damage = 10f;
    [Header("Unity Setup fields")]
    public string enemyTag = "Enemy";
    public Transform m_target;
    public GameObject bulletPrefabs;
    public Transform firePoint;
    public float bulletSpeed;

    [Header("Weapon Modifier fields")]
    public float rangeModifier;
    public float damageModifier;
    public float fireRateModifier;

    [HideInInspector] public Vector2 direction;

    public bool isShotgun;
    public float critChance;

    public string weaponEffect;
    void Start()
    {
        //rb = GetComponent<Rigidbody2D>();
        InvokeRepeating("UpdateTarget", 0f, 0.1f);
    }

    void UpdateTarget()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag(enemyTag);
        //Find the nearest enemy
        float shortestDistance = Mathf.Infinity;
        GameObject nearestEnemy = null;
        foreach (GameObject enemy in enemies)
        {
            float distanceToEnemy = Vector2.Distance(transform.position, enemy.transform.position);
            if (distanceToEnemy < shortestDistance)
            {
                shortestDistance = distanceToEnemy;
                nearestEnemy = enemy;
            }
        }
        //Lock on to the nearest enemy
        if (nearestEnemy != null && shortestDistance <= range)
        {
            m_target = nearestEnemy.transform;
        }
        //Stop tracking if the enemy is out of range
        if (shortestDistance > range)
        {
            m_target = null;
        }
    }

    // Update is called once per frame
    public virtual void Update()
    {
        if (m_target == null) return;
        if (m_target.GetComponent<Enemy_Static>().GetCurrentHealth() <= 0)
        {
            m_target = null;
            return;
        }
        else
        {
            if (fireCountDown <= 0f && !isShotgun)
            {
                StartCoroutine(Shoot());
                fireCountDown = 1f / fireRate;
            }
        }
        fireCountDown -= Time.deltaTime;
    }

    private void FixedUpdate()
    {
        if(m_target == null) return;
        Vector2 dir = (Vector2)(m_target.position - transform.position);
        float angle = Mathf.Atan2 (dir.y, dir.x) * Mathf.Rad2Deg;
        Quaternion rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        transform.rotation = rotation;
    }

    public void Seeking()
    {
        direction = m_target.position - transform.position;
    }

    IEnumerator Shoot()
    {
        Seeking();
        AudioManager.Instance.PlayGunSFX(weaponEffect);
        GameObject bulletGo = (GameObject)Instantiate(bulletPrefabs, firePoint.position, firePoint.rotation);
        bulletGo.transform.localScale = bulletPrefabs.transform.localScale;

        //Change Bullet Rotation
        Vector2 dir = (Vector2)(m_target.position - transform.position);
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        Quaternion rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        bulletGo.transform.rotation = rotation;

        Bullet bullet = bulletGo.GetComponent<Bullet>();
        if (bulletGo.GetComponent<Player_Bullet>().type == "sniper") bulletGo.GetComponent<Player_Bullet>().piercing += (int)level - 1;
        bulletGo.GetComponent<Player_Bullet>().GetDamageStatic(damage, critChance);
        Rigidbody2D bulletRB = bullet.GetComponent<Rigidbody2D>();
        bulletRB.AddForce(bulletSpeed * direction.normalized, ForceMode2D.Impulse);
        yield return new WaitForSeconds(0.1f);

    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, range);
    }

    public virtual void StatsModify(int level)
    {
        this.level = level;
        range += rangeModifier * level;
        damage += damageModifier * level;
        fireRate += fireRateModifier * level;
    }
}
