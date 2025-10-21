// ...existing code...
using UnityEngine; // Importa el namespace principal de Unity (GameObject, MonoBehaviour, etc.)
using UnityEngine.InputSystem; // Importa el nuevo Input System de Unity para leer acciones de entrada

public class PlayerController : MonoBehaviour // Clase que controla el comportamiento del jugador; hereda de MonoBehaviour
{
    Rigidbody2D playerRb; // Campo privado para almacenar la referencia al componente Rigidbody2D
    PlayerInput playerInput; // Campo privado para almacenar la referencia al componente PlayerInput

    [Range(0, 5)] // Atributo que crea un control deslizante en el Inspector para limitar el rango de Speed entre 0 y 5
    public float Speed = 5f; // Velocidad pública del jugador, editable desde el Inspector

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerRb = GetComponent<Rigidbody2D>(); // Obtiene y guarda el componente Rigidbody2D del mismo GameObject
        playerInput = GetComponent<PlayerInput>(); // Obtiene y guarda el componente PlayerInput del mismo GameObject
    }


    // FixedUpdate is called at a fixed interval and is used for physics updates
    void FixedUpdate()
    {
    }



    void PlayerMovement()
    {
        Vector2 movementInput = playerInput.actions["Move"].ReadValue<Vector2>(); // Lee el valor de la acción "Move" del Input System como un Vector2
        playerRb.linearVelocity = new Vector2(movementInput.x * Speed, playerRb.linearVelocity.y); // Actualiza la velocidad lineal del Rigidbody2D en el eje X según la entrada y la velocidad
        if (MoveInput.y > 0)
        {
            
        }


    }









}
