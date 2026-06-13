using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerGrenadeSystem : MonoBehaviour
{
    /* Hitbox:
    Система гранат игрока
    Планирование броска через зажатие G и тяг линии
    */

    [Header("Настройки гранаты:")]
    [Tooltip("Префаб гранаты")]
    public GameObject grenadePrefab;
    [Tooltip("Скорость полета гранаты")]
    public float grenadeSpeed = 5f;
    [Tooltip("Максимальная дистанция броска")]
    public float maxThrowDistance = 10f;

    [Header("Настройки линии броска:")]
    private LineRenderer lineRenderer;
    private bool isPlanning = false;
    private Vector2 throwTarget;



    void Start()
    {   
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.startWidth = 0.05f;
        lineRenderer.endWidth = 0.05f;
        lineRenderer.startColor = Color.red;
        lineRenderer.endColor = Color.red;
        lineRenderer.positionCount = 0;
    }


    public void StartPlanning(Vector2 startPosition)
    {
        isPlanning = true;
        lineRenderer.positionCount = 2;
        lineRenderer.SetPosition(0, startPosition);
    }

    public void UpdatePlanning(Vector2 mousePosition)
    {
        if (!isPlanning || lineRenderer == null) return;

        Vector2 direction = mousePosition - (Vector2)transform.position;
        if (direction.magnitude > maxThrowDistance)
        {
            mousePosition = (Vector2)transform.position + direction.normalized * maxThrowDistance;
        }

        throwTarget = mousePosition;
        lineRenderer.SetPosition(1, mousePosition);
    }

    public void ThrowGrenade()
    {
        if (!isPlanning) return;

        isPlanning = false;
        lineRenderer.positionCount = 0;

        if (grenadePrefab != null)
        {
            GameObject grenade = Instantiate(grenadePrefab, transform.position, Quaternion.identity);
            // To do: добавить логику полета гранаты
            Debug.Log($"PlayerGrenadeSystem: Боец {name} бросил гранату в {throwTarget}.");
        }
    }

    public void CancelPlanning()
    {
        isPlanning = false;
        lineRenderer.positionCount = 0;
        Debug.Log($"PlayerGrenadeSystem: Бросок гранаты отменён.");
    }
}
