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
    private AudioSource audioSource; //To do: rename legsAudioSource = audiosource
    private Animator animator;



    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();

        //########################################### To do: потом поиграться со значениями и убрать из кода
        lineRenderer.startWidth = 0.05f;
        lineRenderer.endWidth = 0.05f;
        lineRenderer.positionCount = 0;
        lineRenderer.enabled = false;
        //###########################################

        audioSource = transform.Find("Legs").GetComponent<AudioSource>();
        animator = transform.Find("Legs").GetComponent<Animator>();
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

        // Движение по точкам пути
        if (isMoving && pathPoints.Count > 0)
        {
            Vector2 target = pathPoints[currentPointIndex];
            transform.position = Vector2.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);

            // Обновляем линию - убираем пройденные точки
            lineRenderer.enabled = true;
            lineRenderer.positionCount = pathPoints.Count - currentPointIndex;
            for (int i = 0; i < lineRenderer.positionCount; i++)
            {
                lineRenderer.SetPosition(i, pathPoints[currentPointIndex + i]);
            }

            if (Vector2.Distance(transform.position, target) < 0.1f)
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
