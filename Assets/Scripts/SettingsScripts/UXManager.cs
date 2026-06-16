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
    private static bool isUxOpen = false;
    public static bool uxOpen => isUxOpen;



    void Start()
    {       
        playerController = playerTransform.GetComponent<PlayerController>();
        playerWeaponSystem = playerTransform.GetComponent<PlayerWeaponSystem>();
        pauseManager = FindFirstObjectByType<PauseManager>();
    }


    void Update()
    {
        transform.position = new Vector3(playerTransform.position.x, playerTransform.position.y, transform.position.z);
    }


    public void ReloadWeapon()
    {   
        //To do: Вообще должно вызываться после того как пауза закончится (мб буфер действий поможет?)
        pauseManager.PauseOff();
        CloseUX();
        playerWeaponSystem.ReloadWeapon();
    }

    public void ClearPathPoints()
    {   
        pauseManager.PauseOff();
        CloseUX();
        playerController.ClearPathPoints();
    }


    public void OpenUX()
    {   
        if (isUxOpen == true) return;
        isUxOpen = true;
        pauseManager.PauseOn();
        foreach (Transform child in transform) child.gameObject.SetActive(true);
        Debug.Log($"UXManager: UX панель бойца {playerTransform.name} активирована. Режим планирования пути для всех бойцов заблокирован.");
    }

    public void CloseUX()
    {      
        if (isUxOpen == false) return;
        isUxOpen = false;
        pauseManager.PauseOff();
        foreach (Transform child in transform) child.gameObject.SetActive(false);
        Debug.Log($"UXManager: UX панель бойца {playerTransform.name} деактивирована. Режим планирования пути для всех бойцов разблокирован.");
    }

    public static void CloseAllUX()
    {   
        if (isUxOpen == false) return;
        UXManager[] allManagers = FindObjectsByType<UXManager>(FindObjectsSortMode.None);
        foreach (UXManager manager in allManagers) manager.CloseUX();
        Debug.Log($"UXManager: Все UX панели закрыты. Кол-во закрытых панелей: {allManagers.Length}.");
    }
}
