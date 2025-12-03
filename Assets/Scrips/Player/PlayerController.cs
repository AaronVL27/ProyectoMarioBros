
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{


    [Header("AudioClips")]

    public AudioClip Attacksfx;
    public AudioClip Deadfx;
    public AudioClip Jumpsfx;
    [Space(3)]
    [Header("Componetes Movimiento")]

    Rigidbody2D playerRigidbody;
    PlayerInput playerInput;
    Animator controlAnimator;
    [Range(0f, 5f)]
    public float speed;
    public float forceJump;

    [Header("Ground check settings")]

    public bool isGrounded;
    public float radius;
    public float distance;

    [Header("Shoot Settings")]

    public GameObject projectilePrefab;
    public Transform shootPoint;
    bool wasShoot;
    float cooldownShoot;

    void Start()
    {
        playerRigidbody = GetComponent<Rigidbody2D>();
        playerInput = GetComponent<PlayerInput>();
        controlAnimator = GetComponent<Animator>();
    }

    void Update()
    {
        isGrounded = Physics2D.CircleCast(transform.position, radius, Vector2.down, distance, LayerMask.GetMask("Ground"));
        if (playerInput.actions["Jump"].WasCompletedThisFrame() && isGrounded)
        {
            Jump();
            AudioManager.instance.PlaySFX(Jumpsfx);

        }
        if (playerInput.actions["Fire"].WasPressedThisFrame() && transform.localScale.x == -1 && !wasShoot)
        {
            wasShoot = true;
            AudioManager.instance.PlaySFX(Attacksfx);
            Instantiate(projectilePrefab, shootPoint.position, Quaternion.Euler(0, 180, 0));
        }
        else if (playerInput.actions["Fire"].WasPressedThisFrame() && transform.localScale.x == 1 && !wasShoot)
        {
            wasShoot = true;
            AudioManager.instance.PlaySFX(Attacksfx);
            Instantiate(projectilePrefab, shootPoint.position, Quaternion.identity);
        }
        if (wasShoot)
        {
            cooldownShoot += Time.deltaTime;
            if (cooldownShoot >= 0.8f)
            {
                wasShoot = false;
                cooldownShoot = 0;
            }
        }
        if (playerInput.actions["Pause"].WasPressedThisFrame())
        {
            GameManager.Instance.PauseGame();
        }
    }



    void PlayerMovement()
    {
        Vector2 movementInput = playerInput.actions["Move"].ReadValue<Vector2>();
        playerRigidbody.linearVelocity = new Vector2(movementInput.x * speed, playerRigidbody.linearVelocity.y);

        if (movementInput.x > 0)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
        else if (movementInput.x < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }


        if (movementInput.x != 0 && isGrounded)
        {
            controlAnimator.SetBool("isWalking", true);
        }
        else
        {
            controlAnimator.SetBool("isWalking", false);
        }
        if (!isGrounded)
        {
            controlAnimator.SetBool("isJump", true);
        }
        else
        {
            controlAnimator.SetBool("isJump", false);
        }



    }

    void FixedUpdate()
    {
        PlayerMovement();
    }



    void Jump()
    {
        playerRigidbody.AddForce(Vector2.up * forceJump, ForceMode2D.Impulse);
      
    }

        void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(transform.position + Vector3.down * distance, radius);

        }




}
    

