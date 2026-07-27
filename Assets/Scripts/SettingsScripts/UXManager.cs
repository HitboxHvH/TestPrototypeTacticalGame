using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine;
using TMPro;

public class UXManager : MonoBehaviour
{       
    /* Hitbox:
    Менеджер UX панели бойца игрока.
    Отвечает за:
    - Открытие и закрытие UX панели по запросу от PlayerController
    - Глобальный флаг uxOpen блокирующий действия всех бойцов пока панель открыта
    - Проксирование команд игрока к системам бойца (перезарядка, очистка пути)
    - Позиционирование панели относительно бойца в реальном времени
    To do: Сделать тотальный рефакторинг кода
    To do: Переписать коментарий
    */

    [Header("Настройки:")]
    [Tooltip("Кнопка перезарядки")]
    [SerializeField] private Button reloadButton;
    [Tooltip("Кнопка гранаты")]
    [SerializeField] private Button grenadeButton;
    //Тут кнопка лечения будет
    [Tooltip("Кнопка очистки")]
    [SerializeField] private Button clearButton;
    [Tooltip("Трансформ игрока")]
    [SerializeField] private Transform playerTransform;
    private Camera cam; //To do: Потом подтягивать значения мыши из 1 централизованного скрипта
    private Vector2 mousePosition;
    private EventSystem eventSystem;
    private bool isHovered = false; //To do: Можно будет потом теоретически ссылаться на булевую переменную isHovered из PlayerMovementController
    private bool isStopped = false;
    private bool wasPausedBeforeOpen = false;
    private static bool isUxOpen = false;
    public bool stopped => isStopped;
    public static bool uxOpen => isUxOpen;


    private PlayerWeaponSystem playerWeaponSystem;
    private PlayerGrenadePlanning playerGrenadePlanning;
    private PlayerHealthSystem playerHealthSystem; //To do: Необходимо позже добавить метод лечения
    private PlayerMovementController playerMovementController;
    private PauseManager pauseManager;


    private GameObject reloadAnimation; //Test new unstable code
    private GameObject stopIndicator; 
    private GameObject statsIndicator;
    private GameObject healthInfo;
    private Image healtInfoImage;
    private TextMeshProUGUI nameText;
    private TextMeshProUGUI ammoText;
    private TextMeshProUGUI grenadeText;
    private TextMeshProUGUI healthInfoText;    
    
    
    
    void Start()
    {
        if (isUxOpen == true) isUxOpen = false;
        if (reloadButton == null) reloadButton = transform.Find("ReloadButton")?.GetComponent<Button>(); if (reloadButton == null) Debug.LogError($"UXManager: Обьект {name} компонент ReloadButton не найден!");
        if (grenadeButton == null) grenadeButton = transform.Find("GrenadeButton")?.GetComponent<Button>(); if (grenadeButton == null) Debug.LogError($"UXManager: Обьект {name} компонент GrenadeButton не найден!");
        //To do: Здесь добавить кнопку лечения
        if (clearButton == null) clearButton = transform.Find("ClearButton")?.GetComponent<Button>(); if (clearButton == null) Debug.LogError($"UXManager: Обьект {name} компонент ClearButton не найден!");
        cam = Camera.main; if (cam == null) Debug.LogError($"UXManager: Обьект {name} компонент Camera не найден!");
        eventSystem = EventSystem.current; if (eventSystem == null) Debug.LogError($"UXManager: Обьект {name} компонент EventSystem не найден!");
        playerWeaponSystem = playerTransform.GetComponent<PlayerWeaponSystem>(); if (playerWeaponSystem == null) Debug.LogError($"UXManager: Обьект {name} компонент PlayerWeaponSystem не найден!");
        playerGrenadePlanning = playerTransform.GetComponent<PlayerGrenadePlanning>(); if (playerGrenadePlanning == null) Debug.LogError($"UXManager: Обьект {name} компонент PlayerGrenadePlanning не найден!");
        playerHealthSystem = playerTransform.GetComponent<PlayerHealthSystem>(); if (playerHealthSystem == null) Debug.LogError($"UXManager: Обьект {name} компонент PlayerHeathSystem не найден!");
        playerMovementController = playerTransform.GetComponent<PlayerMovementController>(); if (playerMovementController == null) Debug.LogError($"UXManager: Обьект {name} компонент PlayerMovementController не найден!");
        pauseManager = FindFirstObjectByType<PauseManager>(); if (pauseManager == null) Debug.LogError($"UXManager: Обьект {name} компонент PauseManager не найден!");
        reloadAnimation = transform.Find("ReloadAnimation").gameObject; //Test new unstable code
        stopIndicator = transform.Find("StopIndicator").gameObject; if (stopIndicator == null) Debug.LogError($"UXManager: Обьект {name} компонент StopIndicator не найден!");
        statsIndicator = transform.Find("StatsIndicator").gameObject; if (statsIndicator == null) Debug.LogError($"UXManager: Обьект {name} компонент StatsIndicator не найден!");
        healthInfo = statsIndicator.transform.Find("HealthInfo").gameObject; if (healthInfo == null) Debug.LogError($"UXManager: Обьект {name} компонент HealthInfo не найден!");
        healtInfoImage = healthInfo.GetComponent<Image>(); if (healtInfoImage == null) Debug.LogError($"UXManager: Обьект {name} компонент HealthInfoImage не найден!");
        nameText = statsIndicator.transform.Find("NameText").GetComponent<TextMeshProUGUI>(); if (nameText == null) Debug.LogError($"UXManager: Обьект {name} компонент NameText не найден!");
        ammoText = statsIndicator.transform.Find("AmmoText").GetComponent<TextMeshProUGUI>(); if (ammoText == null) Debug.LogError($"UXManager: Обьект {name} компонент AmmoText не найден!");
        grenadeText = statsIndicator.transform.Find("GrenadeText").GetComponent<TextMeshProUGUI>(); if (grenadeText == null) Debug.LogError($"UXManager: Обьект {name} компонент GrenadeText не найден!");
        healthInfoText = healthInfo.GetComponentInChildren<TextMeshProUGUI>(); if (healthInfoText == null) Debug.LogError($"UXManager: Обьект {name} компонент HealthInfoText не найден!");   
    }


    void Update()
    {
        //if (isUxOpen == false && isStopped == false && isHovered == false) return;
        transform.position = new Vector3(playerTransform.position.x, playerTransform.position.y, transform.position.z);
        StatsIndicatorUpdate();
        UpdateButtonsState();
        if (playerHealthSystem.dead == true && reloadAnimation.activeSelf == true) reloadAnimation.SetActive(false); //Test new unstable code 
        if (playerHealthSystem.dead == true && isHovered == true) CloseStatsIndicator();
        if (playerHealthSystem.dead == true && isStopped == true) CloseStopIndicator();
        if (Mouse.current.leftButton.wasPressedThisFrame && isUxOpen == true && (IsPointerOverUI() == false || IsPointerOverWorldObject() == true)) CloseAllUX();
    }

    private void StatsIndicatorUpdate()
    {   
        //To do (low): Rewrite new unstable code 
        if (isHovered == false) return; //Old stable code

        nameText.text = $"{playerTransform.name}";
        ammoText.text = $"{playerWeaponSystem.currentAmmo}/{playerWeaponSystem.maxAmmo}";
        grenadeText.text = $"{playerGrenadePlanning.grenades}";
        
        if (playerHealthSystem.health >= 85f) //Пока нормально но чуть позже не много подкорректировать
        {
            healthInfo.SetActive(false);
        }
        else if (playerHealthSystem.health >= 60f && playerHealthSystem.health < 85f)
        {
            healthInfo.SetActive(true);
            healtInfoImage.color = new Color(1f, 0.5f, 0f);
            healthInfoText.color = new Color(0.5f, 0.2f, 0f);
        }
        else
        {
            healthInfo.SetActive(true);
            healtInfoImage.color = Color.red;
            healthInfoText.color = new Color(0.4f, 0f, 0f);
        }
    }

    private void UpdateButtonsState()
    {
        if (reloadButton != null) reloadButton.interactable = playerWeaponSystem.currentAmmo < playerWeaponSystem.maxAmmo + 1;
        if (grenadeButton != null) grenadeButton.interactable = playerGrenadePlanning.grenades > 0;
        //To do: тут будет кнопка лечения
        if (clearButton != null) clearButton.interactable = playerMovementController.hasPath == true;
    }


    private bool IsPointerOverUI()
    {
        return eventSystem != null && eventSystem.IsPointerOverGameObject();
    }

    private bool IsPointerOverWorldObject()
    {   
        mousePosition = cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        RaycastHit2D worldObjectHit = Physics2D.Raycast(mousePosition, Vector2.zero);
        return worldObjectHit.collider != null;
    }


    public void OpenStatsIndicator()
    {   
        if (isHovered == true) return; //Test new unstable code

        isHovered = true;
        statsIndicator.SetActive(true);
        Debug.Log($"UXManager: StatsIndicator бойца {playerTransform.name} активирован.");
    }

    public void CloseStatsIndicator()
    {   
        if (isHovered == false) return; //Test new unstable code

        isHovered = false;
        statsIndicator.SetActive(false);
        Debug.Log($"UXManager: StatsIndicator бойца {playerTransform.name} деактивирован.");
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
        foreach (Transform child in transform) if (child.gameObject != stopIndicator && child.gameObject != statsIndicator && child.gameObject != reloadAnimation) child.gameObject.SetActive(true);//Test new code
        Debug.Log($"UXManager: UX панель бойца {playerTransform.name} активирована.");
    }

    public void CloseUX()
    {   
        if (wasPausedBeforeOpen == false) pauseManager.PauseOff();
        isUxOpen = false;
        foreach (Transform child in transform) if (child.gameObject != stopIndicator && child.gameObject != statsIndicator && child.gameObject != reloadAnimation) child.gameObject.SetActive(false);
        Debug.Log($"UXManager: UX панель бойца {playerTransform.name} деактивирована.");
    }

    public static void CloseAllUX()
    {   
        UXManager[] allManagers = FindObjectsByType<UXManager>(FindObjectsSortMode.None);
        foreach (UXManager manager in allManagers) manager.CloseUX();
        Debug.Log($"UXManager: Все UX панели закрыты. Кол-во закрытых панелей: {allManagers.Length}.");
    }


    public void ReloadWeapon()
    {
        playerWeaponSystem.ReloadWeapon();
        CloseUX();
    }

    public void UseGrenade()
    {   
        playerGrenadePlanning.HandleGrenadeInput();
        CloseUX(); //To do: Если не ошибаюсь то гранаты не должны закрывать UX(Чуть позже свериться с референсом)
    }

    //To do: Тут потом будет метод лечения

    public void ClearPathPoints()
    {   
        playerMovementController.ClearPathPoints();
        CloseUX();
    } 
}
