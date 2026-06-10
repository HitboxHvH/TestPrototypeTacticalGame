using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    /* Hitbox:
    Система управления бойцом игроком через приказы что в них входит:
    использование систем различных гранат от осколочных до светошумовых
    возможность открывать различные двери различных сложностей
    (и прочие механики которые будут добавляться)
    */

    [Header("Настройки передвижения:")]
    [Tooltip("Скорость передвижения")]
    public float moveSpeed;
    private bool isMoving = false;
    private Rigidbody2D rb2D;


    [Header("Настройки пути:")]
    [Tooltip("Порог добавления точек")]
    public float pathSmoothness = 0.05f;
    [Tooltip("Минимальное расстояние до стены")]
    public float safeDistance = 0.05f;
    private List<Vector2> pathPoints = new List<Vector2>();
    private LineRenderer lineRenderer;
    private LayerMask wallLayer;
    private int currentPointIndex = 0;
    private bool isDragging = false;


    // ######################################

    public GameObject uxPanel; // ренеймнуть нужно
    private PauseManager pauseManager;

    // ######################################


    [Header("Настройки звука:")]
    [Tooltip("Звук ходьбы")]
    public AudioClip walkAudio;
    private AudioSource audioSource;
    private Animator animator;



    void Start()
    {
        rb2D = GetComponent<Rigidbody2D>();
        lineRenderer = GetComponent<LineRenderer>();
        wallLayer = LayerMask.GetMask("Wall");
        pauseManager = FindFirstObjectByType<PauseManager>(); // Test
        audioSource = transform.Find("Legs").GetComponent<AudioSource>();
        animator = transform.Find("Legs").GetComponent<Animator>();

        // To do: потом поиграться с значениями и выставить их вручную
        lineRenderer.startWidth = 0.05f;
        lineRenderer.endWidth = 0.05f;
        lineRenderer.positionCount = 0;
        lineRenderer.startColor = Color.blue;
        lineRenderer.endColor = Color.blue;
    }


    void Update()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        RaycastHit2D playerHit = Physics2D.Raycast(mousePos, Vector2.zero); // Стоит его просчитывать только тогда когда мы не находимся в UI

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (playerHit.collider != null && playerHit.collider.gameObject == gameObject)
            {
                isDragging = true;
                lineRenderer.positionCount = 1;
                lineRenderer.SetPosition(0, transform.position);
            }
        }

        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            if (playerHit.collider != null && playerHit.collider.gameObject == gameObject)
            {       
                // Потом сделать такк чтобы при вызове паузы и нажатии не по UX, UX закрывался но пауза не прекращалась
                //pauseManager.TogglePause();
                //uxPanel.SetActive(true);
                //uxPanel.transform.position = transform.position;
                
                // По факту нажал активировал нажал деактивировал
                if (uxPanel.activeSelf == false)
                {
                    pauseManager.TogglePause();
                    uxPanel.SetActive(true);
                    uxPanel.transform.position = transform.position;
                }
                else
                {
                    pauseManager.TogglePause();
                    uxPanel.SetActive(false);
                }
            }
        }
        



        if (isDragging == true)
        {   
            //To do: Добавить возможность продолжить моделировать путь из любой точки пути
            //To do: Баг со звуком он идет даже тогда когда игрок не двигается

            RaycastHit2D wallHit = Physics2D.Raycast(mousePos, Vector2.zero, 0f, wallLayer);
            if (wallHit.collider == null)
            {
                Vector2 lastPoint = lineRenderer.positionCount > 1 ? (Vector2)lineRenderer.GetPosition(lineRenderer.positionCount - 1) : rb2D.position;
                Vector2 directionToMouse = (mousePos - lastPoint).normalized;
                float distanceToMouse = Vector2.Distance(lastPoint, mousePos);

                RaycastHit2D wallBetween = Physics2D.Raycast(lastPoint, directionToMouse, distanceToMouse, wallLayer);
                Collider2D nearWall = Physics2D.OverlapCircle(mousePos, safeDistance, wallLayer);

                if (wallBetween.collider == null && nearWall == null)
                {
                    if (lineRenderer.positionCount == 0 || Vector2.Distance(lineRenderer.GetPosition(lineRenderer.positionCount - 1), mousePos) > pathSmoothness)
                    {
                        lineRenderer.positionCount++;
                        lineRenderer.SetPosition(lineRenderer.positionCount - 1, mousePos);
                    }
                }
            }
        }


        if (Mouse.current.leftButton.wasReleasedThisFrame && isDragging == true)
        {
            isDragging = false;
            pathPoints.Clear();

            for (int i = 0; i < lineRenderer.positionCount; i++)
            {
                pathPoints.Add(lineRenderer.GetPosition(i));
            }

            currentPointIndex = 0;
            isMoving = true;
            Debug.Log($"PlayerController: Боец {name} идёт по пути из {pathPoints.Count} точек.");
        }


        animator.SetBool("IsWalking", isMoving == true);

        if (isMoving)
        {
            if (!audioSource.isPlaying)
            {
                audioSource.PlayOneShot(walkAudio);
            }
        }
        else
        {
            audioSource.Stop();
        }
    }


    public void ClearPathPoints()
    {   
        isMoving = false;
        lineRenderer.positionCount = 0;
        pathPoints.Clear();
        Debug.Log($"PlayerController: Путь бойца {name} очищен."); // To do: Дополнить лог инфрмацией сколько точек было удаленно
    }


    void FixedUpdate()
    {
        if (isMoving == true && pathPoints.Count > 0)
        {
            Vector2 currentTarget = pathPoints[currentPointIndex];
            rb2D.MovePosition(Vector2.MoveTowards(rb2D.position, currentTarget, moveSpeed * Time.fixedDeltaTime));

            Vector2 directionToTarget = currentTarget - rb2D.position;
            if (directionToTarget != Vector2.zero)
            {
                float angle = Mathf.Atan2(directionToTarget.y, directionToTarget.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.Euler(0, 0, angle + 90f);
            }


            lineRenderer.positionCount = pathPoints.Count - currentPointIndex;
            for (int i = 0; i < lineRenderer.positionCount; i++)
            {
                lineRenderer.SetPosition(i, pathPoints[currentPointIndex + i]);
            }

            if (Vector2.Distance(rb2D.position, currentTarget) < 0.1f)
            {
                currentPointIndex++;
                if (currentPointIndex >= pathPoints.Count)
                {   
                    isMoving = false;
                    pathPoints.Clear();
                    Debug.Log($"PlayerController: Боец {name} дошёл до конца пути.");
                }
            }
        }
    }
}
