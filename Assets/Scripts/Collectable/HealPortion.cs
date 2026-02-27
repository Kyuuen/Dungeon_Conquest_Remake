using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealPortion : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            AudioManager.Instance.PlayCombatSFX("healing");
            collision.GetComponent<Player>().PickUpHeal(2f);
            Destroy(gameObject);
        }
    }
}
