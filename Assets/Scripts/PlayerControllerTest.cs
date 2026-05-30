using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{   
    /* Hitbox:
    Система управление игрока пока временно в будующем будет система управления приказами  
    */

    [Header("Настройки передвижения:")]
    [Tooltip("Скорость передвижения")]
    public float speed = 5f;
    private Vector2 moveDirection;
    private Rigidbody2D rb2D;
    private Animator animator;


    [Header("Настройки звука:")]
    [Tooltip("Звук ходьбы")]
    public AudioClip walkAudio;
    private AudioSource audioSource;


    void Start()
    {
        rb2D = GetComponent<Rigidbody2D>();
        animator = transform.Find("Legs").GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
    }


    void Update()
    {
        moveDirection = InputSystem.actions["Move"].ReadValue<Vector2>();

        // Анимация ходьбы
        if (animator != null) animator.SetBool("IsWalking", moveDirection.magnitude > 0);

        // Звук ходьбы
        if (moveDirection.magnitude > 0)
        {
            if (!audioSource.isPlaying)
                audioSource.PlayOneShot(walkAudio);
        }
        else
        {
            audioSource.Stop();
        }
    }

    void FixedUpdate()
    {
        rb2D.MovePosition(rb2D.position + moveDirection * speed * Time.fixedDeltaTime);
    }
}