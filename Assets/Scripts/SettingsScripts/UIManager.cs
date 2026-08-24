using UnityEngine.InputSystem;
using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{   
    /* Hitbox:
    To do: Сделать рефакторинг кода
    UI Менеджер отвечающий за управление состояниями UI элементами игры
    */
    
    [Header("Настройки")]
    [Tooltip("Меню интерфейса")]
    [SerializeField] private GameObject menuPanel;
    [Tooltip("Меню окончания миссии")]
    [SerializeField] private GameObject endMissionMenu;
    private TextMeshProUGUI missionResultText;
    private TextMeshProUGUI timeText; 
    private TextMeshProUGUI solderInfoText; 
    private TextMeshProUGUI enemyInfoText;
    private PauseManager pauseManager;
    private TimerManager timerManager;
    private MissionManager missionManager; 
    private static bool isUiOpen = false;
    public static bool uiOpen => isUiOpen;
    private static bool wasPausedBeforeOpen; 



    void Start()
    {
        if (isUiOpen == true) isUiOpen = false;
        if (menuPanel == null)
        {
            Debug.LogError($"UIManager: Обьект {name} компонент MenuPanel не был назначен в Inspector. Запускается автопоиск компонента.");
            Transform tMenuPanel = transform.Find("MenuPanel");
            if (tMenuPanel == null)
            {
                Debug.LogError($"UIManager: Объект {name} автопоиск не нашел компонент MenuPanel!");
            }
            else
            {
                menuPanel = tMenuPanel.gameObject;
                Debug.Log($"UIManager: Обьект {name} автопоиск нашел компонент MenuPanel!");
            }  
        }

        if (endMissionMenu == null)
        {
            Debug.LogError($"UIManager: Обьект {name} компонент EndMissionMenu не был назначен в Inspector. Запускается автопоиск компонента.");
            Transform tEndMissionMenu = transform.Find("EndMissionMenu");
            if (tEndMissionMenu == null)
            {
                Debug.LogError($"UIManager: Обьект {name} автопоиск не нашел компонент EndMissionMenu!");
            }
            else
            {
                endMissionMenu = tEndMissionMenu.gameObject;
                Debug.Log($"UIManager: Обьект {name} автопоиск нашел компонент EndMissionMenu!");
            }
        }
        
        missionResultText = endMissionMenu.transform.Find("MissionResultText").GetComponent<TextMeshProUGUI>(); if (missionResultText == null) Debug.LogError($"UIManager: Обьект {name} компонент MissionResultText не найден!");
        timeText = endMissionMenu.transform.Find("TimeText").GetComponent<TextMeshProUGUI>(); if (timeText == null) Debug.LogError($"UIManager: Обьект {name} компонент TimeText не найден!");
        solderInfoText = endMissionMenu.transform.Find("SolderInfoText").GetComponent<TextMeshProUGUI>(); if (solderInfoText == null) Debug.LogError($"UIManager: Обьект {name} компонент SolderInfoText не найден!");
        enemyInfoText = endMissionMenu.transform.Find("EnemyInfoText").GetComponent<TextMeshProUGUI>(); if (enemyInfoText == null) Debug.LogError($"UIManager: Обьект {name} компонент EnemyInfoText не найден!");
        pauseManager = FindFirstObjectByType<PauseManager>(); if (pauseManager == null) Debug.LogError($"UIManager: Обьект {name} компонент PauseManager не найден!");
        timerManager = FindFirstObjectByType<TimerManager>(); if (timerManager == null) Debug.LogError($"UIManager: Обьект {name} компонент TimerMnaager не найден!");
        missionManager = FindFirstObjectByType<MissionManager>(); if (missionManager == null) Debug.LogError($"UIManager: Обьект {name} компонент MissionManager не найден!");
    }


    void Update()
    {   
        var kb = Keyboard.current; if (kb == null) return;

        if (kb.escapeKey.wasPressedThisFrame && isUiOpen == false && UXManager.uxOpen == true )
        {
            UXManager.CloseAllUX(); 
        }
        else if (kb.escapeKey.wasPressedThisFrame)
        {
            if (isUiOpen == false)
            {
                OpenMenu();
            }
            else
            {
                CloseMenu();
            }
        }
    }


    public void OpenMenu()
    {   
        if (missionManager.missionEnd == true) return;

        wasPausedBeforeOpen = PauseManager.paused;
        if (wasPausedBeforeOpen == false) pauseManager.PauseOn();
        isUiOpen = true;
        menuPanel.SetActive(true);
        Debug.Log($"UImanager: UI панель была открыта.");
    }

    public void CloseMenu()
    {   
        if (missionManager.missionEnd == true) return;

        if (wasPausedBeforeOpen == false) pauseManager.PauseOff();
        isUiOpen = false;
        menuPanel.SetActive(false);
        Debug.Log($"UImanager: UI панель была закрыта.");
    }


    public void OpenVictoryMenu()
    {
        if (isUiOpen == true)
        {
            // Страховка от гонки кадров (issue #107): если пауз-меню уже открыто
            // в момент конца миссии — принудительно закрываем вместо софт-лока.
            // Основной фикс — execution order (MissionManager = -100), это запасной путь.
            Debug.LogWarning($"UIManager: OpenVictoryMenu вызван при isUiOpen == true — принудительно закрываю пауз-меню.");
            menuPanel.SetActive(false);
        }

        isUiOpen = true;
        endMissionMenu.SetActive(true);
        missionResultText.color = Color.green; missionResultText.text = "Миссия пройдена";
        timeText.color = Color.green; if (timerManager.minutes >= 10) timeText.text = $"Затраченное время {timerManager.minutes}:{timerManager.seconds}"; else timeText.text = $"Затраченное время 0{timerManager.minutes}:{timerManager.seconds}";
        solderInfoText.color = Color.green; solderInfoText.text = $"Пострадавшие бойцы {missionManager.currentPlayers}/{missionManager.maxPlayers}";
        enemyInfoText.color = Color.green; enemyInfoText.text = $"Убито врагов {missionManager.currentEnemy}/{missionManager.maxEnemy}";
        pauseManager.PauseOn();
        Debug.Log($"UIManager: Открыта панель победы."); //Rewrite log 
    }

    public void OpenDefeatMenu()
    {
        if (isUiOpen == true)
        {
            // Страховка от гонки кадров (issue #107): см. комментарий в OpenVictoryMenu.
            Debug.LogWarning($"UIManager: OpenDefeatMenu вызван при isUiOpen == true — принудительно закрываю пауз-меню.");
            menuPanel.SetActive(false);
        }

        isUiOpen = true;
        endMissionMenu.SetActive(true);
        missionResultText.color = Color.red; missionResultText.text = "Миссия провалена";
        timeText.color = Color.red; if (timerManager.minutes >= 10) timeText.text = $"Затраченное время {timerManager.minutes}:{timerManager.seconds}"; else timeText.text = $"Затраченное время 0{timerManager.minutes}:{timerManager.seconds}";
        solderInfoText.color = Color.red; solderInfoText.text = $"Пострадавшие бойцы {missionManager.currentPlayers}/{missionManager.maxPlayers}";
        enemyInfoText.color = Color.red; enemyInfoText.text = $"Убито врагов {missionManager.currentEnemy}/{missionManager.maxEnemy}";
        pauseManager.PauseOn();
        Debug.Log($"UIManager: Открыта панель поражения."); //Rewrite log
    }
}
