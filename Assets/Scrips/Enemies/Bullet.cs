using UnityEngine;

public class Bullet : MonoBehaviour
{
    Rigidbody2D rigidbodyProjectile;
    float lifeTime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidbodyProjectile = GetComponent<Rigidbody2D>();
        rigidbodyProjectile.AddForce(transform.right * 8f + transform.up * 0f, ForceMode2D.Impulse);
    }

    // Update is called once per frame
    void OnCollisionEnter2D(Collision2D other)
    {
        Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Destroy(gameObject);
    }
}
