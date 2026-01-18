using UnityEngine;

public class Ball : MonoBehaviour
{
    public float startSpeed = 6f;

    Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        Launch();
    }

    public void Launch()
    {
        //transform.position = Vector3.zero; // tai haluamasi aloituskohta
        rb.linearVelocity = Vector2.zero;

        // Satunnainen X-suunta ylöspäin
        Vector2 dir = new Vector2(Random.Range(-0.7f, 0.7f), 1f).normalized;
        rb.linearVelocity = dir * startSpeed;
    }
}
