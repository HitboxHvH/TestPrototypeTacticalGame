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
    */

    [Header("Настройки:")]
    [Tooltip("Трансформ игрока")]
    [SerializeField] private Transform playerTransform;
    private PlayerHealthSystem playerHealthSystem;
    private PlayerMovementController playerMovementController;
    private PlayerWeaponSystem playerWeaponSystem;
    private PlayerGrenadePlanning playerGrenadePlanning;
    private PauseManager pauseManager;
    private GameObject stopIndicator;
    private GameObject statsIndicator;
    private GameObject healthInfo;
    private Image healtInfoImage;
    private TextMeshProUGUI healthInfoText;
    private TextMeshProUGUI ammoText;
    private TextMeshProUGUI grenadeText;//Test new code
    private TextMeshProUGUI nameText;//Test new code
    private EventSystem eventSystem;
    private Camera cam;
    private bool isStopped = false;
    private static bool isUxOpen = false;
    private bool isHovered = false;//To do: хз можно будет потом просто ссылаться на булевую переменную из PlayerMovementController
    private bool wasPausedBeforeOpen = false;
    public bool stopped => isStopped;
    public static bool uxOpen => isUxOpen;



    void Start()
    {
        //To do: Позже сделать глобал переработку 
        //To do: Сделать так чтобы нельзя было нажимать на кнопки где уже нет возможности воспользоваться их функционалом
        if (isUxOpen == true) isUxOpen = false;
        playerHealthSystem = playerTransform.GetComponent<PlayerHealthSystem>();
        playerMovementController = playerTransform.GetComponent<PlayerMovementController>();
        playerWeaponSystem = playerTransform.GetComponent<PlayerWeaponSystem>();
        playerGrenadePlanning = playerTransform.GetComponent<PlayerGrenadePlanning>();
        pauseManager = FindFirstObjectByType<PauseManager>();
        stopIndicator = transform.Find("StopIndicator").gameObject;
        statsIndicator = transform.Find("StatsIndicator").gameObject;
        healthInfo = statsIndicator.transform.Find("HealthInfo").gameObject;
        healtInfoImage = healthInfo.GetComponent<Image>();
        healthInfoText = healthInfo.GetComponentInChildren<TextMeshProUGUI>();
        ammoText = statsIndicator.transform.Find("AmmoText").GetComponent<TextMeshProUGUI>();
        grenadeText = statsIndicator.transform.Find("GrenadeText").GetComponent<TextMeshProUGUI>();//Test new code
        nameText = statsIndicator.transform.Find("NameText").GetComponent<TextMeshProUGUI>(); //Test new code
        eventSystem = EventSystem.current;
        cam = Camera.main;
    }


    void Update()
    {       
        //To do: Опять визуальный баг с эффектом телепортации UX панели
        if (isUxOpen == false && isStopped == false && isHovered == false) return;
        transform.position = new Vector3(playerTransform.position.x, playerTransform.position.y, transform.position.z);

        //Test new unstable code
        if (playerHealthSystem.dead == true && isHovered == true) CloseStatsIndicator();
        if (playerHealthSystem.dead == true) CloseStopIndicator();

        if (Mouse.current.leftButton.wasPressedThisFrame && isUxOpen == true && (IsPointerOverUI() == false || IsPointerOverWorldObject() == true))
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
        //To do: Если удерживать панель открытой и перс умрет панель не закроется
        //To do: Свериться с референсом обновляются ли там каждый кадр данные или нет
        //To do: При открытии панели она резко скачет до  нужного места что делает не много не приятно
        isHovered = true;
        statsIndicator.SetActive(true);
        ammoText.text = $"{playerWeaponSystem.currentAmmo}/{playerWeaponSystem.maxAmmo}";//Test new code
        grenadeText.text = $"{playerGrenadePlanning.grenades}"; //Test new code
        nameText.text = $"{playerTransform.name}";

        //To do: Потом оптимизировать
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
            //Здесь уже красный должен быть
        }
    }

    public void CloseStatsIndicator()//Доработать потом
    {   
        //To do: Можно добавить лог потом
        if (isHovered == false) return;
 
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
        //To do: Есть баг когда стоп индикатор остается на игроке после смерти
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
