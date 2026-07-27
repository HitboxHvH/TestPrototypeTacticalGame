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
    [SerializeField] private float flyingSpeed = 5f;
    [Tooltip("Задержка до взрыва")]
    [SerializeField] private float explosionDelay = 3f;
    private float smallExplosionRadius = 1.5f;
    private float largeExplosionDamage = 80f;
    private float mediumExplosionRadius = 0f; //Test Потом значения подобрать (А также можно будет ренейм сделать в упор на опасность зоны чтобы не путать)
    private float mediumExplosionDamage = 0f; //Test Потом значения подобрать
    private float largeExplosionRadius = 0f; //Test Потом значения подобрать
    private float smallExplosionDamage = 0f; //Test Потом значения подобрать
    private bool isFlying = false; //можно ренеймнуть
    private bool hasExploded = false;
    private Vector2 targetPosition;
    private LayerMask wallMask;
    private Rigidbody2D rb2D;


    //To do: Потом убрать временные переменные которые решают баг
    private float startTime;        // когда создали гранату
    private float hideDelay = 0.2f; // сколько скрывать
    private bool hasStarted = false;// создана ли граната


    [Header("Настройки отображения")]
    [Tooltip("Префаб эффекта взрыва")]
    [SerializeField] private GameObject explosionEffectPrefab;
    private SpriteRenderer spriteRenderer; //Test


    [Header("Настройки звука:")]
    [Tooltip("Звук взрыва")]
    [SerializeField] private AudioClip explosionAudio;
    private AudioSource audioSource;



    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();//Test
    }


    public void GrenadeInitialization(Vector2 target, Collider2D ownerCollider)
    {      
        //To do: Сделать нормальную физику гранат при столкновении
        //To do: Есть баг когда граната летит и нажимаем паузу она становится невидимой
        //To do: null гарды потом добавить
        hasExploded = false;
        hasStarted = true;//Test code (Потом убрать как будет пофикшен баг)
        startTime = Time.time;//Test code (Потом убрать как будет пофикшен баг)
        wallMask = LayerMask.GetMask("Wall");
        rb2D = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();

        Collider2D grenadeCollider = GetComponent<Collider2D>();
        if (grenadeCollider != null && ownerCollider != null)
        {
            Physics2D.IgnoreCollision(grenadeCollider, ownerCollider);
        }

        targetPosition = target;
        isFlying = true;

        // To do: теоретически можно в скрипте планнинг получать и передавать сюда
        Vector2 direction = (targetPosition - (Vector2)transform.position).normalized;
        rb2D.linearVelocity = direction * flyingSpeed;

        //Invoke("GrenadeExplode", explosionDelay);
        Debug.Log($"PlayerGrenadeSystem: Граната {name} запущена к {targetPosition}.");
    }


    void Update()
    {   
        // Если пауза и прошло меньше 0.2 секунды — скрываем (потом убрать как будет рефактор)
        if (PauseManager.paused && hasStarted && Time.time - startTime < hideDelay)
        {
            spriteRenderer.enabled = false;
        }
        else
        {
            spriteRenderer.enabled = true; // иначе — показываем
        }


        //To do: Потом переделать не много
        if (!isFlying) return;

        if (Vector2.Distance(transform.position, targetPosition) < 0.2f)
        {   
            //
            Invoke("GrenadeExplode", explosionDelay); //Test new unstable code
            rb2D.linearVelocity = Vector2.zero;
            isFlying = false;
        }
    }


    void GrenadeExplode()
    {   
        if (hasExploded) return; // ⬅️ ЕСЛИ УЖЕ ВЗОРВАЛАСЬ — ВЫХОД
        hasExploded = true;
        //To do: Не много переставить потом
        isFlying = false;
        //GetComponent<SpriteRenderer>().enabled = false; //старый рабочий вариант
        spriteRenderer.enabled = false;//New
        GetComponent<Collider2D>().enabled = false;
        //To do: Потом анимацию добавить на префаб через код или встроенным инструментами Unity 
        GameObject explosionEffect = Instantiate(explosionEffectPrefab, transform.position, Quaternion.identity);
        Destroy(explosionEffect, 0.3f);
        audioSource.PlayOneShot(explosionAudio);
        Collider2D[] targetsInRadius = Physics2D.OverlapCircleAll(transform.position, smallExplosionRadius); //To do: Потом поставить по самому большому радиусу
    
        foreach (Collider2D target in targetsInRadius)
        {
            if (target.CompareTag("Enemy"))
            {
                Vector2 directionToEnemy = target.transform.position - transform.position;
                float distanceToEnemy = directionToEnemy.magnitude;
                RaycastHit2D wallCheck = Physics2D.Raycast(transform.position, directionToEnemy.normalized, distanceToEnemy, wallMask);
            
                if (wallCheck.collider == null)
                {
                    target.GetComponent<EnemyHealthSystem>()?.DamageUpdate(largeExplosionDamage, transform.position);
                    Debug.Log($"PlayerGrenadeSystem: Противник {target.name} получил {largeExplosionDamage} урона от взрыва.");
                }
                else
                {
                    Debug.Log($"PlayerGrenadeSystem: Противник {target.name} за стеной, урон не нанесён.");
                }
            }
        }

        Debug.Log($"PlayerGrenadeSystem: Граната {name} взорвалась. Радиус: {smallExplosionRadius}.");
        Destroy(gameObject, explosionAudio != null ? explosionAudio.length : 0f); //?
    }


    void OnCollisionEnter2D(Collision2D collision) //Test new unstable code
    {
        // Если граната уже не летит — пропускаем
        if (!isFlying) return;

        //To do: Потом добавить небольшой отскок при столкновении со стеной пока просто стоп временное решение (до переработки системы)
        // ⬇️ ПРОВЕРКА ПО СЛОЮ WALL 
        if (collision.gameObject.layer == LayerMask.NameToLayer("Wall"))
        {
            // Останавливаем гранату
            Invoke("GrenadeExplode", explosionDelay); //Test new unstable code
            rb2D.linearVelocity = Vector2.zero;
        
            isFlying = false;

            Debug.Log($"PlayerGrenadeSystem: Граната столкнулась со стеной (слой Wall), остановлена.");
        }
    }


    void OnDrawGizmosSelected()
    {   
        //To do: Потом сделать отображение всех слоев гранаты/круги/зоны
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, smallExplosionRadius);
    }
}
