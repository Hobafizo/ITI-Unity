using Unity.VisualScripting;
using UnityEngine;

public class BulletScript : MonoBehaviour
{
    public float bulletSpeed = 3.0f;
    private Rigidbody2D rigidBody;
    private Animator animator;
    private bool toRemove = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidBody = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        if (rigidBody == null)
            rigidBody = gameObject.AddComponent<Rigidbody2D>();

        rigidBody.linearVelocityX = bulletSpeed;
    }

    void Update()
    {
        if (toRemove && IsPlaying("Idle"))
        {
            //Destroy(gameObject);
        }
    }

    bool IsPlaying(string stateName, int layer = 0)
    {
        AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(layer);
        return state.IsName(stateName);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        bool remove = false;

        if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            remove = true;
        }

        else if (collision.CompareTag("Monster"))
        {
            remove = true;
        }

        if (remove && !toRemove)
        {
            rigidBody.linearVelocityX = 0;
            animator.SetTrigger("Hit");

            toRemove = true;
        }
    }
}
