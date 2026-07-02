using UnityEngine;
using UnityEngine.EventSystems;

public class UXAudioManager : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
{   
    /* Hitbox:
    (дописать описание)
    Потом может эволюционировать в ButtonMouseNavigation потенциально
    */

    [Header("Настройки звука:")]
    [Tooltip("Звук при наведении")]
    public AudioClip hoverAudio;
    [Tooltip("Звук при нажатии")]
    public AudioClip clickAudio;
    private AudioSource audioSource;



    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }


    public void OnPointerEnter(PointerEventData eventData)
    {
        if (audioSource != null) audioSource.PlayOneShot(hoverAudio);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (audioSource != null) audioSource.PlayOneShot(clickAudio);
    }
}
