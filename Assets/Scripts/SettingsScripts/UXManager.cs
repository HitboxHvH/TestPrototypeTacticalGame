using UnityEngine;

public class UXManager : MonoBehaviour
{       
    /* Hitbox:
    Менеджер управляющий UX панелью игрока
    */

    [Header("Настройки:")]
    [Tooltip("Трансформ игрока")]
    public Transform playerTransform;
    private PlayerController playerController;
    private PlayerWeaponSystem playerWeaponSystem;
    private PauseManager pauseManager;
    // Добавить флажек для защиты допустим isUxOpen 



    void Start()
    {       
        playerController = playerTransform.GetComponent<PlayerController>();
        playerWeaponSystem = playerTransform.GetComponent<PlayerWeaponSystem>();
        pauseManager = FindFirstObjectByType<PauseManager>();
    }


    void Update()
    {
        transform.position = new Vector3(playerTransform.position.x, playerTransform.position.y, transform.position.z);
        //To do: сделать так чтобы он подхватывал все скрипты и методы можно было вызвать в кнопках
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
        PlayerController.isUxOpen = true;
        pauseManager.PauseOn();
        foreach (Transform child in transform) child.gameObject.SetActive(true);
        Debug.Log($"UXManager: UX панель бойца {playerTransform.name} активирована. Режим планирования пути для всех бойцов заблокирован.");
    }

    public void CloseUX()
    {   
        
        PlayerController.isUxOpen = false;
        pauseManager.PauseOff();
        foreach (Transform child in transform) child.gameObject.SetActive(false);
        Debug.Log($"UXManager: UX панель бойца {playerTransform.name} деактивирована. Режим планирования пути для всех бойцов разблокирован.");
    }

    public static void CloseAllUX()
    {
        UXManager[] allManagers = FindObjectsByType<UXManager>(FindObjectsSortMode.None);
        foreach (UXManager manager in allManagers) manager.CloseUX();
        Debug.Log($"UXManager: Все UX панели закрыты. Кол-во закрытых панелей: {allManagers.Length}.");
    }
}
