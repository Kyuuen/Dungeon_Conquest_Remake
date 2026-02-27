using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyAI_Type_Boss : MonoBehaviour
{
    //Boss Movement
    Rigidbody2D m_rigidBody;
    Enemy_Static m_static;
    float x, y;
    Vector2 m_velocity = new Vector2();

    float m_speed;
    void Start()
    {
        m_static = GetComponent<Enemy_Static>();
        m_rigidBody = GetComponent<Rigidbody2D>();
        target = GameObject.FindGameObjectWithTag("Player").transform;
        InvokeRepeating("UpdateMoveDir", 0f, 4f);

        StartCoroutine(Launch());
    }

    public void OnSpawn()
    {
        bossHealthBar = GameObject.FindGameObjectWithTag("BossHealthBar").GetComponent<HealthBar>();
        bossHealthBar.SetMaxHealth(m_static.maxHealth);
    }

    void UpdateMoveDir()
    {
        x = Random.Range(-1f, 1f);
        y = Random.Range(-1f, 1f);
        m_velocity.x = x;
        m_velocity.y = y;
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

    //Boss Attack
    public GameObject bossBullet;
    [SerializeField] bool phase1;
    public float bossAtkRate;
    float atkCountDown;

    public GameObject phase1_Atk_Obj;
    Boss_Phase1_Attack phase1_Atk_Sp;

    public GameObject phase2_Atk_Obj;
    Boss_Phase2_Attack phase2_Atk_Sp;

    [SerializeField] HealthBar bossHealthBar;
    [SerializeField] Transform target;

    Animator animator;
    private void Awake()
    {
        phase1 = true;
        atkCountDown = 1f / bossAtkRate;
        InvokeRepeating("UpdateHealth", 0f, 1f);
        animator = GetComponent<Animator>();
        animator.SetBool("isAttack", false);
        animator.SetBool("phase1", true);
    }

    void UpdateHealth()
    {
        bossHealthBar.SetHealth(m_static.GetCurrentHealth());
    }

    private void Update()
    {
        if(atkCountDown <= 0f)
        {
            if(phase1)
            {
                animator.SetBool("isAttack", true);
                StartCoroutine(Phase1_Attack());
                atkCountDown = 1f / bossAtkRate;
                animator.SetBool("isAttack", false);
            }
            else
            {
                animator.SetBool("isAttack", true);
                StartCoroutine(Phase2_Attack());
                atkCountDown = 1f / bossAtkRate;
                animator.SetBool("isAttack", false);
            }
        }
        if(m_static.GetCurrentHealth() <= m_static.maxHealth / 2)
        {
            phase1 = false;
            animator.SetBool("phase1", phase1);
        }
        atkCountDown -= Time.deltaTime;
    }
    IEnumerator Phase1_Attack()
    {
        GameObject newPhase1Atk = Instantiate(phase1_Atk_Obj, target.position, Quaternion.identity);
        phase1_Atk_Sp = newPhase1Atk.GetComponent<Boss_Phase1_Attack>();
        phase1_Atk_Sp.SpawnAttack(m_static.damage);
        yield return null;
    }

    IEnumerator Phase2_Attack()
    {
        GameObject newPhase2Atk = Instantiate(phase2_Atk_Obj, target.position, Quaternion.identity);
        phase2_Atk_Sp = newPhase2Atk.GetComponent<Boss_Phase2_Attack>();
        phase2_Atk_Sp.Spawn_Attack(m_static.damage);
        yield return null;
    }
}
