using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Cinemachine.DocumentationSortingAttribute;

public class Player_Weapon_Shotgun : Player_Weapons
{
    [Header("Attributes")]
    public int numOfBullets;

    public override void Update()
    {
        base.Update();
        if (m_target == null) return;
        if (m_target.GetComponent<Enemy_Static>().GetCurrentHealth() <= 0)
        {
            m_target = null;
            return;
        }
        else
        {
            if (fireCountDown <= 0f && isShotgun)
            {
                StartCoroutine(Fire());
                fireCountDown = 1f / fireRate;
            }
        }
    }
    IEnumerator Fire()
    {
        AudioManager.Instance.PlayGunSFX("hunter");
        for (int i = 0; i < numOfBullets; i++)
        {
            float spreadAngle = CalculateSpreadAngle();
            FireBullet(spreadAngle);
            yield return null;
        }
    }

    private float CalculateSpreadAngle()
    {
        float maxSpread = 0f;

        // Define the spread angle based on the shotgun's level
        switch (level)
        {
            case 1:
                maxSpread = 3f; // Degree of spread for level 1 shotgun
                break;
            case 2:
                maxSpread = 2f; // Degree of spread for level 2 shotgun
                break;
            case 3:
                maxSpread = 1f; // Degree of spread for level 3 shotgun
                break;
            default:
                maxSpread = 1f; // Default spread angle if level is unknown
                break;
        }
        float spreadAngle = Random.Range(-maxSpread, maxSpread);
        return spreadAngle;
    }

    void FireBullet(float spreadAngle)
    {
        Seeking();
        GameObject bulletGo = (GameObject)Instantiate(bulletPrefabs, firePoint.position, firePoint.rotation);
        Bullet bullet = bulletGo.GetComponent<Bullet>();
        bulletGo.GetComponent<Player_Bullet>().GetDamageStatic(damage, critChance);
        Rigidbody2D bulletRB = bullet.GetComponent<Rigidbody2D>();
        Vector2 shotDir = direction + new Vector2(spreadAngle, spreadAngle);
        bulletRB.AddForce(bulletSpeed * shotDir.normalized, ForceMode2D.Impulse);
    }

    public override void StatsModify(int level)
    {
        base.StatsModify(level);
        numOfBullets += level;
    }
}
