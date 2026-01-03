using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerScript : MonoBehaviour
{
    private Rigidbody2D rigidBody;

    [SerializeField]
    private Animator animator;

    public float RunSpeed = 3.0f;
    public int Gold = 0;

    public int MaxHealth = 100;
    public int Health = 0;
    private float healthDamageDelay = 1.0f;
    private float healthDamageTimer = 0;

    public int AttackDamage = 10;
    private float attackDamageDelay = 0.5f;
    private float attackDamageTimer = 0;

    public bool LockMovement = false;

    private List<GameObject> collidedBuildings = new List<GameObject>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidBody = GetComponent<Rigidbody2D>();

        if (animator == null)
            animator = GetComponent<Animator>();

        Health = MaxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        healthDamageTimer += Time.deltaTime;

        Move();
        Attack();
        Defend();
    }

    void Move()
    {
        if (LockMovement)
            return;
            
        float dirX = 0, dirY = 0;

        if (Input.GetKey(KeyCode.A))
            dirX = -1;
        else if (Input.GetKey(KeyCode.D))
            dirX = 1;

        if (Input.GetKey(KeyCode.W))
            dirY = 1;
        else if (Input.GetKey(KeyCode.S))
            dirY = -1;

        bool running = dirX != 0 || dirY != 0;
        animator.SetBool("isRunning", running);

        if (!running)
        {
            rigidBody.linearVelocity = Vector2.zero; 
            return;
        }

        Vector2 moveDir = new Vector2(dirX, dirY).normalized;
        rigidBody.linearVelocity = moveDir * RunSpeed;

        if (dirX != 0)
            transform.localScale = new Vector3(dirX > 0 ? 1 : -1, 1, 1);
    }

    void Attack()
    {
        attackDamageTimer += Time.deltaTime;
        
        bool attacking = Input.GetMouseButton(0);
        animator.SetBool("isAttacking", attacking);

        if (!attacking)
            return;

        if (attackDamageTimer < attackDamageDelay)
            return;

        attackDamageTimer = 0;

        AttackBuildings();
    }

    bool AttackBuildings()
    {
        bool res = false;
        
        BuildingScript script;
        
        foreach (GameObject building in collidedBuildings)
        {
            if (transform.position.y >= building.transform.position.y
                || transform.position.y <= building.transform.position.y)
            {
                
                if (
                    (building.transform.position.x >= transform.position.x && transform.localScale.x > 0) // Building is right to player and player direction is right
                    || (building.transform.position.x < transform.position.x && transform.localScale.x < 0) // Building is left to player and player direction is left
                    )
                {
                    script = building.GetComponent<BuildingScript>();

                    if (script != null)
                    {
                        if (!script.DealDamage(AttackDamage))
                        {
                            Destroy(building);
                            continue;
                        }
                    }

                    res = true;
                }
            }
        }
        return res;
    }

    void Defend()
    {
        bool defencing = Input.GetMouseButton(1);
        animator.SetBool("isDefencing", defencing);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Gold"))
        {
            int amount = 1;

            GoldScript obj = collision.gameObject.GetComponent<GoldScript>();
            if (obj != null)
                amount = obj.Amount;

            Gold += amount;
            Destroy(collision.gameObject);

            Debug.Log("Gold: " + Gold);
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Building"))
            collidedBuildings.Add(collision.collider.gameObject);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Monster"))
        {
            if (healthDamageTimer < healthDamageDelay)
                return;

            healthDamageTimer = 0;
            
            MonsterScript script = collision.collider.gameObject.GetComponent<MonsterScript>();
            if (script != null)
            {
                Health = Math.Clamp(Health - script.Damage, 0, MaxHealth);
                Debug.Log("Health: " + Health);

                // Player died
                if (Health <= 0)
                {
                    Debug.Log("YOU DIED!");
                }
            }
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Building"))
        {
            int idx = collidedBuildings.FindIndex(x => x == collision.collider.gameObject);
            if (idx == -1)
                return;

            collidedBuildings.RemoveAt(idx);
        }
    }
}
