using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss_Phase1_Attack : MonoBehaviour
{
    public GameObject bulletPrefab;
    public int bulletCount = 12; 
    public float radius = 5f;

    public float duration;
    public void SpawnAttack(float damage)
    {
        float angleStep = 360f / bulletCount; 

        for (int i = 0; i < bulletCount; i++)
        {
            float angle = i * angleStep * Mathf.Deg2Rad;
            float x = transform.position.x + Mathf.Cos(angle) * radius;
            float y = transform.position.y + Mathf.Sin(angle) * radius;
            Vector3 bulletPosition = new Vector3(x, y, transform.position.z);

            GameObject bullet = Instantiate(bulletPrefab, bulletPosition, Quaternion.identity);
            bullet.GetComponent<Enemy_Bullet>().GetDamageStats(damage);
            bullet.transform.parent = transform; 
        }
    }

    private void Update()
    {
        duration -= Time.deltaTime;
        if (duration <= 0)
        {
            Destroy(gameObject);
        }
    }
}
