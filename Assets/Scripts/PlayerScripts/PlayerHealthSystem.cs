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

    [Header("Настройки здоровья:")]
    [Tooltip("Текущий уровень здоровья")]
    public float currentHealth = 100f; //To do: в теор можно сделать приватной так как нету смысла вручную выставлять все
    private float maxHealth = 100;
    private bool isDead = false;
    public bool dead => isDead;


    private Animator animator;
    private LineRenderer bodyLineRenderer; //To do: пока временно потом не много изменю
    private PlayerWeaponSystem playerWeaponSystem;
    private PlayerVisionSystem playerVisionSystem;
    private PlayerMovementController playerMovementController;


    [Header("Настройки звука:")]
    [Tooltip("Звук потери HP")]
    public AudioClip damageAudio; 
    [Tooltip("Звук смерти")]
    public AudioClip deathAudio; 
    private AudioSource audioSource;



    void Start()
    {   
        animator = GetComponent<Animator>();
        bodyLineRenderer = GetComponent<LineRenderer>(); //Пока временно так потом надо будет очищать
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

        if (playerVisionSystem.nearestTarget == null)
        {
            Vector2 directionToAttacker = attackerPosition - (Vector2)transform.position;
            transform.up = -directionToAttacker;
            Debug.Log($"PlayerHealthSystem: Боец {name} развернулся к атакующему противнику.");
        }

        if (currentHealth > 0 && enterDamage < currentHealth)
        {
            currentHealth -= enterDamage;
            audioSource.PlayOneShot(damageAudio);
            //To do: Позже добавить эффект крови при попадании
            Debug.Log($"PlayerHealthSystem: Боец {name} нанесен: -{enterDamage}% здоровья. Текущий уровень здоровья: {currentHealth}%.");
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
        GetComponent<Collider2D>().enabled = false;
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        playerMovementController.ClearPathPoints();
        playerWeaponSystem.StopAllCoroutines();
        playerWeaponSystem.enabled = false;
        playerVisionSystem.enabled = false;
        playerMovementController.enabled = false;
        bodyLineRenderer.enabled = false; //To do Пока просто компонент отрубаем но в будующем надо будет именно очищать
        audioSource.PlayOneShot(deathAudio);
        foreach (Transform child in transform) child.gameObject.SetActive(false);
        animator.SetBool("IsDead", true);
        Debug.Log($"PlayerHealthSystem: Боец {name} погиб. Скрипты {playerWeaponSystem},{playerVisionSystem},{playerMovementController} отключены.");
    }
}
