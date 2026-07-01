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
    */

    [Header("Настройки гранаты:")]
    [Tooltip("Радиус взрыва")]
    public float explosionRadius = 3f;
    [Tooltip("Урон от взрыва")]
    public float explosionDamage = 100f;
    [Tooltip("Скорость полета гранаты")]
    public float grenadeSpeed = 5f;
    [Tooltip("Таймер до взрыва")]
    public float fuseTime = 3f;

    [Header("Настройки звука:")]
    [Tooltip("Звук взрыва")]
    public AudioClip explosionAudio;
    private AudioSource audioSource;

    //[Tooltip("Префаб эффекта взрыва")]
    //public GameObject explosionEffectPrefab;

    private Vector2 targetPosition;
    private bool isFlying = false;
    private Rigidbody2D rb2D;


    void Start()
    {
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
        rb2D.linearVelocity = direction * grenadeSpeed;

        Invoke("Explode", fuseTime);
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
        //To do: Сделать потом гранату по маске Wall/Obstacle (пока временно кривое решение)
        isFlying = false;

        if (explosionAudio != null && audioSource != null)
        {
            audioSource.PlayOneShot(explosionAudio);
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, explosionRadius);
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
                    hit.GetComponent<EnemyHealthSystem>()?.DamageUpdate(explosionDamage, transform.position);
                    Debug.Log($"GrenadeSystem: Противник {hit.name} получил {explosionDamage} урона от взрыва.");
                }
                else
                {
                    Debug.Log($"GrenadeSystem: Противник {hit.name} за стеной, урон не нанесён.");
                }
            }
        }

        Debug.Log($"GrenadeSystem: Граната {name} взорвалась. Радиус: {explosionRadius}.");
        Destroy(gameObject, explosionAudio != null ? explosionAudio.length : 0f);
    }


    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}
