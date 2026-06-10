using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PauseManager : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
{
    /* Hitbox:
    Менеджер паузы игры
    Управление паузой через клавишу space или же через UI кнопку
    а также звук при наведении и нажатии
    */

    [Header("Настройки визуала:")]
    [Tooltip("Дефолтный спрайт")]
    public Sprite defaultSprite;
    [Tooltip("Спрайт при нажатии")]
    public Sprite onClickSprite;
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
    }


    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            TogglePause(); 
        }
    }


    public void TogglePause()
    {
        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0f : 1f;

        if (image.sprite == defaultSprite)
        {
            image.sprite = onClickSprite;
        }
        else
        {
            image.sprite = defaultSprite;
        }

        Debug.Log($"PauseManager: Игра {(isPaused ? "на паузе" : "продолжается")}.");
    }


    public void OnPointerEnter(PointerEventData eventData)
    {   
        audioSource.PlayOneShot(hoverAudio);
    }
    public void OnPointerClick(PointerEventData eventData)
    {   
        audioSource.PlayOneShot(clickAudio);
        TogglePause();
    }
}
