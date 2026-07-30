using UnityEngine.InputSystem;
using UnityEngine;

public class UIManager : MonoBehaviour
{   
    /* Hitbox:
    UI Менеджер отвечающий за управление состояниями UI элементами игры
    */
    
    [Header("Настройки")]
    [Tooltip("Панель UI")] //Rename
    [SerializeField] private GameObject uiPanel; //Test
    private static bool isUiOpen = false;
    public static bool uiOpen => isUiOpen;



    void Start()
    {
        //To do: Добавить автозакрытие UI при старте если я забуду выключить в редакторе
        if (isUiOpen == true) isUiOpen = false;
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

    public void OpenUI()
    {
        isUiOpen = true;
        uiPanel.SetActive(true);
        Debug.Log($"UImanager: UI панель была открыта.");
    }

    public void CloseUI()
    {
        isUiOpen = false;
        uiPanel.SetActive(false);
        Debug.Log($"UImanager: UI панель была закрыта.");
    }
}
