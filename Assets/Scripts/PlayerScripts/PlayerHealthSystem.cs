using UnityEngine;

public class PlayerHealthSystem : MonoBehaviour
{
    /* Hitbox:
    Система здоровья игрока для управления HP, 
    получение урона, лечение,
    визуальная/звуковая обратная связь, а также события смерти
    */

    [Header("Настройки HP:")]
    [Tooltip("Текущее кол-во HP")]
    public int currentHealth = 100; //To do: Если появится механика кровотечений то можно будет сделать float
    [Tooltip("Максимальное кол-во HP")]
    public int maxHealth = 100; //To do: Если появится механика кровотечений то можно будет сделать float (А также можно будет сделать private если хп не планируется увеличивать)
    private bool isDead = false;
    //private PlayerArmorSystem playerArmorSystem; // Потом добавить 


    [Header("Настройки звука:")]
    [Tooltip("Звук потери HP")]
    public AudioClip damageAudio;
    [Tooltip("Звук смерти")]
    public AudioClip deathAudio;
    private AudioSource audioSource;



    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }


    void Update()
    {
        HealthUpdate();
    }

    void HealthUpdate()
    {
        if (currentHealth > maxHealth) 
        {   
            currentHealth = maxHealth; 
        }
    }

    void DamageUpdate()
    {
        // Сделать систему урона 
        // To do: также нужно добавить эффект крови при попадании в игрока/протвника
    }
}
