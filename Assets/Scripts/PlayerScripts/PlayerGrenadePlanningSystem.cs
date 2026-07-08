using UnityEngine.InputSystem;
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

    [Header("Настройки планирования гранаты:")] //Rename
    [Tooltip("Префаб гранаты")]
    public GameObject grenadePrefab;
    [Tooltip("Максимальная дистанция броска")]
    public float maxThrowDistance = 10f;
    private LineRenderer lineRenderer; //Ренеймнуть на армор лайнрендер допустим
    private bool isPlanning = false;
    private Vector2 throwTarget;


    // ################################################

    private Camera cam;
    private Vector2 mousePosition;

    private bool grenadeInputReady = false; //To do: это был костыль для защиты от бага (если убрать этот флаг то граната будет моментально кидаться)
    private bool isLocalGrenadeMode = false; //Test new code
    private static bool isGlobalGrenadeMode = false; //Test new code Потом ренеймнуть и сделать что то по типу isLocal/Global Grenade Draging/Planing
    public static bool grenadeMode => isGlobalGrenadeMode;//Test

    // ################################################



    void Start()
    {   
        //To do: Потом переписать скрипт
        lineRenderer = transform.Find("Armor").GetComponent<LineRenderer>();
        cam = Camera.main;
    }

    void Update() //Rename to UpdateGrenadeInput
    {   
        mousePosition = cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());

        if (isLocalGrenadeMode == false) return;

        if (grenadeInputReady == false)
        {
            grenadeInputReady = true;
            return;
        }

        UpdatePlanning(mousePosition);

        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            isLocalGrenadeMode = false;
            isGlobalGrenadeMode = false; //Test new code
            ThrowGrenade();
        }

        if (Mouse.current.rightButton.wasReleasedThisFrame)
        {
            isLocalGrenadeMode = false;
            isGlobalGrenadeMode = false; //Test new code
            CancelPlanning();
        }
    }

    public void HandleGrenadeInput() //Rename
    {
        isLocalGrenadeMode = true;
        isGlobalGrenadeMode = true; //Test new code
        grenadeInputReady = false;
        StartPlanning(transform.position);
        Debug.Log($"PlayerGrenadePlanningSystem: Боец {name} в режиме броска гранаты.");//To do: Доработать лог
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
            Vector2 spawnPos = (Vector2)transform.position + ((throwTarget - (Vector2)transform.position).normalized * 0.1f);
            GameObject grenade = Instantiate(grenadePrefab, spawnPos, Quaternion.identity);     
            grenade.GetComponent<PlayerGrenadeSystem>().GrenadeInitialization(throwTarget, GetComponent<Collider2D>());
            Debug.Log($"PlayerGrenadePlanningSystem: Боец {name} бросил гранату в {throwTarget}.");
        }

        lineRenderer.positionCount = 0;
    }

    public void CancelPlanning()
    {
        isPlanning = false;
        lineRenderer.positionCount = 0;
        Debug.Log($"PlayerGrenadePlanningSystem: Бросок гранаты отменён.");
    }
}
