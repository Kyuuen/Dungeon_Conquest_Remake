using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    Rigidbody2D rb;

    public static string playerClass;
    public int money;
    public int weaponTypeIndex;
    public int weaponIndex;
    public int weaponLevel;
    public float maxHealth = 20f;
    public float speed = 6f;
    public int armor;
    public float critChance;
    float curHealth;
    
    float pickupRadius;

    [HideInInspector] public float invincibleTime = 1f;
    public static bool stLoad = true;

    PlayerData data;
    public HealthBar healthBar;
    public Text moneyText;
    CircleCollider2D circleCollider;
    [SerializeField] Weapons_Count weaponsCount;

    public static int enemiesKilled;
    public bool isDeath;

    //Animation
    private Animator animator;
    [SerializeField] Transform playerGFX;
    private void Awake()
    {
        isDeath = false;
        curHealth = maxHealth;
        pickupRadius = 5f;
        animator = playerGFX.GetComponent<Animator>();
        
        if (animator != null)
        {
            animator.SetBool("isMoving", false);
        }
        //Debug.Log("Get currnet health: " + curHealth);
    }
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        
        circleCollider = GetComponent<CircleCollider2D>();
        //weaponsCount = GetComponent<Weapons_Count>();
        data = SaveSystem.LoadPlayer();
        if(data != null && !stLoad)
        {
            money = data.money;
            weaponTypeIndex = data.weaponTypeIndex;
            weaponIndex = data.weaponIndex;
            weaponLevel = data.weaponLevel;
            maxHealth = data.maxHealth;
            curHealth = maxHealth;
            speed = data.speed;
            critChance = data.critChance;
            armor = data.armor;
        }
        circleCollider.radius = pickupRadius;
        if (healthBar != null) healthBar.SetMaxHealth(maxHealth);
        if (moneyText != null) moneyText.text = money.ToString();
        stLoad = false;
        Debug.Log("You have reduced " +  armor + " direct damage");
        weaponsCount.SpawnWeapon();
    }

    private void FixedUpdate()
    {
        if(isDeath) { return; }
        PlayerMovement();
        if (invincibleTime > 0)
        {
            invincibleTime -= Time.deltaTime;
        }
    }

    void PlayerMovement()
    {
        float x,y;
        x = Input.GetAxisRaw("Horizontal");
        y = Input.GetAxisRaw("Vertical");

        Vector2 movement = new Vector2 (x,y);
        if(movement == Vector2.zero && animator != null)
        {
            animator.SetBool("isMoving", false);
        }else if (movement != Vector2.zero && animator != null) animator.SetBool("isMoving", true);
        rb.MovePosition(rb.position + movement * speed * Time.fixedDeltaTime);
        //Animation controller
        if (playerGFX == null) return;
        if (x > 0)
        {
            Quaternion rotation = Quaternion.AngleAxis(0, Vector3.up);
            transform.rotation = rotation;
        }
        else if (x < 0)
        {
            Quaternion rotation = Quaternion.AngleAxis(180, Vector3.up);
            transform.rotation = rotation;
        }

    }

    //public float CalculateDamage()
    //{
    //    return -(1f/660f)*armor + 629f/660f;
    //}
    
    public void GetDamage(float damage)
    {
        if(curHealth <= 0) return;
        if (damage < armor)
        {
            curHealth -= 1;
            invincibleTime = 0.5f;
            healthBar.SetHealth((int)curHealth);
        }
        else
        {
            curHealth = curHealth - damage + armor;
            invincibleTime = 0.25f;
            healthBar.SetHealth((int)curHealth);
        }
        if (curHealth <= 0 && animator != null)
        {
            healthBar.SetHealth(0);
            isDeath = true;
            Destroy(gameObject, 0.5f);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Money"))
        {
            AudioManager.Instance.PlayCombatSFX("pickUp");
            money += collision.GetComponent<Money>().value;
            moneyText.text = money.ToString();
            Destroy(collision.gameObject);
        }
    }

    public void PickUpHeal(float healAmount)
    {
        if (curHealth >= maxHealth) return;
        curHealth += healAmount;
        if(curHealth > maxHealth)
        {
            curHealth = maxHealth;
        }
        healthBar.SetHealth((int)curHealth);
    }
}
