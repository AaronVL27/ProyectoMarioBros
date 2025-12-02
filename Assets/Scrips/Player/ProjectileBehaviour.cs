using UnityEngine;

public class ProjectileBehaviour : MonoBehaviour
{
    Rigidbody2D rigidbodyProjectile;
    float lifeTime;
    void Start()
    {
        rigidbodyProjectile = GetComponent<Rigidbody2D>();
        rigidbodyProjectile.AddForce(transform.right * 8f + transform.up * 1f, ForceMode2D.Impulse);
    }

    // Update is called once per frame
    void Update()
    {
        lifeTime += Time.deltaTime;
        if (lifeTime >= 1.5f)
        {
            Destroy(gameObject);
        }
    }
}
