using UnityEngine;

public class PlayerMOve : MonoBehaviour
{
    Rigidbody2D rb;
    [SerializeField] int jumpFore;
    [SerializeField] int speed;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }


    void Update()
    {
        rb.linearVelocity = new Vector2(speed, rb.linearVelocityY);

        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocityX, 0);
            rb.linearVelocity = new Vector2(rb.linearVelocityX, jumpFore);
        }
    }

    public Vector2 GetPosition()
    {
        return transform.position;
    }
}
