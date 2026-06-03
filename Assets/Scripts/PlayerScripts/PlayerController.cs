using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{   
    /* Hitbox:
    Система управление игрока пока временно в будующем будет система управления приказами  
    */

    [Header("Настройки передвижения:")]
    [Tooltip("Скорость передвижения")]
    public float speed = 5f; //To do: В идеале нужно привязывать скорость анимации хоодьбы к скорости движения
    private Vector2 moveDirection;
    private Rigidbody2D rb2D;
    private Animator legsAnimator; // Потом лучше вынести в отдельный блокк или на край в блок звука


    [Header("Настройки звука:")]
    [Tooltip("Звук ходьбы")]
    public AudioClip walkAudio;
    private AudioSource legsAudioSource;



    void Start()
    {
        rb2D = GetComponent<Rigidbody2D>();
        legsAnimator = transform.Find("Legs").GetComponent<Animator>();
        legsAudioSource = transform.Find("Legs").GetComponent<AudioSource>();
    }


    void Update()
    {
        moveDirection = InputSystem.actions["Move"].ReadValue<Vector2>();
        legsAnimator.SetBool("IsWalking", moveDirection.magnitude > 0);
    
        if (moveDirection.magnitude > 0)
        {
            if (!legsAudioSource.isPlaying)
            {
                legsAudioSource.PlayOneShot(walkAudio);
            }
        }
        else
        {
            legsAudioSource.Stop();
        }
    }


    void FixedUpdate()
    {
        rb2D.MovePosition(rb2D.position + moveDirection * speed * Time.fixedDeltaTime);
    }
}