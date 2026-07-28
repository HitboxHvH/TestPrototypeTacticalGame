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

    private void OpenUI()
    {
        isUiOpen = true;
        uiPanel.SetActive(true);
        Debug.Log($"UImanager: UI панель была открыта нажатием на клавишу esc.");
    }

    private void CloseUI()
    {
        isUiOpen = false;
        uiPanel.SetActive(false);
        Debug.Log($"UImanager: UI панель была закрыта нажатием на клавишу esc.");
    }
}
