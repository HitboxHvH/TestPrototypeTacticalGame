using UnityEngine;

public class PlayerGrenadePlanningSystem : MonoBehaviour
{
    /* Hitbox:
    Система планирования броска гранаты игрока.
    Отвечает за:
    - Визуализацию траектории броска через LineRenderer
    - Ограничение дальности броска до maxThrowDistance
    - Спавн префаба гранаты в точке броска
    Планируется: передача цели и скорости в скрипт гранаты,
    логика полёта и физики гранаты
    */

    [Header("Настройки планирования гранаты:")]
    [Tooltip("Префаб гранаты")]
    public GameObject grenadePrefab;
    [Tooltip("Максимальная дистанция броска")]
    public float maxThrowDistance = 10f;
    private LineRenderer lineRenderer;
    private bool isPlanning = false;
    private Vector2 throwTarget;



    void Start()
    {   
        lineRenderer = transform.Find("Armor").GetComponent<LineRenderer>();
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

        if (grenadePrefab != null)
        {      
            // Test
            //Vector2 spawnPos = lineRenderer.positionCount > 1 ? (Vector2)lineRenderer.GetPosition(1) : (Vector2)transform.position;
            Vector2 spawnPos = (Vector2)transform.position + ((throwTarget - (Vector2)transform.position).normalized * 0.1f);
            GameObject grenade = Instantiate(grenadePrefab, spawnPos, Quaternion.identity);     

            //GameObject grenade = Instantiate(grenadePrefab, transform.position, Quaternion.identity); // рабочий вариант
            grenade.GetComponent<PlayerGrenadeSystem>().Initialize(throwTarget, GetComponent<Collider2D>());
            Debug.Log($"PlayerGrenadeSystem: Боец {name} бросил гранату в {throwTarget}.");
            //To do: Добавить сюда очистку пути
        }

        lineRenderer.positionCount = 0;
    }

    public void CancelPlanning()
    {
        isPlanning = false;
        lineRenderer.positionCount = 0;
        Debug.Log($"PlayerGrenadeSystem: Бросок гранаты отменён.");
    }
}
