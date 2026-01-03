using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class Player : MonoBehaviour
{
    private Rigidbody2D rigidBody;
    private SpriteRenderer sprite;
    private Animator animator;

    [SerializeField]
    private GroundCheck groundCheck;

    public Vector3 spawnPosition = new Vector3(-46.93f, -0.27f, 0);
    public float runSpeed = 3.0f;
    public float jumpSpeed = 5.0f;

    public GameObject bulletPrefab;
    public float shootDelay = 0.5f;
    private float shootTime;

    private float invincibleDuration = 1.0f;
    private bool isInvincible = false;
    
    public int Score = 0;
    public int MaxHealth = 100;
    public int Health = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidBody = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        shootTime = shootDelay + 1;

        Spawn();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyUp(KeyCode.Q))
        {
            animator.SetTrigger("Celebrate");
        }

        Move();
        Jump();

        if (Respawn())
            return;

        Shoot();
    }

    bool Move()
    {
        float dir = 0;

        if (Input.GetKey(KeyCode.A))
            dir = -1;
        else if (Input.GetKey(KeyCode.D))
            dir = 1;

        bool running = dir != 0;

        animator.SetBool("isRunning", running);

        if (!running)
            return false;

        rigidBody.position += (dir > 0 ? Vector2.right : Vector2.left) * runSpeed * Time.deltaTime;
        rigidBody.transform.localScale = new Vector3(dir > 0 ? 1 : -1, 1, 1);
        return true;
    }

    bool Jump()
    {
        float dir = 0;

        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyUp(KeyCode.W))
            dir = 1;

        bool jumping = groundCheck.isGrounded && dir > 0;

        animator.SetBool("isJumping", dir > 0 || !groundCheck.isGrounded);
        
        if (!jumping)
            return false;

        rigidBody.AddForce(Vector2.up * jumpSpeed, ForceMode2D.Impulse);
        rigidBody.linearVelocityX = 0;
        return true;
    }

    bool Respawn()
    {
        if (transform.position.y > -10)
            return false;

        Spawn();
        return true;
    }

    void Spawn()
    {
        Score = 0;
        Health = MaxHealth;

        transform.position = spawnPosition;
    }

    bool Shoot()
    {
        shootTime += Time.deltaTime;

        if (!Input.GetMouseButton(0))
            return false;
        
        if (shootTime < shootDelay)
            return false;

        Vector3 bulletPosition = transform.position;

        if (transform.localScale.x > 0)
            bulletPosition += new Vector3(0.5f, 0, 0);
        else
            bulletPosition -= new Vector3(0.5f, 0, 0);

        GameObject bullet = Instantiate(bulletPrefab, bulletPosition, transform.rotation);
        if (bullet != null)
            bullet.transform.localScale = transform.localScale;

        shootTime = 0;
        return true;
    }

    public void TakeDamage(int damage)
    {
        if (isInvincible)
            return;

        Health = Math.Clamp(Health - damage, 0, MaxHealth);
        Debug.Log(string.Format("Health: {0}", Health));

        if (Health > 0)
        {
            StartCoroutine(BecomeInvincible());
        }

        // on death
        else
        {
            Spawn();
        }
    }

    private IEnumerator BecomeInvincible()
    {
        isInvincible = true;
        
        // Visual feedback: Flicker the player
        float timer = 0;
        while (timer < invincibleDuration)
        {
            sprite.enabled = !sprite.enabled;
            yield return new WaitForSeconds(0.1f);
            timer += 0.1f;
        }

        sprite.enabled = true;
        isInvincible = false;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Coin"))
        {
            Score++;
            collision.gameObject.SetActive(false);

            Debug.Log(string.Format("Score: {0}", Score));
        }

        else if (collision.CompareTag("Monster"))
        {
            MonsterDamage(collision.gameObject.GetComponent<MonsterScript>());
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Monster"))
        {
            MonsterDamage(collision.collider.gameObject.GetComponent<MonsterScript>());
        }
    }

    void MonsterDamage(MonsterScript monster)
    {
        int damage = 10;

        if (monster != null)
            damage = monster.Damage;

        TakeDamage(damage);
    }
}
