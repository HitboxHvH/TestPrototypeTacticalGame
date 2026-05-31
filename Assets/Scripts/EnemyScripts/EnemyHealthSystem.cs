using NUnit.Framework;
using UnityEngine;

public class EnemyHealthSystem : MonoBehaviour
{
    /* Hitbox:
    Система здоровья противника:
    (пока предположительно механика кровотечений)
    (пока предположительно механика бинтов обезбола и прочих)
    */    

    [Header("Настройки здоровья:")]
    [Tooltip("Текущий уровень здоровья противника")]
    public float currentHealth = 100f; 
    private float maxHealth = 100f;
    private bool isDead = false;


    //[Header("Настройки отображения:")]
    // Добавить анимацию смерти противника
    private SpriteRenderer spriteRenderer;

    [Header("Настройки звука:")]
    [Tooltip("Звук потери здоровья")]
    public AudioClip damageAudio; // Лучше потом damageSound/lossHealthSound
    [Tooltip("Звук смерти")]
    public AudioClip deathAudio; // Лучше потом deathSound
    private AudioSource audioSource;



    void Start()
    {   
        spriteRenderer = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
    }


    void Update()
    {
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
    }

    public void DamageUpdate(float enterDamage)
    {
        if (isDead == true) return;

        if (currentHealth > 0)
        {
            currentHealth -= enterDamage;
            //audioSource.PlayOneShot(damageAudio);
            Debug.Log($"EnemyHealthSystem: -{enterDamage}% здоровья. Текущий уровень здоровья: {currentHealth}%.");
        }
        else // Проблема с регистрацией урона надо либо в отдельный if отложить либо что то еще поменять
        {
            DeathUpdate();
        }
    }

    void DeathUpdate() // Потом можно будет добавить метод нокдауна типо не умер но и не живой
    {
        isDead = true;
        currentHealth = 0;
        //audioSource.PlayOneShot(deathAudio);

        GetComponent<Collider2D>().enabled = false;
        spriteRenderer.enabled = false; // TEst

        Debug.Log($"EnemyHealthSystem: Противник {name} умер."); // Доделать лог
    }
}
