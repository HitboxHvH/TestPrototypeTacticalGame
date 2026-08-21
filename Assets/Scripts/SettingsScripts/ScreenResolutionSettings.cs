using UnityEngine;
using System.Linq;
using System;
using TMPro;

public class ScreenResolutionSettings : MonoBehaviour
{
    /* Hitbox:
    Система управления разрешением экрана игры
    настройка и применение доступных разрешений монитора
    */

    [Header("Настройки")]
    [Tooltip("Выпадающий Dropdown со списком разрешений")] //Rename
    [SerializeField] private TMP_Dropdown resolutionDropdown; //To do: Добавить автопоиск в старт
    private Resolution[] screenResolutions;



    void Start()
    {
        Resolution[] resolution = Screen.resolutions;
        screenResolutions = resolution.Distinct().ToArray();

        Array.Reverse(screenResolutions);
        string[] strRes = new string[screenResolutions.Length];
        for (int i = 0; i < screenResolutions.Length; i++)
        {
            strRes[i] = screenResolutions[i].width.ToString() + "x" + screenResolutions[i].height.ToString();
        }
        strRes = strRes.Distinct().ToArray();

        resolutionDropdown.ClearOptions(); 
        resolutionDropdown.AddOptions(strRes.ToList());

        // Загрузка сохраненного разрешения
        if (PlayerPrefs.HasKey("ResIndex"))
        {
            int savedIndex = PlayerPrefs.GetInt("ResIndex");
            if (savedIndex < resolutionDropdown.options.Count)
            {
                resolutionDropdown.value = savedIndex;
            }
        }
    }


    public void SetRes()
    { 
        int index = resolutionDropdown.value;
        
        PlayerPrefs.SetInt("ResIndex", index); // Сохранение индекса выбранного разрешения
        Screen.SetResolution(screenResolutions[resolutionDropdown.value].width, screenResolutions[resolutionDropdown.value].height, Screen.fullScreen);
    }
}