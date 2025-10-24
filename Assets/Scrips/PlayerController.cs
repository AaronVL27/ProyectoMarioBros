
using Unity.VisualScripting;     
using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerController : MonoBehaviour
{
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
        }
    }


    void FixedUpdate()
    {
        PlayerMovement();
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

    }
    void Jump()
    {
        playerRigidbody.AddForce(Vector2.up * forceJump, ForceMode2D.Impulse);

        if (isGrounded == false)
        {
            controlAnimator.SetBool("isJump", false);
        }
        else if (!isGrounded)
        {
            controlAnimator.SetBool("isJump", true);
        }

    }

        void OnDrawGizmos()
        {
        Gizmos.color = Color.red;
            Gizmos.DrawSphere(transform.position + Vector3.down * distance, radius);

        }
        
        


    

    }
    




