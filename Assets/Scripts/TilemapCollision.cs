using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TilemapCollision : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            //Debug.Log("Enemy destroied by the map collision");
            Destroy(collision.gameObject);
        }
    }
}
