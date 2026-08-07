using UnityEngine;

public class EnemyHealthSystem : MonoBehaviour
{
    /* Hitbox:
    Система здоровья противника:
    (пока предположительно механика кровотечений)
    (пока предположительно механика бинтов обезбола и прочих)
    */    

    private float maxHealth = 100f;
    private float currentHealth;
    public float health => currentHealth;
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
        currentHealth = maxHealth;
        MissionManager.enemies.Add(this.gameObject); //Test new code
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

        enemyController.GoToIdle(); //Test new code

        if (enemyVisionSystem != null && enemyVisionSystem.target == null)
        {
            Vector2 directionToAttacker = attackerPosition - (Vector2)transform.position;
            transform.up = -directionToAttacker;
            Debug.Log($"EnemyHealthSystem: Противник {name} развернулся к атакующему бойцу.");
        }
        
        //To do: Пока временное решение проблемы BAL5 (#41)
        currentHealth -= enterDamage;
        audioSource.PlayOneShot(damageAudio);
        //To do: Позже добавить эффект крови при попадании

        //Test new unstable code
        if (currentHealth <= 33)
        {
            enemyController.GoToCover();
        }

        if (currentHealth <= 0)
        {
            DeathUpdate();
            return;
        }

        Debug.Log($"EnemyHealthSystem: Противнику: {name} нанесен: -{enterDamage}% здоровья. Текущий уровень здоровья: {currentHealth}%.");
    }

    void DeathUpdate() // Потом можно будет добавить метод нокдауна типо не умер но и не живой // To do: Потом обьеденить 2 аниматора в 1 для более понятного управления анимациями
    {
        isDead = true;
        currentHealth = 0;
        MissionManager.enemies.Remove(this.gameObject);//Test new code
        GetComponent<Collider2D>().enabled = false;
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        enemyWeaponSystem.StopAllCoroutines();
        enemyWeaponSystem.enabled = false;
        enemyVisionSystem.enabled = false;
        enemyController.enabled = false;
        GetComponent<SpriteRenderer>().sortingOrder = 1;
        audioSource.PlayOneShot(deathAudio);
        foreach (Transform child in transform) child.gameObject.SetActive(false);
        animator.SetBool("IsDead", true);
        Debug.Log($"EnemyHealthSystem: Противник: {name} погиб. Скрипты {enemyWeaponSystem},{enemyVisionSystem},{enemyController} отключены."); 
    }
}
