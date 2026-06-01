using UnityEngine;

public class PlayerHealthSystem : MonoBehaviour
{
    /* Hitbox:
    Система здоровья игрока:
    (пока предположительно механика кровотечений)
    (пока предположительно механика бинтов обезбола и прочих)
    */ 

    [Header("Настройки здоровья:")]
    [Tooltip("Текущий уровень здоровья")]
    public float currentHealth = 100; 
    private float maxHealth = 100; 
    private bool isDead = false;
    //private PlayerArmorSystem playerArmorSystem; // Потом добавить 


    private Animator animator;
    private SpriteRenderer legsSpriteRenderer; 
    private PlayerWeaponSystem playerWeaponSystem;
    private PlayerController playerController;


    [Header("Настройки звука:")]
    [Tooltip("Звук потери HP")]
    public AudioClip damageAudio; 
    [Tooltip("Звук смерти")]
    public AudioClip deathAudio; 
    private AudioSource audioSource;



    void Start()
    {   
        animator = GetComponent<Animator>();
        legsSpriteRenderer = transform.Find("Legs").GetComponent<SpriteRenderer>();
        playerWeaponSystem = GetComponent<PlayerWeaponSystem>();
        playerController = GetComponent<PlayerController>();
        audioSource = GetComponent<AudioSource>();
    }


    void Update()
    {   
        // Как будто это можно добавить в DamageUpdate чтобы лишний раз не грузить операциями
        if (currentHealth > maxHealth) 
        {   
            currentHealth = maxHealth;
        }
    }

    public void DamageUpdate(float enterDamage) 
    {
        if (isDead == true) return;

        if (currentHealth > 0 && enterDamage < currentHealth)
        {
            currentHealth -= enterDamage;
            //audioSource.PlayOneShot(damageAudio);
            //To do: Позже добавить эффект крови при попадании
            Debug.Log($"PlayerHealthSystem: Игроку: {name} нанесен: -{enterDamage}% здоровья. Текущий уровень здоровья: {currentHealth}%.");
        }
        else 
        {
            DeathUpdate();
        }
    }

    void DeathUpdate() // Потом можно будет добавить метод нокдауна типо не умер но и не живой // To do: Потом обьеденить 2 аниматора в 1 для более понятного управления анимациями
    {
        isDead = true;
        currentHealth = 0;
        //audioSource.PlayOneShot(deathAudio);

        legsSpriteRenderer.enabled = false;
        animator.SetBool("IsDead", true);
        GetComponent<Collider2D>().enabled = false;
        
        playerWeaponSystem.enabled = false;
        playerController.enabled = false;
        Debug.Log($"PlayerHealthSystem: Игрок: {name} погиб. Скрипты {playerWeaponSystem},{playerController} отключены.");
    }


    void OnCollisionEnter2D(Collision2D collision) // Тест для проверки (потом убрать)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            DamageUpdate(100f);
        }
    }
}
