using UnityEngine;

public class PlayerHealthSystem : MonoBehaviour
{
    /* Hitbox:
    Система здоровья игрока включает в себя:
    Получение урона с реакцией на атаку в спину — если боец не видит цель
    в поле зрения, он разворачивается в сторону атакующего
    Обработку смерти бойца: отключение дочерних объектов, скриптов,
    физики и коллайдера, проигрывание анимации и звука смерти
    Заготовку для будущей системы лечения
    (планируется механика кровотечений и использования бинтов)
    */

    private float maxHealth = 100f;
    private float currentHealth;
    public float health => currentHealth; //property в конец ставить
    private bool isDead;
    public bool dead => isDead;


    private Animator animator;
    private LineRenderer bodyLineRenderer; //To do: пока временно потом не много изменю
    private PlayerWeaponSystem playerWeaponSystem;
    private PlayerVisionSystem playerVisionSystem;
    private PlayerMovementController playerMovementController;


    [Header("Настройки звука:")]
    [Tooltip("Звук получения урона")]
    [SerializeField] private AudioClip damageAudio; 
    [Tooltip("Звук смерти")]
    [SerializeField] private AudioClip deathAudio; 
    private AudioSource audioSource;



    void Start()
    {
        currentHealth = maxHealth;
        MissionManager.players.Add(this.gameObject);
        animator = GetComponent<Animator>();
        bodyLineRenderer = GetComponent<LineRenderer>();
        playerWeaponSystem = GetComponent<PlayerWeaponSystem>();
        playerVisionSystem = GetComponent<PlayerVisionSystem>();
        playerMovementController = GetComponent<PlayerMovementController>();
        audioSource = GetComponent<AudioSource>();
    }

    public void HealUpdate() //To do: Потом можно чуть переименовать
    {
        //To do: Потом логику лечения расписать
    }

    public void DamageUpdate(float enterDamage, Vector2 attackerPosition) 
    {
        if (isDead == true) return;

        if (playerVisionSystem != null && playerVisionSystem.target == null)
        {
            Vector2 directionToAttacker = attackerPosition - (Vector2)transform.position;
            transform.up = -directionToAttacker;
            Debug.Log($"PlayerHealthSystem: Боец {name} развернулся к атакующему противнику.");
        }

        //To do: Пока временное решение проблемы BAL5 (#41)
        currentHealth -= enterDamage;
        audioSource.PlayOneShot(damageAudio);
        //To do: Позже добавить эффект крови при попадании

        if (currentHealth <= 0)
        {
            DeathUpdate();
            return;
        }
        
        Debug.Log($"PlayerHealthSystem: Боец {name} нанесен: -{enterDamage}% здоровья. Текущий уровень здоровья: {currentHealth}%.");
    }

    void DeathUpdate() // Потом можно будет добавить метод нокдауна типо не умер но и не живой // To do: Потом обьеденить 2 аниматора в 1 для более понятного управления анимациями
    {   
        isDead = true;
        currentHealth = 0;
        MissionManager.players.Remove(this.gameObject);
        GetComponent<Collider2D>().enabled = false;
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        playerMovementController.ClearPathPoints();
        playerWeaponSystem.StopAllCoroutines();
        playerWeaponSystem.enabled = false;
        playerVisionSystem.enabled = false;
        playerMovementController.enabled = false;
        GetComponent<SpriteRenderer>().sortingOrder = 1;
        GetComponent<PlayerGrenadePlanning>().ClearGrenadePlanning(); //Test new code
        bodyLineRenderer.enabled = false; //To do Пока просто компонент отрубаем но в будующем надо будет именно очищать(Old stable code)
        audioSource.PlayOneShot(deathAudio);
        foreach (Transform child in transform) child.gameObject.SetActive(false);
        animator.SetBool("IsDead", true);
        Debug.Log($"PlayerHealthSystem: Боец {name} погиб. Текущий уровень здоровья: {currentHealth}%. Скрипты {playerWeaponSystem},{playerVisionSystem},{playerMovementController} отключены.");
    }
}
