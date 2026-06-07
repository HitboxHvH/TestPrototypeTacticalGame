using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine;

public class TestPlayerController : MonoBehaviour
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
    private List<Vector2> pathPoints = new List<Vector2>();
    private LineRenderer lineRenderer;
    private int currentPointIndex = 0;
    private bool isDragging = false;


    [Header("Настройки звука:")]
    [Tooltip("Звук ходьбы")]
    public AudioClip walkAudio;
    private AudioSource legsAudioSource;
    private Animator legsAnimator;



    void Start()
    {
        rb2D = GetComponent<Rigidbody2D>();
        lineRenderer = GetComponent<LineRenderer>();
        legsAudioSource = transform.Find("Legs").GetComponent<AudioSource>();
        legsAnimator = transform.Find("Legs").GetComponent<Animator>();

        lineRenderer.startWidth = 0.05f;
        lineRenderer.endWidth = 0.05f;
        lineRenderer.positionCount = 0;
        lineRenderer.enabled = false;
    }


    void Update()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

        // Зажали на бойце
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);
            if (hit.collider != null && hit.collider.gameObject == gameObject)
            {
                isDragging = true;
                lineRenderer.enabled = true;
                lineRenderer.positionCount = 1;
                lineRenderer.SetPosition(0, transform.position);
            }
        }

        // Тянем ломаную линию
        if (isDragging)
        {
            if (lineRenderer.positionCount == 0 || Vector2.Distance(lineRenderer.GetPosition(lineRenderer.positionCount - 1), mousePos) > pathSmoothness)
            {
                lineRenderer.positionCount++;
                lineRenderer.SetPosition(lineRenderer.positionCount - 1, mousePos);
            }
        }

        // Отпустили
        if (Mouse.current.leftButton.wasReleasedThisFrame && isDragging)
        {
            isDragging = false;
            lineRenderer.enabled = false;

            pathPoints.Clear();
            for (int i = 0; i < lineRenderer.positionCount; i++)
            {
                pathPoints.Add(lineRenderer.GetPosition(i));
            }

            currentPointIndex = 0;
            isMoving = true;
            Debug.Log($"TestPlayerController: Боец {name} идёт по пути из {pathPoints.Count} точек.");
        }

        // Анимация и звук ходьбы
        legsAnimator.SetBool("IsWalking", isMoving);

        if (isMoving)
        {
            if (!legsAudioSource.isPlaying)
                legsAudioSource.PlayOneShot(walkAudio);
        }
        else
        {
            legsAudioSource.Stop();
        }
    }


    void FixedUpdate()
    {
        if (isMoving && pathPoints.Count > 0)
        {
            Vector2 target = pathPoints[currentPointIndex];
            rb2D.MovePosition(Vector2.MoveTowards(rb2D.position, target, moveSpeed * Time.fixedDeltaTime));

            Vector2 direction = target - rb2D.position;
            if (direction != Vector2.zero)
            {
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.Euler(0, 0, angle + 90f);
            }

            // Обновляем линию - убираем пройденные точки
            lineRenderer.enabled = true;
            lineRenderer.positionCount = pathPoints.Count - currentPointIndex;
            for (int i = 0; i < lineRenderer.positionCount; i++)
            {
                lineRenderer.SetPosition(i, pathPoints[currentPointIndex + i]);
            }

            if (Vector2.Distance(rb2D.position, target) < 0.1f)
            {
                currentPointIndex++;
                if (currentPointIndex >= pathPoints.Count)
                {
                    isMoving = false;
                    pathPoints.Clear();
                    lineRenderer.enabled = false;
                    Debug.Log($"TestPlayerController: Боец {name} дошёл до конца пути.");
                }
            }
        }
    }
}
