using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Boss_Phase2_Attack : MonoBehaviour
{
    public GameObject preAtk_UI;

    public GameObject bulletPrefab;
    public int bulletCount = 5;
    public float radius = 5f;

    public float duration;

    public void Spawn_Attack(float damage)
    {
        for(int i = 0; i < bulletCount; i++)
        {
            Vector3 shotPos = GetRandomSpawnPosition();
            StartCoroutine(SpawnAttack(shotPos, damage));
        }
    }
    IEnumerator SpawnAttack(Vector3 position, float damage)
    {
        GameObject newUI = Instantiate(preAtk_UI, position, Quaternion.identity);
        yield return new WaitForSeconds(0.5f);
        Destroy(newUI);
        GameObject bullet = Instantiate(bulletPrefab, position, Quaternion.identity);
        bullet.GetComponent<Enemy_Bullet>().GetDamageStats(damage);
        bullet.transform.parent = transform;
    }

    Vector3 GetRandomSpawnPosition()
    {
        Vector3 randomDirection = Random.insideUnitCircle.normalized;

        Vector3 randomPosition = randomDirection * radius;

        return randomPosition;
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
