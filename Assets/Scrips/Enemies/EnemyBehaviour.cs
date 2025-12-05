using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class EnemyBehaviour : MonoBehaviour
{
    public Transform[] patrolPoints;
    public enum EnemyState { Patrolling, Following }
    public EnemyState actualState;
    bool toRight = true;
    public float speed = 2f;

    [Header("Player check settings")]

    public bool playerinRange;
    public float radius;
    public float distance;
    private Transform player;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }
    void Update()
    {
        playerinRange = Physics2D.CircleCast(transform.position, radius, Vector2.zero, distance, LayerMask.GetMask("Player"));

        if (playerinRange)
        {
            actualState = EnemyState.Following;
        }
        else
        {
            actualState = EnemyState.Patrolling;
        }



        switch (actualState)
        {
            case EnemyState.Patrolling:
                Patrol();
                break;
            case EnemyState.Following:
                FollowPlayer();
                break;
        }
    }

    void Patrol()
    {
        
        if(Vector2.Distance(transform.position, patrolPoints[0].position) < 1f && toRight)
        {
            toRight = false;
        }
        else if(Vector2.Distance(transform.position, patrolPoints[1].position) < 1f && !toRight)
        {
            toRight = true;
        }


        if (toRight)
        {
            transform.Translate(Vector2.right * Time.deltaTime * speed);
        }
        else
        {
            transform.Translate(Vector2.left * Time.deltaTime * speed);
        }
    }

    void FollowPlayer()
    {
        transform.position = Vector2.Lerp(transform.position, player.position, Time.deltaTime * speed);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position + Vector3.down * distance, radius);

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Proyectile"))
        {
            GameManager.Instance.AddEnemyKill();
            Destroy(gameObject);
        }
    }


}
