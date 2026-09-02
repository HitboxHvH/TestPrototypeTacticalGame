using UnityEngine.InputSystem;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))] //Test
[RequireComponent(typeof(CircleCollider2D))] //Test
public class InputService : MonoBehaviour
{
    // /* Hitbox:
    // .....
    // */

    // [Header("Настройки:")]
    // [Tooltip("Обьект который будет следовать за мышкой")] //Test comment. To do: rewrite comment
    // [SerializeField] private GameObject testObj; //Test new code
    // //То есть это будет индикатор который будет крутить анимацию по кд но отключать и выключать ее по активации/деактивации
    // [Tooltip("Радиус ограничения")] //Test comment. To do: rewrite comment
    // [SerializeField] private float radiusCollider; //Test new code

    // private Camera cam;
    // private Vector2 mousePosition;


    // void Start()
    // {
    //     cam = Camera.main; if (cam == null) Debug.LogError($"InputService: Обьект {name} компонент Camera не найден!");       
    // }


    // void Update()
    // {
    //     mousePosition = cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());

    //     /*To do:
    //     Необходимо присваивать позицию обьекту который будет следовать за мышью только если: 
    //     не включен режим паузы, боец тянет путь, а также если он не поворачивает.
    //     */

    //     /*To do:
    //     Получается надо создать circle collider для обьекта который следует за мышью и сделать так чтобы он учитывал стены
    //     и не мог через них проходить и скользил по ним в попытке дойти до позиции мыши.
    //     */    
    // }


    [Header("Настройки")]
    public float speed = 5f;           // Скорость движения
    public float colliderRadius = 0.5f; // Радиус CircleCollider2D
    public float stopDistance = 0.1f;  // Дистанция до мыши, при которой объект останавливается

    private Rigidbody2D rb;
    private Camera cam;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        cam = Camera.main;
        GetComponent<CircleCollider2D>().radius = colliderRadius;

        // Включаем интерполяцию для плавности движения
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
    }

    void FixedUpdate()
    {
        // Получаем позицию мыши в мировых координатах
        Vector3 mouseWorldPos = cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        mouseWorldPos.z = 0f;

        // Вектор от объекта к мыши
        Vector2 direction = (mouseWorldPos - transform.position);
        float distance = direction.magnitude;

        // Если объект уже близко к мыши – останавливаемся
        if (distance < stopDistance)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        // Иначе двигаемся в сторону мыши
        direction.Normalize();
        rb.linearVelocity = direction * speed;
    }
}
