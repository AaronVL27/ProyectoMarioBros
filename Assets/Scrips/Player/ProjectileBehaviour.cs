using UnityEngine;

public class ProjectileBehaviour : MonoBehaviour
{
    Rigidbody2D rigidbody;
    float lifeTime;
    void Start()
    {
        rigidbody = GetComponent<Rigidbody2D>();
        rigidbody.AddForce(transform.right * 8f + transform.up * 1f, ForceMode2D.Impulse);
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
