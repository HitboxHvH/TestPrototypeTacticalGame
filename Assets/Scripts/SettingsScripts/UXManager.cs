using UnityEngine.EventSystems;
using UnityEngine;

public class UXManager : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
{       
    /* Hitbox:
    Менеджер управляющий UX панелью игрока
    */

    [Header("Настройки:")]
    [Tooltip("Трансформ игрока")]
    public Transform playerTransform;
    private PlayerController playerController;
    private PauseManager pauseManager;

    [Header("Настройки звука:")]
    [Tooltip("Звук при наведении")]
    public AudioClip hoverAudio;
    [Tooltip("Звук при нажатии")]
    public AudioClip clickAudio;
    private AudioSource audioSource;



    void Start()
    {       
        playerController = playerTransform.GetComponent<PlayerController>();
        pauseManager = FindFirstObjectByType<PauseManager>();
        audioSource = GetComponent<AudioSource>();
    }


    void Update()
    {
        transform.position = new Vector3(playerTransform.position.x, playerTransform.position.y, transform.position.z);

        // Через проверку луча делать мб?
    }


    //To do: потом отдельный скрипт для звука UI клавиш сделать
    public void OnPointerEnter(PointerEventData eventData)
    {   
        audioSource.PlayOneShot(hoverAudio);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        audioSource.PlayOneShot(clickAudio);
        PlayerController.isUXOpen = false;
        pauseManager.PauseOff();
        gameObject.SetActive(false);
        Debug.Log("Просто тестовый лог который показывает закртие панели.");
    }
}
