using UnityEngine;

public class ProjectileBehaviour : MonoBehaviour
{
    Rigidbody2D rigidbody;
    float lifeTime;
    void Start()
    {
        rigidbody = GetComponent<Rigidbody2D>();
        rigidbody.AddForce(transform.right * 10f + transform.up * 3f, ForceMode2D.Impulse);
    }

    // Update is called once per frame
    void Update()
    {
        lifeTime += Time.deltaTime;
        if (lifeTime >= 2f)
        {
            Destroy(gameObject);
        }
    }
}
