using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class Player : MonoBehaviour
{
    private Vector3 spawnPosition = new Vector3(-46.93f, -0.27f, 0);

    [SerializeField]
    private Animator animator;

    [SerializeField]
    private Rigidbody2D rigidBody;

    [SerializeField]
    private GroundCheck groundCheck;

    public float runSpeed = 3.0f;
    public float jumpSpeed = 120.0f;
    public float bulletSpeed = 5.0f;

    private int score = 0;
    private int health = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidBody = GetComponent<Rigidbody2D>();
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
        Respawn();
    }

    void Move()
    {
        float dir = 0;

        if (Input.GetKey(KeyCode.A))
            dir = -1;
        else if (Input.GetKey(KeyCode.D))
            dir = 1;

        bool running = dir != 0;

        animator.SetBool("isRunning", running);

        if (!running)
            return;

        rigidBody.position += (dir > 0 ? Vector2.right : Vector2.left) * runSpeed * Time.deltaTime;
        rigidBody.transform.localScale = new Vector3(dir > 0 ? 1 : -1, 1, 1);
    }

    void Jump()
    {
        float dir = 0;

        if (Input.GetKey(KeyCode.W))
            dir = 1;

        bool jumping = groundCheck.isGrounded && dir > 0;

        animator.SetBool("isJumping", dir > 0 || !groundCheck.isGrounded);
        
        if (!jumping)
            return;

        //rigidBody.AddForce(Vector2.up * jumpSpeed);
        rigidBody.totalForce = new Vector2(rigidBody.totalForce.x, (dir > 0 ? 1 : -1) * jumpSpeed);
    }

    void Respawn()
    {
        if (transform.position.y > -10)
            return;

        transform.position = spawnPosition;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Coin"))
        {
            score++;
            collision.gameObject.SetActive(false);

            Debug.Log(string.Format("Score: {0}", score));
        }
    }
}
