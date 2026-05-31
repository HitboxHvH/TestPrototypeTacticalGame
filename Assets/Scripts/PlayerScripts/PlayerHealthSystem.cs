using UnityEngine;

public class PlayerHealthSystem : MonoBehaviour
{
    /* Hitbox:
    Система здоровья игрока для управления HP, 
    получение урона, лечение,
    визуальная/звуковая обратная связь, а также события смерти
    */

    [Header("Настройки здоровья:")]
    [Tooltip("Текущий уровень здоровья")]
    public float currentHealth = 100; 
    private float maxHealth = 100; 
    private bool isDead = false;
    //private PlayerArmorSystem playerArmorSystem; // Потом добавить 

    //[Header("Настройки отображения:")]
    // Добавить анимацию смерти игрока
    private SpriteRenderer spriteRenderer;
    private PlayerWeaponSystem playerWeaponSystem;
    private PlayerController playerController;


    [Header("Настройки звука:")]
    [Tooltip("Звук потери HP")]
    public AudioClip damageAudio; // Лучше потом damageSound/lossHealthSound
    [Tooltip("Звук смерти")]
    public AudioClip deathAudio; // Лучше потом deathSound
    private AudioSource audioSource;



    void Start()
    {   
        spriteRenderer = GetComponent<SpriteRenderer>();
        playerWeaponSystem = GetComponent<PlayerWeaponSystem>();
        playerController = GetComponent<PlayerController>();
        audioSource = GetComponent<AudioSource>();
    }


    void Update()
    {
        if (currentHealth > maxHealth) 
        {   
            currentHealth = maxHealth; 
        }
    }

    public void DamageUpdate(float enterDamage) // To do: также нужно добавить эффект крови при попадании в игрока/протвника
    {
        if (isDead == true) return;

        if (currentHealth > 0 && enterDamage < currentHealth)
        {
            currentHealth -= enterDamage;
            //audioSource.PlayOneShot(damageAudio);
            Debug.Log($"PlayerHealthSystem: Игроку: {name} нанесен: -{enterDamage}% здоровья. Текущий уровень здоровья: {currentHealth}%.");
        }
        else 
        {
            DeathUpdate();
        }
    }

    void DeathUpdate()
    {
        isDead = true;
        currentHealth = 0;
        //audioSource.PlayOneShot(deathAudio);

        //spriteRenderer.enabled = false; // Нужно сделать замену спрайта на спрайт умершего игрока
        GetComponent<Collider2D>().enabled = false;
        
        playerWeaponSystem.enabled = false;
        playerController.enabled = false;
        Debug.Log($"PlayerHealthSystem: "); // Доделать лог
    }
}
