using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine;

using UnityEngine.SceneManagement; // Временно потом убрать надо

public class PauseManager : MonoBehaviour
{
    /* Hitbox:
    Менеджер паузы игры
    Управление паузой через клавишу space или же через UI кнопку
    а также звук при наведении и нажатии
    */

    [Header("Настройки визуала:")]
    [Tooltip("Спрайт без паузы")]
    public Sprite unpausedSprite;
    [Tooltip("Спрайт при паузе")]
    public Sprite pausedSprite;
    private Image image;
    private static bool isPaused = false; // была не статик сейчас статик
    public static bool paused => isPaused;//To do: Можно сделать глобальной статик
    private UXManager uxManager;



    void Start()
    {   
        image = GetComponent<Image>();
        uxManager = FindFirstObjectByType<UXManager>();
        PauseOn();
    }


    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            TogglePause();
        }

        // ####################################################################################
        if (Keyboard.current.rKey.wasPressedThisFrame) // Потом убрать или вынести в отдельный скрипт (можно еще обратно вернуться GameStatusManager)
        {
            RestartGame();
        }
        // #####################################################################################
    }

    // ########################################################################
    private void RestartGame() // Потом удалить метод
    {
        Debug.Log("PauseManager: Перезапуск игры...");
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    // ########################################################################


    public void PauseOn()
    {   
        if (isPaused == false)
        {
            isPaused = true;
            Time.timeScale = 0f;
            image.sprite = pausedSprite;
            Debug.Log($"PauseManager: Игра стоит на паузе. TimeScale: {Time.timeScale}. Image Sprite: {image.sprite}.");
        }
        else
        {
            Debug.Log($"PauseManager: Игра уже стоит на паузе, повторное влючение паузы невозможно.");
        }
    }

    public void PauseOff()
    {   
        if (isPaused == true)
        {
            isPaused = false;
            Time.timeScale = 1f;
            if (UXManager.uxOpen == true) UXManager.CloseAllUX();
            image.sprite = unpausedSprite;
            Debug.Log($"PauseManager: Игра продолжается. TimeScale: {Time.timeScale}. Image Sprite: {image.sprite}.");
        }
        else
        {
            Debug.Log($"PauseManager: Игра уже продолжается, повторное отключение паузы невозможно.");
        }
    }

    public void TogglePause()
    {
        if (isPaused == true) 
        {
            PauseOff();
        }
        else 
        {
            PauseOn();
        }
    }
}
