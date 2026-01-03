using System;
using Unity.VisualScripting;
using UnityEngine;

public class BulletScript : MonoBehaviour
{
    public int Damage = 20;
    public float bulletSpeed = 3.0f;
    private Rigidbody2D rigidBody;
    private Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidBody = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        if (rigidBody == null)
            rigidBody = gameObject.AddComponent<Rigidbody2D>();

        rigidBody.linearVelocityX = transform.localScale.x > 0 ? bulletSpeed : -bulletSpeed;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (
            collision.gameObject.layer != LayerMask.NameToLayer("Ground")
            && !collision.CompareTag("Monster")
        )
            return;

        rigidBody.bodyType = RigidbodyType2D.Static;
        animator.SetTrigger("Hit");

        if (collision.CompareTag("Monster"))
        {
            MonsterScript monster = collision.gameObject.GetComponent<MonsterScript>();
            if (monster != null && monster.MaxHealth > 0)
            {
                monster.Health = Math.Clamp(monster.Health - Damage, 0, monster.MaxHealth);

                Debug.Log(string.Format("Monster Health: {0}", monster.Health));

                if (monster.Health <= 0)
                    monster.gameObject.SetActive(false);
            }
        }
    }

    public void OnHitFinished()
    {
        Destroy(gameObject);
    }
}
