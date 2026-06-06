using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class TestPlayerController : MonoBehaviour
{
    /* Hitbox:
    Система управления бойцом через приказы
    */

    public bool isSelected = false;
    private SpriteRenderer spriteRenderer;
    public Color selectedColor = Color.green;
    private Color defaultColor;

    private bool isDragging = false;
    private LineRenderer lineRenderer;
    public float moveSpeed = 0.8f;
    private bool isMoving = false;

    private List<Vector2> pathPoints = new List<Vector2>();
    private int currentPointIndex = 0;



    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        defaultColor = spriteRenderer.color;

        lineRenderer = gameObject.AddComponent<LineRenderer>();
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
            if (lineRenderer.positionCount == 0 || Vector2.Distance(lineRenderer.GetPosition(lineRenderer.positionCount - 1), mousePos) > 0.2f)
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
