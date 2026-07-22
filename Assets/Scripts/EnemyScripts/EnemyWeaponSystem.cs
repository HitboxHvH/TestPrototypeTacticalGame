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
    [Tooltip("Точка выстрела")]
    [SerializeField] private Transform shotOrigin;
    [Tooltip("Максимальная дистанция выстрела")]
    [SerializeField] private float maxShotDistance = 6f;
    [Tooltip("Разброс оружия")]
    [SerializeField] private float weaponSpread = 5f;
    [Tooltip("Кол-во выпускаемых пуль")]
    [SerializeField] private int bulletCount = 1; 
    [Tooltip("Задержка между выстрелами")]
    [SerializeField] private float shotTime = 0.8f; 
    private EnemyVisionSystem enemyVisionSystem; // To do: Потом можно будет сделать просто 1 скрипт VisionSystem
    private Vector2 directionToTarget;
    private LayerMask shotLayer;
    private RaycastHit2D weaponRaycast;
    private bool isShooting = false;
    

    [Header("Настройки перезарядки:")]
    [Tooltip("Размер магазина")]
    [SerializeField] private int magazineSize = 10;
    private int ammoInMagazine;
    [Tooltip("Время полной перезарядки")]
    [SerializeField] private float fullReloadTime = 3f;
    [Tooltip("Время тактической перезарядки")]
    [SerializeField] private float tacticalReloadTime = 2.2f;
    private bool isReloading = false;
    public int maxAmmo => magazineSize;
    public int currentAmmo => ammoInMagazine;


    [Header("Настройки префабов:")]
    [Tooltip("Префаб выпускаемой пули")]
    [SerializeField] private GameObject bulletPrefab;
    [Tooltip("Префаб вспышки от выстрела")]
    [SerializeField] private GameObject flashShotPrefab;
    [Tooltip("Префаб сбрасываемой гильзы")]
    [SerializeField] private GameObject dropSpentCasingPrefab;
    [Tooltip("Префаб сбрасываемого магазина")]
    [SerializeField] private GameObject dropMagazinePrefab;


    [Header("Настройки звука:")]
    [Tooltip("Звук выстрела")]
    [SerializeField] private AudioClip shotAudio;
    [Tooltip("Звук полной перезарядки")]
    [SerializeField] private AudioClip fullReloadAudio;
    [Tooltip("Звук тактической перезарядки")]
    [SerializeField] private AudioClip tacticalReloadAudio;
    private AudioSource audioSource;



    void Start()
    {   
        if (shotOrigin == null) shotOrigin = transform.Find("ShotOrigin"); if (shotOrigin == null) Debug.LogError($"EnemyWeaponSystem: Обьект {name} компонент 'ShotOrigin' не найден!");
        enemyVisionSystem = GetComponent<EnemyVisionSystem>(); if (enemyVisionSystem == null) Debug.LogError($"EnemyWeaponSystem: Обьект {name} компонент 'EnemyVisionSystem' не найден!");
        shotLayer = LayerMask.GetMask("Player", "Enemy", "Wall");
        ammoInMagazine = magazineSize + 1;
        //To do: Пока префабов сброшенных магазинов и пуль нету чуть позже добавлю
        if (bulletPrefab == null) Debug.LogError($"EnemyWeaponSystem: Обьект {name} префаб bulletPrefab не найден!");
        if (flashShotPrefab == null) Debug.LogWarning($"EnemyWeaponSystem: Обьект {name} префаб flashShotPrefab не найден!");
        if (dropSpentCasingPrefab == null) Debug.LogWarning($"EnemyWeaponSystem: Обьект {name} префаб dropSpentCasingPrefab не найден!");
        if (dropMagazinePrefab == null) Debug.LogWarning($"EnemyWeaponSystem: Обьект {name} префаб dropMagazinePrefab не найден!");
        audioSource = GetComponent<AudioSource>(); if (audioSource == null) Debug.LogError($"EnemyWeaponSystem: Обьект {name} компонент 'AudioSource' не найден!");
    }


    void Update()
    {   
        if (PauseManager.paused == true) return;

        if (enemyVisionSystem.target != null)
        {
            directionToTarget = enemyVisionSystem.target.position - transform.position;
            weaponRaycast = Physics2D.Raycast(shotOrigin.position, directionToTarget, maxShotDistance, shotLayer);  //To do: потом выделение в гизмос сделать стоит
            transform.up = -directionToTarget;
        }
        else weaponRaycast = default;
        

        if (ammoInMagazine > 0)
        {   
            if (isShooting == false && isReloading == false && weaponRaycast.collider != null && weaponRaycast.collider.CompareTag("Player"))
            {
                StartCoroutine(ShotCoroutine());
            }
        }
        else if (ammoInMagazine <= 0)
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
        try
        {   
            if (bulletPrefab == null)
            {   
                /*To do: 
                Есть идея потом когда будет 1 единый родитель скрипт системы оружия сделать 
                так чтобы логи ссылались на названия скрипта в котором они воспроизводятся
                */
                Debug.LogWarning($"EnemyWeaponSystem: Противник {name} префаб bulletPrefab не назначен. Выстрел отменен без потери боезапаса");
                yield break;
            }

            ammoInMagazine--;
            for (int i = 0; i < bulletCount; i++)
            {
                float randomSpread = Random.Range(-weaponSpread/2, weaponSpread/2);
                Quaternion bulletRotation = transform.rotation * Quaternion.Euler(0, 0, randomSpread);
                GameObject bullet = Instantiate(bulletPrefab, shotOrigin.position, bulletRotation);
                if (bullet.TryGetComponent<EnemyBulletSystem>(out var bulletSystem))
                bulletSystem.BulletInitialization(bulletRotation * -Vector2.up);
            }

            if (flashShotPrefab != null)
            {
                GameObject flashShotObject = Instantiate(flashShotPrefab, shotOrigin.position, shotOrigin.rotation);
                flashShotObject.transform.SetParent(shotOrigin);
                Destroy(flashShotObject, 0.1f);
            }

            DropBullet();
            audioSource.PlayOneShot(shotAudio);
            Debug.Log($"EnemyWeaponSystem: Противник {name} выстрелил {bulletCount} пуль. Текущий обьем магазина: {ammoInMagazine}/{magazineSize}.");
            yield return new WaitForSeconds(shotTime);
        }
        finally
        {
            isShooting = false;
        }
    }

    private IEnumerator ReloadCoroutine()
    {   
        if (ammoInMagazine >= magazineSize + 1 || isReloading == true)
        {
            Debug.Log($"EnemyWeaponSystem: Противнику {name} перезарядка невозможна. Магазин полный или уже идёт перезарядка.");
            yield break;
        }

        //To do: Чуть позже рассмотреть вариант добавления буфера перезарядки как у игрока (Покан не критичино из за отсутствия AI/StateMachine)
        //To do: Чуть позже пофиксить баг с воспроизведением звука перезарядки во время паузы. Возможно Pause() + UnPause() могут помочь
        isReloading = true;
        DropMagazine();
        string reloadType = "";

        if (ammoInMagazine > 0)
        {
            reloadType = "тактическую";
            Debug.Log($"EnemyWeaponSystem: Боец {name} начал {reloadType} перезарядку. Текущий обьем магазина: {ammoInMagazine}/{magazineSize}");
            //To do: Добавить анимацию тактической перезарядки (на персе + ux анимацию круговую)
            audioSource.PlayOneShot(tacticalReloadAudio);
            yield return new WaitForSeconds(tacticalReloadTime);
            ammoInMagazine = magazineSize + 1;
        }
        else
        {
            reloadType = "полную";
            Debug.Log($"EnemyWeaponSystem: Боец {name} начал {reloadType} перезарядку. Текущий обьем магазина: {ammoInMagazine}/{magazineSize}");
            //To do: Добавить анимацию полной перезарядки (на персе + ux анимацию круговую)
            audioSource.PlayOneShot(fullReloadAudio);
            yield return new WaitForSeconds(fullReloadTime);
            ammoInMagazine = magazineSize;
        }

        isReloading = false;
        Debug.Log($"EnemyWeaponSystem: Боец {name} закончил {reloadType} перезарядку. Текущий обьем магазина: {ammoInMagazine}/{magazineSize}");
    }


    private void DropBullet() 
    {
        if (dropSpentCasingPrefab != null)
        {   
            Vector3 position = transform.position + Vector3.down * 1f;
            Quaternion randomRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
            Instantiate(dropSpentCasingPrefab, position, randomRotation);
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
