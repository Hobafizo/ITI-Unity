using UnityEngine;

public class TeleportGridScript : MonoBehaviour
{
    public float TeleportVelocity = 5.0f;
    public Rigidbody2D topBody;
    public Rigidbody2D bottomBody;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Rigidbody2D playerBody = collision.gameObject.GetComponent<Rigidbody2D>();   
            if (playerBody == null)
                return;

            PlayerScript playerScript = collision.gameObject.GetComponent<PlayerScript>();   
            if (playerScript == null)
                return;

            float distanceTop = (playerBody.position - topBody.position).magnitude;
            float distanceBottom = (playerBody.position - bottomBody.position).magnitude;

            float dirY = distanceTop < distanceBottom ? -1 : 1;
            playerScript.LockMovement = true;
            playerBody.linearVelocity = Vector2.up * dirY * TeleportVelocity;
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Rigidbody2D playerBody = collision.gameObject.GetComponent<Rigidbody2D>();   
            if (playerBody == null)
                return;

            PlayerScript playerScript = collision.gameObject.GetComponent<PlayerScript>();   
            if (playerScript == null)
                return;

            playerBody.linearVelocity = Vector2.zero;
            playerScript.LockMovement = false;
        }
    }
}
