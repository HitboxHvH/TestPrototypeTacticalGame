using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine;

public class UXManager : MonoBehaviour
{       
    /* Hitbox:
    Менеджер UX панели бойца игрока.
    Отвечает за:
    - Открытие и закрытие UX панели по запросу от PlayerController
    - Глобальный флаг uxOpen блокирующий действия всех бойцов пока панель открыта
    - Проксирование команд игрока к системам бойца (перезарядка, очистка пути)
    - Позиционирование панели относительно бойца в реальном времени
    */

    [Header("Настройки:")]
    [Tooltip("Трансформ игрока")]
    public Transform playerTransform;
    private PlayerMovementController playerMovementController;
    private PlayerGrenadePlanning playerGrenadePlanning;
    private PlayerWeaponSystem playerWeaponSystem;
    private PauseManager pauseManager;
    private GameObject stopIndicator;
    private GameObject statsIndicator;//Test new code To do: Потом ренеймнуть на StatsPanel (Можно будет потом вызывать прям здесь в UX менеджере а не в скрипте игрока)
    private EventSystem eventSystem;
    private Camera cam;
    private bool isStopped = false;
    public bool stopped => isStopped;
    private static bool isUxOpen = false;
    public static bool uxOpen => isUxOpen;
    private bool isHovered = false;//To do: хз можно будет потом просто ссылаться на булевую переменную из PlayerMovementController
    private bool wasPausedBeforeOpen = false; //Test new code (потом можно будет попробовать перенести ее в PauseManager)



    void Start()
    {       
        if (isUxOpen == true) isUxOpen = false;
        playerMovementController = playerTransform.GetComponent<PlayerMovementController>();
        playerGrenadePlanning = playerTransform.GetComponent<PlayerGrenadePlanning>();
        playerWeaponSystem = playerTransform.GetComponent<PlayerWeaponSystem>();
        pauseManager = FindFirstObjectByType<PauseManager>();
        stopIndicator = transform.Find("StopIndicator").gameObject;
        statsIndicator = transform.Find("StatsIndicator").gameObject;//Test new code
        eventSystem = EventSystem.current;
        cam = Camera.main;
    }


    void Update()
    {   
        if (isUxOpen == false && isStopped == false && isHovered == false) return;

        transform.position = new Vector3(playerTransform.position.x, playerTransform.position.y, transform.position.z);

        if (Mouse.current.leftButton.wasPressedThisFrame && (IsPointerOverUI() == false || IsPointerOverWorldObject() == true))
        {
            CloseAllUX();
        }
    }


    private bool IsPointerOverUI()
    {
        return eventSystem != null && eventSystem.IsPointerOverGameObject();
    }

    private bool IsPointerOverWorldObject()
    {   
        Vector2 mousePosition = cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        RaycastHit2D worldObjectHit = Physics2D.Raycast(mousePosition, Vector2.zero);
        return worldObjectHit.collider != null;
    }


    public void ReloadWeapon()
    {
        playerWeaponSystem.ReloadWeapon();
        CloseUX();
    }
    public void ClearPathPoints()
    {   
        playerMovementController.ClearPathPoints();
        CloseUX();
    }

    public void UseGrenade()
    {   
        playerGrenadePlanning.HandleGrenadeInput();
        CloseUX(); //To do: Если не ошибаюсь то гранаты не должны закрывать UX(Чуть позже свериться с референсом)
    }


    public void OpenStatsIndicator()//Доработать потом
    {
        isHovered = true;
        statsIndicator.SetActive(true);
    }

    public void CloseStatsIndicator()//Доработать потом
    {   
        isHovered = false;
        statsIndicator.SetActive(false);
    }

    
    public void OpenStopIndicator()
    {   
        if (isStopped == true)
        {
            Debug.Log($"UXManager: StopIndicator бойца {playerTransform.name} уже активирован, повторная активация не возможна.");
            return;
        }

        isStopped = true;
        stopIndicator.SetActive(true);
        Debug.Log($"UXManager: StopIndicator бойца {playerTransform.name} активирован.");
    }

    public void CloseStopIndicator()
    {   
        if (isStopped == false)
        {
            Debug.Log($"UXManager: StopIndicator бойца {playerTransform.name} уже деактивирован, повторная деактивация не возможна.");
            return;
        }

        isStopped = false;
        stopIndicator.SetActive(false);
        Debug.Log($"UXManager: StopIndicator бойца {playerTransform.name} деактивирован.");
    }


    public void OpenUX()
    {
        wasPausedBeforeOpen = PauseManager.paused;
        if (wasPausedBeforeOpen == false) pauseManager.PauseOn();
        isUxOpen = true;
        //foreach (Transform child in transform) if (child.gameObject != stopIndicator) child.gameObject.SetActive(true);//Old code
        foreach (Transform child in transform) if (child.gameObject != stopIndicator && child.gameObject != statsIndicator) child.gameObject.SetActive(true);//Test new code
        Debug.Log($"UXManager: UX панель бойца {playerTransform.name} активирована.");
    }

    public void CloseUX()
    {
        if (wasPausedBeforeOpen == false) pauseManager.PauseOff();
        isUxOpen = false;
        foreach (Transform child in transform) child.gameObject.SetActive(false);
        Debug.Log($"UXManager: UX панель бойца {playerTransform.name} деактивирована.");
    }

    public static void CloseAllUX()
    {   
        UXManager[] allManagers = FindObjectsByType<UXManager>(FindObjectsSortMode.None);
        foreach (UXManager manager in allManagers) manager.CloseUX();
        Debug.Log($"UXManager: Все UX панели закрыты. Кол-во закрытых панелей: {allManagers.Length}.");
    }
}
