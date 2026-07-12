using System.Collections;
using UnityEngine;

public class EnemyWeaponSystem : MonoBehaviour
{   
    /* Hitbox:
    Система стрельбы противника включает в себя:
    Возможность настраивать разброс оружия, кол-во выпускаемых пуль
    выпуск использованных пуль и магазинов на пол 
    время перезарядки, задержки между выстрелами а также время реакции противника на игрока
    */

    [Header("Настройки стрельбы:")]
    [Tooltip("Кол-во выпускаемых пуль")]
    public int bulletCount = 1; 
    [Tooltip("Разброс пули (в градусах)")]
    public float weaponSpread = 5f;

    [Tooltip("Максимальная дистанция выстрела")]
    public float maxShotDistance = 10f;
    private EnemyVisionSystem enemyVisionSystem; // To do: Потом можно будет сделать просто 1 скрипт VisionSystem
    private Vector2 weaponDirection;
    private LayerMask shotLayer;
    private RaycastHit2D weaponRaycast;
 
    [Tooltip("Задержка между выстрелами")]
    public float shotTime = 1.5f; 
    private bool isShooting = false;
    private Transform shotDir;

    [Tooltip("Префаб вспышки от выстрела")]
    public GameObject flashShotPrefab;
    [Tooltip("Префаб выпускаемой пули")]
    public GameObject bulletPrefab; 
    [Tooltip("Префаб сбрасываемного боеприпаса")]
    public GameObject dropAmmoPrefab;


    [Header("Настройки перезарядки:")]
    [Tooltip("Размер магазина")]
    public int magazineSize = 10;//To do: сделать приватным но добавить property для ссылки (также нейминг не особо)
    private int currentAmmo; //To do: добавить публичный проперти для ссылки
 
    [Tooltip("Время полной перезарядки")] //To do: Есть идея сделать механику пули в патроннике типо магазин условно 30 +1 пуля в патроннике
    public float fullReloadTime = 3f;
    [Tooltip("Время тактической перезарядки")]
    public float tacticalReloadTime = 2.2f;//To do: потом более точный тайминг подобрать
    private bool isReloading = false;

    [Tooltip("Префаб сбрасываемого магазина")]
    public GameObject dropMagazinePrefab;


    [Header("Настройки звука:")]
    [Tooltip("Звук выстрела")]
    public AudioClip shotAudio; 
    [Tooltip("Звук полной перезарядки")]
    public AudioClip fullReloadAudio;
    [Tooltip("Звук тактической перезарядки")]
    public AudioClip tacticalReloadAudio;
    private AudioSource audioSource;



    void Start()
    {   
        enemyVisionSystem = GetComponent<EnemyVisionSystem>();
        shotLayer = LayerMask.GetMask("Entity", "Wall");
        shotDir = transform.Find("ShotDir");
        if (shotDir == null) Debug.LogError($"EnemyWeaponSystem: {name}: объект 'ShotDir' не найден!");
        currentAmmo = magazineSize;
        audioSource = GetComponent<AudioSource>();
    }


    void Update()
    {   
        if (PauseManager.paused == true) return;

        if (enemyVisionSystem.nearestTarget != null)
        {
            weaponDirection = enemyVisionSystem.nearestTarget.position - transform.position;
            weaponRaycast = Physics2D.Raycast(shotDir.position, weaponDirection, maxShotDistance, shotLayer);  //To do: потом выделение в гизмос сделать стоит
            transform.up = -weaponDirection;
        }
        else weaponRaycast = default;
        

        if (currentAmmo > 0)
        {   
            if (isShooting == false && isReloading == false && weaponRaycast.collider != null && weaponRaycast.collider.CompareTag("Player"))
            {
                StartCoroutine(ShotCoroutine());
            }
        }
        else if (currentAmmo <= 0)
        {
            if (isShooting == false && isReloading == false)
            {
                StartCoroutine(ReloadCoroutine());
            }
        }
    }


    private IEnumerator ShotCoroutine()
    {   
        isShooting = true;
        currentAmmo--;

        for (int i = 0; i < bulletCount; i++)
        {    
            float randomSpread = Random.Range(-weaponSpread/2, weaponSpread/2);
            Quaternion bulletRotation = transform.rotation * Quaternion.Euler(0, 0, randomSpread);
            GameObject bullet = Instantiate(bulletPrefab, shotDir.position, bulletRotation);
            bullet.GetComponent<EnemyBulletSystem>().BulletInitialization(bulletRotation * -Vector2.up, "Wall");
        }

        GameObject flashShotObject = Instantiate(flashShotPrefab, shotDir.position, shotDir.rotation);
        flashShotObject.transform.SetParent(shotDir);
        Destroy(flashShotObject, 0.1f);

        DropBullet();
        audioSource.PlayOneShot(shotAudio);
        Debug.Log($"EnemyWeaponSystem: Противник {name} выстрелил {bulletCount} пуль. Текущий обьем магазина: {currentAmmo}/{magazineSize}.");
        yield return new WaitForSeconds(shotTime);
        isShooting = false;
    }

    private IEnumerator ReloadCoroutine()
    {   
        if (currentAmmo >= magazineSize || isReloading == true)
        {
            Debug.Log($"EnemyWeaponSystem: Противнику {name} перезарядка невозможна. Магазин полный или уже идёт перезарядка.");
            yield break;
        }

        //To do: Пока что сценарий тактической перезарядки не используется но в дальнейшем при добавлении State Machine будет использоваться
        //To do: есть баг когда начинаешь перезарядку останавливаешь а звук не остонавливается что создает не большой звуковой баг
        isReloading = true;
        DropMagazine();
        string reloadType = "";

        if (currentAmmo > 0)
        {
            reloadType = "тактическую";
            Debug.Log($"EnemyWeaponSystem: Боец {name} начал {reloadType} перезарядку. Текущий обьем магазина: {currentAmmo}/{magazineSize}");
            //To do: Добавить анимацию тактической перезарядки (на персе + ux анимацию круговую)
            audioSource.PlayOneShot(tacticalReloadAudio);
            yield return new WaitForSeconds(tacticalReloadTime);
        }
        else
        {
            reloadType = "полную";
            Debug.Log($"EnemyWeaponSystem: Боец {name} начал {reloadType} перезарядку. Текущий обьем магазина: {currentAmmo}/{magazineSize}");
            //To do: Добавить анимацию полной перезарядки (на персе + ux анимацию круговую)
            audioSource.PlayOneShot(fullReloadAudio);
            yield return new WaitForSeconds(fullReloadTime);
        }

        currentAmmo = magazineSize;
        isReloading = false;
        Debug.Log($"EnemyWeaponSystem: Боец {name} закончил {reloadType} перезарядку. Текущий обьем магазина: {currentAmmo}/{magazineSize}");
    }


    private void DropBullet() 
    {
        if (dropAmmoPrefab != null)
        {   
            Vector3 position = transform.position + Vector3.down * 1f;
            Quaternion randomRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
            Instantiate(dropAmmoPrefab, position, randomRotation);
        }
    }

    private void DropMagazine()
    {
        if (dropMagazinePrefab != null)
        {
            Vector3 position = transform.position + Vector3.down * 1f;
            Quaternion randomRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
            Instantiate(dropMagazinePrefab, position, randomRotation);
        }
    }
}
