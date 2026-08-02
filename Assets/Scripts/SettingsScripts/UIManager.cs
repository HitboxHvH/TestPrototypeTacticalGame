using UnityEngine.InputSystem;
using UnityEngine;

public class UIManager : MonoBehaviour
{   
    /* Hitbox:
    UI Менеджер отвечающий за управление состояниями UI элементами игры
    */
    
    [Header("Настройки")]
    [Tooltip("Панель UI")] //Rename
    [SerializeField] private GameObject menuPanel;
    [Tooltip("Меню победы")]
    [SerializeField] private GameObject victoryMenu;
    [Tooltip("Меню проигрыша")]
    [SerializeField] private GameObject loseMenu;
    private PauseManager pauseManager; //Test new code
    private static bool isUiOpen = false;
    public static bool uiOpen => isUiOpen;



    void Start()
    {
        if (isUiOpen == true) isUiOpen = false; //To do: Добавить автозакрытие UI при старте если я забуду выключить в редакторе
        pauseManager = FindFirstObjectByType<PauseManager>(); //To do: add null guard
    }


    void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isUiOpen == false)
            {
                OpenUI();
            }
            else
            {
                CloseUI();
            }
        }
    }


    //
    public void OpenUI()
    {
        isUiOpen = true;
        menuPanel.SetActive(true);
        pauseManager.PauseOn();//Test new code
        Debug.Log($"UImanager: UI панель была открыта.");
    }

    public void CloseUI()
    {
        isUiOpen = false;
        menuPanel.SetActive(false);
        Debug.Log($"UImanager: UI панель была закрыта.");
    }

    public void OpenWictoryMenu()
    {   
        if (isUiOpen == true) return; //Test new code

        //To do: Добавить ограничение на использование камеры во время UI
        isUiOpen = true;
        victoryMenu.SetActive(true);
        pauseManager.PauseOn(); //Test new code
        Debug.Log("Test");
    }

    public void OpenLoseMenu()
    {   
        if (isUiOpen == true) return; //Test new code

        //To do: Добавить ограничение на использование камеры во время UI
        isUiOpen = true;
        loseMenu.SetActive(true);
        pauseManager.PauseOn(); //Test new code
        Debug.Log("Test2");
    }
}
