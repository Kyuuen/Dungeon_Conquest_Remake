using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAI_Type_Bounce : MonoBehaviour
{
    Rigidbody2D m_rigidBody;
    Enemy_Static m_static;
    float x, y;
    Vector2 m_velocity = new Vector2();

    float m_speed;
    // Start is called before the first frame update
    void Start()
    {
        m_static = GetComponent<Enemy_Static>();
        m_rigidBody = GetComponent<Rigidbody2D>();
        
        x = Random.Range(-1f, 1f);
        y = Random.Range(-1f, 1f);
        m_velocity.x = x;
        m_velocity.y = y;

        StartCoroutine(Launch());
    }

    IEnumerator Launch()
    {
        yield return new WaitForSeconds(0.5f);
        Movement();
    }

    void Movement()
    {
        m_speed = m_static.speed;
        m_velocity = m_velocity.normalized;
        m_rigidBody.velocity = m_velocity * m_speed;
    }

}
