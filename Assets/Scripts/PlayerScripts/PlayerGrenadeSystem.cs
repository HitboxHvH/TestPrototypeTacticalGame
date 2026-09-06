using UnityEngine;

public class PlayerGrenadeSystem : MonoBehaviour
{
    /* Hitbox:
    //To do: написать комментарий
    */

    [Header("Настройки гранаты:")] //To do: Rename summary 
    [Tooltip("Скорость полета гранаты")]
    [SerializeField] private float flyingSpeed = 5f;
    private Rigidbody2D rb2D;


    //To do: Add Header with summary
    [Tooltip("Малый радиус взрыва")]
    [SerializeField] private float smallExplosionRadius = 0.5f;
    [Tooltip("Максимальный урон малого радиуса")]
    [SerializeField] private float maxSmallRadiusDamage = 100f;
    [Tooltip("Минимальный урон малого радиуса")]
    [SerializeField] private float minSmallRadiusDamage = 75f;

    [Tooltip("Средний радиус взрыва")]
    [SerializeField] private float mediumExplosionRadius = 1f;
    [Tooltip("Максимальный урон среднего радиуса")]
    [SerializeField] private float maxMediumRadiusDamage = 75f;
    [Tooltip("Минимальный урон среднего радиуса")]
    [SerializeField] private float minMediumRadiusDamage = 35f;

    [Tooltip("Большой радиус взрыва")]
    [SerializeField] private float largeExplosionRadius = 1.5f;
    [Tooltip("Максимальный урон большого радиуса")]
    [SerializeField] private float maxLargeRadiusDamage = 35f;
    [Tooltip("Минимальный урон большого радиуса")]
    [SerializeField] private float minLargeRadiusDamage = 15;
    private Collider2D[] largeRadiusBuffer = new Collider2D[50];
    private ContactFilter2D targetFilter;
    private LayerMask wallLayer;
    private Vector2 grenadeTargetPosition;
    private Vector2 directionToGrenadeTarget;
    private bool isFlying = false;
    private bool hasExploded = false;


    [Header("Настройки отображения:")]
    [Tooltip("Префаб эффекта взрыва")]
    [SerializeField] private GameObject explosionEffectPrefab;


    [Header("Настройки звука:")]
    [Tooltip("Звук взрыва")]
    [SerializeField] private AudioClip explosionSound;
    private AudioSource audioSource;



    void Start()
    {
        rb2D = GetComponent<Rigidbody2D>(); if (rb2D == null) Debug.LogError($"PlayerGrenadeSystem: Обьект {name} компонент 'Rigidbody2D' не найден!");
        targetFilter.SetLayerMask(LayerMask.GetMask("Enemy"));
        wallLayer = LayerMask.GetMask("Wall");
        if (explosionEffectPrefab == null) Debug.LogWarning($"PlayerGrenadeSystem: Обьект {name} префаб 'explosionEffectPrefab' не назначен в inspector!");
        if (explosionSound == null) Debug.LogError($"PlayerGrenadeSystem: Обьект {name} аудиоклип 'explosionAudio' не назначен в inspector!.");
        audioSource = GetComponent<AudioSource>(); if (audioSource == null) Debug.LogError($"PlayerGrenadeSystem: Обьект {name} комопнент 'AudioSource' не найден!");
    }


    public void GrenadeInitialization(Vector2 grenadeTarget)
    {
        isFlying = true;
        grenadeTargetPosition = grenadeTarget;
        directionToGrenadeTarget = (grenadeTarget - (Vector2)transform.position).normalized;
        Debug.Log($"PlayerGrenadeSystem: Граната {name} запущена к {grenadeTargetPosition}.");
    }

    private void GrenadeExplode()
    {   
        if (hasExploded == true) return;

        isFlying = false;
        hasExploded = true;
        GetComponent<Collider2D>().enabled = false;
        GetComponent<SpriteRenderer>().enabled = false;
        int hitCountLargeRadius = Physics2D.OverlapCircle(transform.position, largeExplosionRadius, targetFilter, largeRadiusBuffer);

        for (int i = 0; i < hitCountLargeRadius; i++)
        {
            Collider2D targetCollider = largeRadiusBuffer[i];
            Vector2 directionToTarget = targetCollider.transform.position - transform.position;
            float distanceToTarget = directionToTarget.magnitude;
            RaycastHit2D wallCheck = Physics2D.Raycast(transform.position, directionToTarget.normalized, distanceToTarget, wallLayer);

            if (wallCheck.collider == null && targetCollider.TryGetComponent(out EnemyHealthSystem enemyHealthSystem))
            {
                if (distanceToTarget <= smallExplosionRadius)
                {
                    //To do: Можно разбить формулу для читабельности
                    float smallRadiusDamage = Mathf.Lerp(maxSmallRadiusDamage, minSmallRadiusDamage, Mathf.Clamp01(distanceToTarget / smallExplosionRadius));
                    enemyHealthSystem.DamageUpdate(smallRadiusDamage, transform.position);
                }
                else if (distanceToTarget <= mediumExplosionRadius)
                {   
                    //To do: Можно разбить формулу для читабельности
                    float mediumRadiusDamage = Mathf.Lerp(maxMediumRadiusDamage, minMediumRadiusDamage, Mathf.Clamp01((distanceToTarget - smallExplosionRadius) / (mediumExplosionRadius - smallExplosionRadius)));
                    enemyHealthSystem.DamageUpdate(mediumRadiusDamage, transform.position);
                }
                else
                {
                    //To do: Можно разбить формулу для читабельности
                    float largeRadiusDamage = Mathf.Lerp(maxLargeRadiusDamage, minLargeRadiusDamage, Mathf.Clamp01((distanceToTarget - mediumExplosionRadius) / (largeExplosionRadius - mediumExplosionRadius)));
                    enemyHealthSystem.DamageUpdate(largeRadiusDamage, transform.position);
                }
            }
        }

        GameObject explosionEffect = Instantiate(explosionEffectPrefab, transform.position, Quaternion.identity);
        Destroy(explosionEffect, 0.3f);
        audioSource.PlayOneShot(explosionSound);
        Destroy(gameObject, explosionSound != null ? explosionSound.length : 0f);
    }


    void OnCollisionEnter2D(Collision2D collision)
    {
        if (isFlying == false) return;

        if (collision.gameObject.layer == LayerMask.NameToLayer("Wall"))
        {
            isFlying = false;
            GrenadeExplode();
            rb2D.linearVelocity = Vector2.zero;
        } 
    }

    void FixedUpdate()
    {
        if (isFlying == false) return;
        rb2D.linearVelocity = directionToGrenadeTarget * flyingSpeed;

        if (Vector2.Distance(transform.position, grenadeTargetPosition) < 0.2f)
        {   
            isFlying = false;
            GrenadeExplode();
            rb2D.linearVelocity = Vector2.zero;
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.darkRed;
        Gizmos.DrawWireSphere(transform.position, smallExplosionRadius);
        Gizmos.color = Color.darkOrange;
        Gizmos.DrawWireSphere(transform.position, mediumExplosionRadius);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, largeExplosionRadius);
    }
}
