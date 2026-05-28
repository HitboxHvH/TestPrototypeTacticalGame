using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{   
    /* Hitbox:
    Система управление игрока пока временно в будующем будет система управления приказами  
    */

    [Header("Настройки игрока:")]
    [Tooltip("Скорость передвижения")]
    public float speed = 5f;
    private Vector2 moveDirection;
    private Rigidbody2D rb2D;


    void Start()
    {
        rb2D = GetComponent<Rigidbody2D>();
    }


    void Update()
    {
        moveDirection = InputSystem.actions["Move"].ReadValue<Vector2>();

        // To do: Позже сделать анимации + звуки ходьбы
    }

    void FixedUpdate()
    {
        rb2D.MovePosition(rb2D.position + moveDirection * speed * Time.fixedDeltaTime);
    }
}
