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
    public float currentHealth = 100f; //To do: в теор можно сделать приватной так как нету смысла вручную выставлять все
    //private float maxHealth = 100f; // To do: Когда добавится метод лечения использовать эту переменную как ограничитель
    private bool isDead = false;
    public bool dead => isDead;


    private Animator animator;
    private EnemyWeaponSystem enemyWeaponSystem;
    private EnemyVisionSystem enemyVisionSystem;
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
        enemyWeaponSystem = GetComponent<EnemyWeaponSystem>();
        enemyVisionSystem = GetComponent<EnemyVisionSystem>();
        enemyController = GetComponent<EnemyController>();
        audioSource = GetComponent<AudioSource>();
    }


    public void HealUpdate() //To do: Потом можно чуть переименовать
    {
        //To do: Потом логику лечения расписать
    }

    public void DamageUpdate(float enterDamage, Vector2 attackerPosition)
    {
        if (isDead == true) return;

        if (enemyVisionSystem.nearestTarget == null)
        {
            Vector2 directionToAttacker = attackerPosition - (Vector2)transform.position;
            transform.up = -directionToAttacker;
            Debug.Log($"EnemyHealthSystem: Противник {name} развернулся к атакующему бойцу.");
        }

        if (currentHealth > 0 && enterDamage < currentHealth)
        {
            currentHealth -= enterDamage;
            audioSource.PlayOneShot(damageAudio);
            //To do: Позже добавить эффект крови при попадании
            Debug.Log($"EnemyHealthSystem: Противнику: {name} нанесен: -{enterDamage}% здоровья. Текущий уровень здоровья: {currentHealth}%.");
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
        enemyWeaponSystem.StopAllCoroutines();
        enemyWeaponSystem.enabled = false;
        enemyVisionSystem.enabled = false;
        enemyController.enabled = false;
        audioSource.PlayOneShot(deathAudio);
        foreach (Transform child in transform) child.gameObject.SetActive(false);
        animator.SetBool("IsDead", true);
        Debug.Log($"EnemyHealthSystem: Противник: {name} погиб. Скрипты {enemyWeaponSystem},{enemyVisionSystem},{enemyController} отключены."); 
    }
}
