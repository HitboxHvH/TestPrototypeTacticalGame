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
    private PlayerController playerController;
    private PlayerWeaponSystem playerWeaponSystem;
    private PauseManager pauseManager;
    private GameObject stopIndicator;
    private bool isStopped = false;
    public bool stopped => isStopped;
    private static bool isUxOpen = false;
    public static bool uxOpen => isUxOpen;



    void Start()
    {       
        if (isUxOpen == true) isUxOpen = false;
        playerController = playerTransform.GetComponent<PlayerController>();
        playerWeaponSystem = playerTransform.GetComponent<PlayerWeaponSystem>();
        pauseManager = FindFirstObjectByType<PauseManager>();
        stopIndicator = transform.Find("StopIndicator").gameObject;
    }


    void Update()
    {   
        //To do: Потом проблему с постоянной сменой позиции надо будет решить
        transform.position = new Vector3(playerTransform.position.x, playerTransform.position.y, transform.position.z);
    }


    public void ReloadWeapon()
    {   
        //To do: Вообще должно вызываться после того как пауза закончится (мб буфер действий поможет?)
        playerWeaponSystem.ReloadWeapon();
        CloseUX();
    }
    public void ClearPathPoints()
    {   
        playerController.ClearPathPoints();
        CloseUX();
    }

    public void UseGrenade() // Test
    {   
        playerController.HandleGrenadeInput();
        CloseUX();
    }

    
    public void OpenStopIndicator()
    {   
        if (isStopped == false)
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
        if (isStopped == true)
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
        isUxOpen = true;
        foreach (Transform child in transform) if (child.gameObject != stopIndicator) child.gameObject.SetActive(true);
        pauseManager.PauseOn();
        Debug.Log($"UXManager: UX панель бойца {playerTransform.name} активирована.");
    }

    public void CloseUX()
    {   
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
