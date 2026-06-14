using UnityEngine;

public class GrenadeSystem : MonoBehaviour
{
    /* Hitbox:
    Система поведения гранаты
    Полет к цели, таймер взрыва, нанесение урона в радиусе
    */

    [Header("Настройки гранаты:")]
    [Tooltip("Радиус взрыва")]
    public float explosionRadius = 3f;
    [Tooltip("Урон от взрыва")]
    public float explosionDamage = 100f;
    [Tooltip("Таймер до взрыва")]
    public float fuseTime = 3f;

    //[Tooltip("Префаб эффекта взрыва")]
    //public GameObject explosionEffectPrefab;

    private Vector2 targetPosition;
    private float grenadeSpeed;
    private bool isFlying = false;
    private Rigidbody2D rb2D;



    void Start()
    {
        rb2D = GetComponent<Rigidbody2D>();
    }


    public void Initialize(Vector2 target, float speed)
    {
        targetPosition = target;
        grenadeSpeed = speed;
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
        isFlying = false;

        //if (explosionEffectPrefab != null)
        //{
        //    Instantiate(explosionEffectPrefab, transform.position, Quaternion.identity);
        //}

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, explosionRadius);
        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("Enemy"))
            {
                //hit.GetComponent<EnemyHealthSystem>()?.DamageUpdate(explosionDamage, Vector2 = null);
                Debug.Log($"GrenadeSystem: Противник {hit.name} получил {explosionDamage} урона от взрыва.");
            }
        }

        Debug.Log($"GrenadeSystem: Граната {name} взорвалась. Радиус: {explosionRadius}.");
        Destroy(gameObject);
    }


    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}
