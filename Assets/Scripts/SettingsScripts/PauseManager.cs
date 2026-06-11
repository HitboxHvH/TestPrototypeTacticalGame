using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

using UnityEngine.SceneManagement; // Временно потом убрать надо

public class PauseManager : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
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
    private bool isPaused = false;


    [Header("Настройки звука:")]
    [Tooltip("Звук при наведении")]
    public AudioClip hoverAudio;
    [Tooltip("Звук при нажатии")]
    public AudioClip clickAudio;
    private AudioSource audioSource;



    void Start()
    {   
        image = GetComponent<Image>();
        audioSource = GetComponent<AudioSource>();
        PauseOn();
    }


    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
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
    }

    public void PauseOff()
    {   
        if (isPaused == true)
        {
            isPaused = false;
            Time.timeScale = 1f;
            image.sprite = unpausedSprite;
            Debug.Log($"PauseManager: Игра продолжается.  TimeScale: {Time.timeScale}. Image Sprite: {image.sprite}.");
        }
    }


    //To do: потом отдельный скрипт для звука UI клавиш сделать
    public void OnPointerEnter(PointerEventData eventData)
    {   
        audioSource.PlayOneShot(hoverAudio);
    }

    public void OnPointerClick(PointerEventData eventData)
    {   
        audioSource.PlayOneShot(clickAudio);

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
