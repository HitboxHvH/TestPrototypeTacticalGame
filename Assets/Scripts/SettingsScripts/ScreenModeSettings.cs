using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using TMPro; 

public class ScreenModeSettings : MonoBehaviour
{
    /* Hitbox:
    Система управления режимом экрана игры
    обработка переключение между режимами экрана
    */
    
    [Header("Настройки UI:")]
    public TMP_Dropdown screenModeDropdown; // Получение компонента TMP_Dropdown
    public Button leftArrowButton;  // Кнопка для переключения влево
    public Button rightArrowButton; // Кнопка для переключения вправо


    void Start()
    {
        List<string> options = new List<string>
        {
            "Fullscreen", 
            "Borderless", 
            "Windowed"  
        };

        // Очистка старых опций & Добавление новых опций
        screenModeDropdown.ClearOptions();
        screenModeDropdown.AddOptions(options);
        
        // Устанавливка текущего режима экрана как выбранного
        SetDropdownFromCurrentMode();
        
        // Добавление обработчика Dropdown & обработчиков кнопок
        screenModeDropdown.onValueChanged.AddListener(OnScreenModeChanged);
        leftArrowButton.onClick.AddListener(PreviousMode);
        rightArrowButton.onClick.AddListener(NextMode);


        if (PlayerPrefs.HasKey("ResModeIndex"))
        {
            int savedIndex = PlayerPrefs.GetInt("ResModeIndex");
            if (savedIndex < screenModeDropdown.options.Count)
            {
                screenModeDropdown.value = savedIndex;
            }
        }
    }


    void Update()
    {
        // Навигация клавишами (←→/AD)
        //if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A)) 
        //{
        //    PreviousMode();
        //}
        //else if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D)) 
        //{
        //    NextMode();
        //}
    }


    // Устанавливаем значение Dropdown в зависимости от текущего режима
    void SetDropdownFromCurrentMode()
    {
        switch (Screen.fullScreenMode)
        {
            case FullScreenMode.ExclusiveFullScreen: 
                screenModeDropdown.value = 0;
                break;
            case FullScreenMode.FullScreenWindow: 
                screenModeDropdown.value = 1;
                break;
            case FullScreenMode.Windowed: 
                screenModeDropdown.value = 2;
                break;
        }
        screenModeDropdown.RefreshShownValue();
    }


    // Обработчик Dropdown
    public void OnScreenModeChanged(int modeIndex)
    {
        switch (modeIndex)
        {
            case 0: 
                Screen.fullScreenMode = FullScreenMode.ExclusiveFullScreen;
                Debug.Log("Установлен полноэкранный режим");
                break;
                
            case 1: 
                Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
                Debug.Log("Установлен полноэкранный режим без рамки");
                break;
                
            case 2: 
                Screen.fullScreenMode = FullScreenMode.Windowed;
                Debug.Log("Установлен оконный режим");
                break;
        }
    }
    
    
    // Обработчики режимов
    public void PreviousMode()
    {   
        // Получение текущего значения & уменьшение на 1
        int currentValue = screenModeDropdown.value;
        int newValue = currentValue - 1;
        if (newValue < 0)
        {
            newValue = screenModeDropdown.options.Count - 1;
        }
        
        // Установка нового значения 
        screenModeDropdown.value = newValue;
    }
    
    public void NextMode()
    {   
        // Получение текущего значения & увеличение на 1 (по кругу)
        int currentValue = screenModeDropdown.value;
        int newValue = (currentValue + 1) % screenModeDropdown.options.Count;
        
        // Установка нового значения 
        screenModeDropdown.value = newValue;
    }

    public void SetScreenMode()
    {
        int index = screenModeDropdown.value;
        PlayerPrefs.SetInt("ResModeIndex", index);
    }
}