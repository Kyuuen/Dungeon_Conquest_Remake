using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Pathfinding;

public class EnemyAI_Type_Aim : MonoBehaviour
{
    public Transform target;
    public float nextWaypointDistance = 3f;
    public int enemyTypeIndex;

    Path path;
    int currentWaypoint = 0;
    bool reachEndOfPath = false;

    Seeker seeker;
    Rigidbody2D m_enemyRB;

    float speed;

    Enemy_Static baseStatic;
    // Start is called before the first frame update
    void Start()
    {
        seeker = GetComponent<Seeker>();
        m_enemyRB = GetComponent<Rigidbody2D>();
        baseStatic = GetComponent<Enemy_Static>();

        target = GameObject.FindGameObjectWithTag("Player").transform;

        InvokeRepeating("UpdatePath", 0f, 0.25f);
    }

    void UpdatePath()
    {
        if(seeker.IsDone()) seeker.StartPath(m_enemyRB.position, target.position, OnPathComplete);
    }

    void OnPathComplete(Path p)
    {
        if (!p.error)
        {
            path = p;
            currentWaypoint = 0;
        }
    }

    private void FixedUpdate()
    {
        if(target == null) return;
        EnemyMovement();
    }

    void EnemyMovement()
    {
        if (path == null) return;
        if(currentWaypoint >= path.vectorPath.Count - enemyTypeIndex)
        {
            reachEndOfPath = true;
            return;
        }
        else
        {
            reachEndOfPath = false;
        }
        speed = baseStatic.speed;
        Vector2 dir = ((Vector2)path.vectorPath[currentWaypoint] - m_enemyRB.position).normalized;
        Vector2 force = dir * speed * Time.fixedDeltaTime;
        m_enemyRB.AddForce(force);
        float distance = Vector2.Distance(m_enemyRB.position, path.vectorPath[currentWaypoint]);
        
        if(distance < nextWaypointDistance) { currentWaypoint++; }
    }
}
