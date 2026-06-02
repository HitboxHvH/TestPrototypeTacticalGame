using UnityEngine;

public class EnemyHealthSystem : MonoBehaviour
{
    /* Hitbox:
    Система здоровья противника:
    (пока предположительно механика кровотечений)
    (пока предположительно механика бинтов обезбола и прочих)
    */    

    [Header("Настройки здоровья:")]
    [Tooltip("Текущий уровень здоровья")]
    public float currentHealth = 100f; 
    private float maxHealth = 100f;
    private bool isDead = false;


    private Animator animator;
    private SpriteRenderer legsSpriteRenderer;
    private EnemyWeaponSystem enemyWeaponSystem;
    private EnemyController enemyController;


    [Header("Настройки звука:")]
    [Tooltip("Звук потери здоровья")]
    public AudioClip damageAudio;
    [Tooltip("Звук смерти")]
    public AudioClip deathAudio;
    private AudioSource audioSource;



    void Start()
    {   
        animator = GetComponent<Animator>();
        legsSpriteRenderer = transform.Find("Legs").GetComponent<SpriteRenderer>();
        enemyWeaponSystem = GetComponent<EnemyWeaponSystem>();
        enemyController = GetComponent<EnemyController>();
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

        if (currentHealth > 0 && enterDamage < currentHealth)
        {
            currentHealth -= enterDamage;
            audioSource.PlayOneShot(damageAudio);
            //To do: Позже добавить эффект крови при попадании
            Debug.Log($"PlayerHealthSystem: Противнику: {name} нанесен: -{enterDamage}% здоровья. Текущий уровень здоровья: {currentHealth}%.");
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
        audioSource.PlayOneShot(deathAudio);

        legsSpriteRenderer.enabled = false;
        animator.SetBool("IsDead", true);
        GetComponent<Collider2D>().enabled = false;

        enemyWeaponSystem.enabled = false;
        enemyController.enabled = false;
        Debug.Log($"EnemyHealthSystem: Противник: {name} погиб. Скрипты {enemyWeaponSystem}(здесь скрипты дописать) отключены."); 
    }
}
