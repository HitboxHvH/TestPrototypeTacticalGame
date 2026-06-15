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
    public float currentHealth = 100; //To do: в теор можно сделать приватной так как нету смысла вручную выставлять все
    //private float maxHealth = 100; // To do: Когда добавится метод лечения использовать эту переменную как ограничитель
    private bool isDead = false;
    //private PlayerArmorSystem playerArmorSystem; // Потом добавить 


    private Animator animator;
    private Transform playerLegs;
    private PlayerWeaponSystem playerWeaponSystem;
    private PlayerVisionSystem playerVisionSystem;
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
        playerLegs = transform.Find("Legs");
        playerWeaponSystem = GetComponent<PlayerWeaponSystem>();
        playerVisionSystem = GetComponent<PlayerVisionSystem>();
        playerController = GetComponent<PlayerController>();
        audioSource = GetComponent<AudioSource>();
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
        // To do: Доработать все
        isDead = true;
        currentHealth = 0;
        audioSource.PlayOneShot(deathAudio);

        // To do: Нужно просто отключать все дочерние обьекты и их компоненты
        //playerLegs.gameObject.SetActive(false); 
        playerController.ClearPathPoints();
        animator.SetBool("IsDead", true);
        GetComponent<Collider2D>().enabled = false;
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        
        playerWeaponSystem.enabled = false;
        playerVisionSystem.enabled = false;
        playerController.enabled = false;
        foreach (Transform child in transform) child.gameObject.SetActive(false); // Test (рабочий вариант)
        Debug.Log($"PlayerHealthSystem: Боец {name} погиб. Скрипты {playerWeaponSystem},{playerController},{playerVisionSystem} отключены.");
    }
}
