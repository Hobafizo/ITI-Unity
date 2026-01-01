using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerScript : MonoBehaviour
{
    [SerializeField]
    private Animator animator;

    private const float runSpeed = 3.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Move();
        Attack();
        Defend();
    }

    void Move()
    {
        float dirX = 0, dirY = 0;

        if (Input.GetKey(KeyCode.A))
            dirX = -1;
        else if (Input.GetKey(KeyCode.D))
            dirX = 1;

        if (Input.GetKey(KeyCode.W))
            dirY = -1;
        else if (Input.GetKey(KeyCode.S))
            dirY = 1;

        bool running = dirX != 0 || dirY != 0;

        animator.SetBool("isRunning", running);

        if (!running)
            return;

        Vector3 dir = new Vector3(0, 0, 0);

        if (dirX != 0)
             dir += (dirX > 0 ? Vector3.right : Vector3.left);
        if (dirY != 0)
             dir += dirY > 0 ? Vector3.down : Vector3.up;

        transform.position += dir * runSpeed * Time.deltaTime;
        

        if (dirX != 0)
            transform.localScale = new Vector3(dirX > 0 ? 1 : -1, 1, 1);
    }

    void Attack()
    {
        bool attacking = Input.GetMouseButton(0);
        animator.SetBool("isAttacking", attacking);
    }

    void Defend()
    {
        bool defencing = Input.GetMouseButton(1);
        animator.SetBool("isDefencing", defencing);
    }
}
