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
    To do: Переписать коментарий
    */

    [Header("Настройки:")]
    [Tooltip("Кнопка перезарядки")]
    [SerializeField] private Button reloadButton;
    [Tooltip("Кнопка гранаты")]
    [SerializeField] private Button grenadeButton;
    [Tooltip("Кнопка лечения")]
    [SerializeField] private Button healButton; //To do: Пока не используется, будет задействоваться позже
    [Tooltip("Кнопка очистки")]
    [SerializeField] private Button clearButton;
    [Tooltip("Трансформ игрока")]
    [SerializeField] private Transform playerTransform;
    //To do: Позже сделать подтягивание значений инпута из 1 централизованного сервиса InputService
    private Camera cam;
    private EventSystem eventSystem;
    private static bool wasPausedBeforeOpen;
    private static bool isUxOpen = false;
    public static bool uxOpen => isUxOpen;


    // Test new outunstable code
    private SpriteRenderer hoverIndicatorSprRend; //To do: Потом вынести именно обьектом в канвас а не геймобжектом который является дочеркой бойца



    private PlayerWeaponSystem playerWeaponSystem;
    private PlayerGrenadePlanning playerGrenadePlanning;
    private PlayerHealthSystem playerHealthSystem;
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
        hoverIndicatorSprRend = playerTransform.Find("HoverIndicator").GetComponent<SpriteRenderer>(); if (hoverIndicatorSprRend == null) Debug.LogError($"UXManager: Обьект {name} компонент HoverIndicator не найден!");
    }


    void Update()
    {
        transform.position = new Vector3(playerTransform.position.x, playerTransform.position.y, transform.position.z);
        StatsIndicatorUpdate();
        StopIndicatorUpdate();
        ButtonsStateUpdate();
        
        //To do: Переносить HoverIndicator не надо это анимация дочерка обьекта а эту проверку с отключением надо убрать отсюда в систему оружия
        if (playerHealthSystem.dead == true && reloadAnimation.activeSelf == true) reloadAnimation.SetActive(false);
        
        //To do: При нажатии esc UX панель должна закрываться, а пока что будет доп проверкка "UIManager.uiOpen == false"
        if (Mouse.current.leftButton.wasPressedThisFrame && isUxOpen == true && UIManager.uiOpen == false && ((IsPointerOverUI() == false) || IsPointerOverWorldObject() == true)) CloseAllUX();
    }
    

    private void ButtonsStateUpdate()
    {
        if (reloadButton != null) reloadButton.interactable = playerWeaponSystem.currentAmmo < playerWeaponSystem.maxAmmo + 1;
        if (grenadeButton != null) grenadeButton.interactable = playerGrenadePlanning.grenades > 0;
        //To do: Добавить кнопку лечения
        bool movementBool = playerMovementController.hasPath == true || playerMovementController.stopped == true; //Test new code
        if (clearButton != null) clearButton.interactable = movementBool == true || playerGrenadePlanning.grInptready == true; //Test new code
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


    private void StatsIndicatorUpdate()
    {
        if (playerMovementController.hovered == true && playerHealthSystem.dead == false)
        {
            nameText.text = $"{playerTransform.name}";
            ammoText.text = $"{playerWeaponSystem.currentAmmo}/{playerWeaponSystem.maxAmmo}";
            grenadeText.text = $"{playerGrenadePlanning.grenades}";

            //To do: Дизайн индикатора хп временный позже свериться с игрой рефернсом и переработать дизайн
            if (playerHealthSystem.health >= 85f)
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


            if (statsIndicator.activeSelf == true) return;
            statsIndicator.SetActive(true);
            Debug.Log($"UXManager: StatsIndicator бойца {playerTransform.name} активирован.");
        }
        else if (playerMovementController.hovered == false && playerHealthSystem.dead == false || playerHealthSystem.dead == true) 
        {
            if (statsIndicator.activeSelf == false) return;
            statsIndicator.SetActive(false);
            Debug.Log($"UXManager: StatsIndicator бойца {playerTransform.name} деактивирован.");
        }
    }

    
    private void StopIndicatorUpdate()
    {
        if (playerMovementController.stopped == true && playerHealthSystem.dead == false)
        {
            if (stopIndicator.activeSelf == true) return;
            stopIndicator.SetActive(true);
            Debug.Log($"UXManager: StopIndicator бойца {playerTransform.name} активирован.");
        }
        else if (playerMovementController.stopped == false && playerHealthSystem.dead == false || playerHealthSystem.dead == true)
        {
            if (stopIndicator.activeSelf == false) return;
            stopIndicator.SetActive(false);
            Debug.Log($"UXManager: StopIndicator бойца {playerTransform.name} деактивирован.");
        }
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
        CloseUX();
    }

    //To do: Добавить метод лечения

    public void ClearPathPoints() //Rename 
    {   
        playerMovementController.ClearPathPoints();
        playerGrenadePlanning.ClearGrenadePlanning(); //Test new code
        CloseUX();
    } 
}
