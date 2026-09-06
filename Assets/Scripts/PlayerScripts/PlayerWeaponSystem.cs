using System.Collections;
using UnityEngine;

public class PlayerWeaponSystem : MonoBehaviour
{
    /* Hitbox:
    Система стрельбы игрока включает в себя:
    Возможность настраивать разброс оружия, кол-во выпускаемых пуль
    выпуск использованных пуль и магазинов на пол 
    время перезарядки, задержки между выстрелами а также время реакции игрока на противника

    To do: Предложение по оптимизации использовать Job System или простые встроенные using System.Threading;
    To do:
    Сделать потом максимальную дистанцию выстрела под каждый вид оружия, +сделать окно для того чтобы боец упел заметить цель а потом только выстрелить
    (Позже на будующее) Сделать один класс оружия а после его наследовать и добавлять необходимый функционал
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
    [SerializeField] private float shotTime = 0.5f;
    private PlayerVisionSystem playerVisionSystem; //To do: Потом можно будет сделать просто 1 скрипт VisionSystem
    private Vector2 directionToTarget;
    private LayerMask shotLayer;
    private RaycastHit2D weaponRaycast;
    private bool isShooting = false;
    
    
    [Header("Настройки перезарядки:")]
    [Tooltip("Размер магазина")]
    [SerializeField] private int magazineSize = 12;
    private int ammoInMagazine;
    [Tooltip("Время полной перезарядки")]
    [SerializeField] private float fullReloadTime = 3f;
    [Tooltip("Время тактической перезарядки")]
    [SerializeField] private float tacticalReloadTime = 2.2f;
    private bool isReloadBuffered = false;
    private bool isReloading = false;
    public int maxAmmo => magazineSize;
    public int currentAmmo => ammoInMagazine;
    

    //Test new unstable code. To do: Переработать анимацию сделать ее дочеркой обьекта а не UX компонентом
    [Header("Настройки отображения")]
    [Tooltip("Обьект где играет анимация")]
    [SerializeField] private GameObject animationObject; //To do: В текущей архитектуре системы не возможно сделать адекватный авторезолв в старт. Проблема решается переносом в UXManager.
    private Animator animator; //To do: В текущей архитектуре системы не возможно сделать адекватный авторезолв в старт. Проблема решается переносом в UXManager.
    [Tooltip("Анимация полной перезарядки")]
    [SerializeField] private AnimationClip fullReloadClip;
    [Tooltip("Анимация тактической перезарядки")]
    [SerializeField] private AnimationClip tacticalReloadClip;

    private LineRenderer weaponLineRenderer; //Test new unstable code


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
        //To do: Потом добавить красный рейкаст который будет показывать что стрельба не возможна(сделать позже на 3 этапе пока не критично)
        if (shotOrigin == null) shotOrigin = transform.Find("ShotOrigin"); if (shotOrigin == null) Debug.LogError($"PlayerWeaponSystem: Обьект {name} компонент 'ShotOrigin' не найден!");
        weaponLineRenderer = shotOrigin.GetComponent<LineRenderer>(); if (weaponLineRenderer == null) Debug.LogError($"PlayerWeaponSystem: Обьект {name} компонент weaponLineRenderer не найден!"); //Test new code
        playerVisionSystem = GetComponent<PlayerVisionSystem>(); if (playerVisionSystem == null) Debug.LogError($"PlayerWeaponSystem: Обьект {name} компонент 'PlayerVisionSystem' не найден!");
        shotLayer = LayerMask.GetMask("Player", "Enemy", "Wall");
        ammoInMagazine = magazineSize + 1;
        animator = animationObject.GetComponent<Animator>(); if (animator == null) Debug.LogError($"PlayerWeaponSystem: Обьект {name} компонент 'Animator' не нейден");
        //To do: Пока префабов сброшенных магазинов и пуль нету чуть позже добавлю
        if (bulletPrefab == null) Debug.LogError($"PlayerWeaponSystem: Обьект {name} префаб 'bulletPrefab' префаб не назначен в inspector!");
        if (flashShotPrefab == null) Debug.LogWarning($"PlayerWeaponSystem: Обьект {name} префаб 'flashShotPrefab' префаб не назначен в inspector!");
        if (dropSpentCasingPrefab == null) Debug.LogWarning($"PlayerWeaponSystem: Обьект {name} префаб 'dropSpentCasingPrefab' префаб не назначен в inspector!");
        if (dropMagazinePrefab == null) Debug.LogWarning($"PlayerWeaponSystem: Обьект {name} префаб 'dropMagazinePrefab' префаб не назначен в inspector!");
        audioSource = GetComponent<AudioSource>(); if (audioSource == null) Debug.LogError($"PlayerWeaponSystem: Обьект {name} компонент 'AudioSource' префаб не назначен в inspector!");
    }


    void Update()
    {   
        if (PauseManager.paused == true) return;

        //To do: В игре референсе есть анимация прижатия оружия если перед ним стоит близко союзник
        if (playerVisionSystem.target != null)
        {   
            //To do: Есть момент когда игрок целится а потом если бойца куда то вести он перестает целиться я хз можно считать ли это багом но пусть будет заметка
            directionToTarget = playerVisionSystem.target.position - transform.position;
            transform.up = -directionToTarget;
            weaponRaycast = Physics2D.Raycast(shotOrigin.position, directionToTarget, maxShotDistance, shotLayer);
            
            if (weaponRaycast.collider != null && weaponRaycast.collider.CompareTag("Player"))
            {   
                if (weaponLineRenderer.enabled == false) weaponLineRenderer.enabled = true;
                weaponLineRenderer.SetPosition(0, shotOrigin.position);
                weaponLineRenderer.SetPosition(1, weaponRaycast.point);
            }
            else
            {
                if (weaponLineRenderer.enabled == true) weaponLineRenderer.enabled = false; 
            }
        }
        else
        {
            weaponRaycast = default;
            if (weaponLineRenderer.enabled == true) weaponLineRenderer.enabled = false;
        }
        
        
        if (ammoInMagazine > 0)
        {   
            if (isShooting == false && isReloading == false && weaponRaycast.collider != null && weaponRaycast.collider.CompareTag("Enemy"))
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

        if (isReloadBuffered && isShooting == false && isReloading == false) StartCoroutine(ReloadCoroutine());//To do: В теории надо проверять перед обычной перезарядкой
        //To do: Как будто бы не хватает метода на подобии UpdateMovementAudioAndAnimation() из PlayerMovementController
    }


    private IEnumerator ShotCoroutine()
    {   
        isShooting = true;
        try
        {
            if (bulletPrefab == null)
            {
                Debug.LogWarning($"PlayerWeaponSystem: Боец {name} префаб 'bulletPrefab' не назначен. Выстрел отменен без потери боезапаса");
                yield break;
            }

            ammoInMagazine--;
            for (int i = 0; i < bulletCount; i++)
            {
                float randomSpread = Random.Range(-weaponSpread/2, weaponSpread/2);
                Quaternion bulletRotation = transform.rotation * Quaternion.Euler(0, 0, randomSpread);
                GameObject bullet = Instantiate(bulletPrefab, shotOrigin.position, bulletRotation);
                if (bullet.TryGetComponent<PlayerBulletSystem>(out var bulletSystem))
                bulletSystem.BulletInitialization(bulletRotation * -Vector2.up);
            }

            if (flashShotPrefab != null)
            {
                GameObject flashShotObject = Instantiate(flashShotPrefab, shotOrigin.position, shotOrigin.rotation);
                flashShotObject.transform.SetParent(shotOrigin);
                Destroy(flashShotObject, 0.1f);
            }

            DropSpentCasing();
            audioSource.PlayOneShot(shotAudio);
            Debug.Log($"PlayerWeaponSystem: Боец {name} выстрелил {bulletCount} пуль. Текущий обьем магазина: {ammoInMagazine}/{magazineSize}.");
            yield return new WaitForSeconds(shotTime);
        }
        finally
        {
            isShooting = false;
        }
    }

    public void ReloadWeapon() => StartCoroutine(ReloadCoroutine());
    private IEnumerator ReloadCoroutine()
    {
        if (ammoInMagazine >= magazineSize + 1 || isReloading == true)
        {
            Debug.Log($"PlayerWeaponSystem: Боец {name} не может перезарядиться. Магазин полный или уже идет перезарядка.");
            yield break;
        }

        if (PauseManager.paused == true)
        {   
            isReloadBuffered = true;
            Debug.Log($"PlayerWeaponSystem: Боец {name} не может перезарядиться во время паузы, его действие закешировано.");
            yield break;
        }
        else //To do: По мойму здесь вообще блок else не нужен так как мы выходим yield break выше. (теория проверена и верна остается лишь исправить)
        {   
            //To do: есть подозрения что анимации перезарядки не те воспроизводятся когда начинается перезярядка
            //To do: Чуть позже пофиксить баг с воспроизведением звука перезарядки во время паузы. Возможно Pause() + UnPause() могут потенциально помочь
            isReloadBuffered = false; //To do: Сделать снятие флага буфера если он true а не просто по кд делать его false
            isReloading = true;
            DropMagazine(); //To do: это косметика она должна быть позже
            string reloadType = "";

            if (ammoInMagazine > 0)
            {
                reloadType = "тактическую";
                Debug.Log($"PlayerWeaponSystem: Боец {name} начал {reloadType} перезарядку. Текущий обьем магазина: {ammoInMagazine}/{magazineSize}");
                
                //To do: Это плохая реализация анимации но как есть потом как руки дойдут починить
                //To do: Анимация является дочеркой бойца и не поворачивается выносить в UX не имеет смысла
                if (animator != null && animationObject != null)
                {
                    animationObject.SetActive(true); 
                    animator.Rebind(); 
                    animator.Play("TacticalReloadAnimation");//To do: Осталось добавить только анимацию перезарядки перса
                }
                
                audioSource.PlayOneShot(tacticalReloadAudio);
                yield return new WaitForSeconds(tacticalReloadTime);
                ammoInMagazine = magazineSize + 1;
            }
            else
            {
                reloadType = "полную";
                Debug.Log($"PlayerWeaponSystem: Боец {name} начал {reloadType} перезарядку. Текущий обьем магазина: {ammoInMagazine}/{magazineSize}");
                
                //To do: Это плохая реализация анимации но как есть потом как руки дойдут починить
                //To do: Анимация является дочеркой бойца и не поворачивается выносить в UX не имеет смысла
                if (animator != null && animationObject != null)
                {
                    animationObject.SetActive(true); 
                    animator.Rebind(); 
                    animator.Play("FullReloadAnimation");//To do: Осталось добавить только анимацию перезарядки перса
                }
                
                audioSource.PlayOneShot(fullReloadAudio);
                yield return new WaitForSeconds(fullReloadTime);
                ammoInMagazine = magazineSize;
            }

            isReloading = false;
            //To do: Временный код позже переработать
            if (animator != null && animationObject != null)
            {
                animator.Rebind(); //Костыль
                animationObject.SetActive(false); //Костыль
            }
        
            Debug.Log($"PlayerWeaponSystem: Боец {name} закончил {reloadType} перезарядку. Текущий обьем магазина: {ammoInMagazine}/{magazineSize}");
        }
    }


    private void DropSpentCasing() 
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
