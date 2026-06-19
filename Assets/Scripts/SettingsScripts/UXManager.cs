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
    private static bool isUxOpen = false;
    public static bool uxOpen => isUxOpen;



    void Start()
    {       
        playerController = playerTransform.GetComponent<PlayerController>();
        playerWeaponSystem = playerTransform.GetComponent<PlayerWeaponSystem>();
        pauseManager = FindFirstObjectByType<PauseManager>();
        stopIndicator = transform.Find("StopIndicator").gameObject;
    }


    void Update()
    {
        transform.position = new Vector3(playerTransform.position.x, playerTransform.position.y, transform.position.z);
    }


    public void ReloadWeapon()
    {   
        //To do: Вообще должно вызываться после того как пауза закончится (мб буфер действий поможет?)
        CloseUX();// Ссылаться на другой клоуз без связи с паузой
        playerWeaponSystem.ReloadWeapon();
    }

    public void ClearPathPoints()
    {   
        CloseUX(); // Ссылаться на другой клоуз без связи с паузой
        playerController.ClearPathPoints();
    }


    public void OpenUX()
    {
        isUxOpen = true;
        foreach (Transform child in transform) if (child.gameObject != stopIndicator) child.gameObject.SetActive(true);
        pauseManager.PauseOn(); //To do: Потом регулирование паузы сделать отдельно
        Debug.Log($"UXManager: UX панель бойца {playerTransform.name} активирована. Режим планирования пути для всех бойцов заблокирован.");
    }

    public void CloseUX()
    {   
        isUxOpen = false;
        foreach (Transform child in transform) child.gameObject.SetActive(false);
        pauseManager.PauseOff();//To do: Потом регулирование паузы сделать отдельно
        Debug.Log($"UXManager: UX панель бойца {playerTransform.name} деактивирована. Режим планирования пути для всех бойцов разблокирован.");
    }

    public static void CloseAllUX()
    {   
        UXManager[] allManagers = FindObjectsByType<UXManager>(FindObjectsSortMode.None);
        foreach (UXManager manager in allManagers) manager.CloseUX();
        Debug.Log($"UXManager: Все UX панели закрыты. Кол-во закрытых панелей: {allManagers.Length}.");
    }
}
