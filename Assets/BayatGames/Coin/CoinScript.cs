using UnityEngine;

public class CoinScript : MonoBehaviour
{
    public float FlipInterval = 5;
    private float FlipTime;

    [SerializeField]
    private Animator animator;

    void Start()
    {
        FlipTime = FlipInterval - 1;
    }

    // Update is called once per frame
    void Update()
    {
        FlipTime -= Time.deltaTime;

        if (FlipTime <= 0)
        {
            FlipTime = FlipInterval;
            Flip();
        }
    }

    void Flip()
    {
        animator.SetTrigger("Flip");
    }
}
