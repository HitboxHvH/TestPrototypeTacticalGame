using UnityEngine;

public class PlayerGrenadeSystem : MonoBehaviour
{
    /* Hitbox:
    Система поведения гранаты игрока.
    Отвечает за:
    - Полёт гранаты к целевой точке через Rigidbody2D
    - Остановку гранаты при достижении цели
    - Таймер взрыва и нанесение урона в радиусе
    Планируется: эффект взрыва, передача урона в EnemyHealthSystem,
    визуализация радиуса взрыва в рантайме
    To do: Потом сделать базовый класс гранаты и просто унаследовать его для других типов гранат
    */

    [Header("Настройки гранаты:")]
    [Tooltip("Скорость полета гранаты")]
    public float flyingSpeed = 5f;
    [Tooltip("Задержка до взрыва")]
    public float explosionDelay = 3f;
    private float smallExplosionRadius = 1.5f; //3
    private float largeExplosionDamage = 100f;
    private float mediumExplosionRadius = 0f; //Test Потом значения подобрать (А также можно будет ренейм сделать в упор на опасность зоны чтобы не путать)
    private float mediumExplosionDamage = 0f; //Test Потом значения подобрать
    private float largeExplosionRadius = 0f; //Test Потом значения подобрать
    private float smallExplosionDamage = 0f; //Test Потом значения подобрать
    private bool isFlying = false; //можно ренеймнуть
    private Vector2 targetPosition;
    private Rigidbody2D rb2D;


    [Header("Настройки отображения")]
    [Tooltip("Префаб эффекта взрыва")]
    public GameObject explosionEffectPrefab;


    [Header("Настройки звука:")]
    [Tooltip("Звук взрыва")]
    public AudioClip explosionAudio;
    private AudioSource audioSource;



    void Start() //To do: Добавить нулл гарды потом а после как билды более стабильными будут от них можно будет отказаться
    {   
        // To do: Потом полностью переписать скрипт
        rb2D = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
    }


    public void Initialize(Vector2 target, Collider2D ownerCollider)
    {
        rb2D = GetComponent<Rigidbody2D>();

        Collider2D grenadeCollider = GetComponent<Collider2D>();
        if (grenadeCollider != null && ownerCollider != null)
        {
            Physics2D.IgnoreCollision(grenadeCollider, ownerCollider);
        }

        targetPosition = target;
        isFlying = true;

        Vector2 direction = (targetPosition - (Vector2)transform.position).normalized;
        rb2D.linearVelocity = direction * flyingSpeed;

        Invoke("Explode", explosionDelay);
        Debug.Log($"GrenadeSystem: Граната {name} запущена к {targetPosition}.");
    }


    void Update()
    {
        if (!isFlying) return;

        if (Vector2.Distance(transform.position, targetPosition) < 0.2f)
        {
            rb2D.linearVelocity = Vector2.zero;
            isFlying = false;
        }
    }


    void Explode()
    {   
        isFlying = false;

        // Отключаем визуал (спрайт)
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null) spriteRenderer.enabled = false;

        // Отключаем коллайдер
        Collider2D collider = GetComponent<Collider2D>();
        if (collider != null) collider.enabled = false;

        if (explosionEffectPrefab != null)
        {
            GameObject effect = Instantiate(explosionEffectPrefab, transform.position, Quaternion.identity);
            Destroy(effect, 0.3f); // уничтожить через 0.3 секунды
        }


        if (explosionAudio != null && audioSource != null)
        {
            audioSource.PlayOneShot(explosionAudio);
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, smallExplosionRadius);
        LayerMask wallMask = LayerMask.GetMask("Wall");
    
        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("Enemy"))
            {
                Vector2 directionToEnemy = hit.transform.position - transform.position;
                float distanceToEnemy = directionToEnemy.magnitude;
            
                RaycastHit2D wallCheck = Physics2D.Raycast(
                    transform.position, 
                    directionToEnemy.normalized, 
                    distanceToEnemy, 
                    wallMask
                );
            
                if (wallCheck.collider == null)
                {
                    hit.GetComponent<EnemyHealthSystem>()?.DamageUpdate(largeExplosionDamage, transform.position);
                    Debug.Log($"GrenadeSystem: Противник {hit.name} получил {largeExplosionDamage} урона от взрыва.");
                }
                else
                {
                    Debug.Log($"GrenadeSystem: Противник {hit.name} за стеной, урон не нанесён.");
                }
            }
        }

        Debug.Log($"GrenadeSystem: Граната {name} взорвалась. Радиус: {smallExplosionRadius}.");
        Destroy(gameObject, explosionAudio != null ? explosionAudio.length : 0f);
    }


    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, smallExplosionRadius);
    }
}
