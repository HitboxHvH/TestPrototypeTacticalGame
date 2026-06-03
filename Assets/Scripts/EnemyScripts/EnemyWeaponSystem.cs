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
    public int bulletCount; 
    [Tooltip("Разброс пули (в градусах)")]
    public float weaponSpread;

    [Tooltip("Максимальная дистанция выстрела")]
    public float maxShotDistance;
    private Vector2 weaponDirection;
    private RaycastHit2D weaponRaycast;
 
    [Tooltip("Задержка между выстрелами")]
    public float shotTime; 
    private float shotTimer;
    private Transform shotDir;

    [Tooltip("Префаб вспышки от выстрела")]
    public GameObject flashShotPrefab;
    [Tooltip("Префаб выпускаемой пули")]
    public GameObject bulletPrefab; 
    [Tooltip("Префаб сбрасываемного боеприпаса")]
    public GameObject dropAmmoPrefab;


    [Header("Настройки перезарядки:")]
    [Tooltip("Размер магазина")]
    public int magazineSize = 30;
    private int currentAmmo;
 
    [Tooltip("Время перезарядки")]
    public float reloadTime; 
    private float reloadTimer;
    private bool isReloading = false;

    [Tooltip("Префаб сбрасываемого магазина")]
    public GameObject dropMagazinePrefab;


    // Блок для пвп с игроком (потом отдельно куда то вынести)
    private Transform playerTransform;


    [Header("Настройки звука:")]
    [Tooltip("Звук выстрела")]
    public AudioClip shotAudio; 
    [Tooltip("Звук перезарядки")]
    public AudioClip reloadAudio; 
    private AudioSource audioSource;



    void Start()
    {
        shotDir = transform.Find("ShotDir");
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform; // To do: Либо удалить либо заменит на несколько находений игроков
        currentAmmo = magazineSize;
        audioSource = GetComponent<AudioSource>();
    }



    void Update()
    {
        weaponDirection = playerTransform.position - transform.position;
        weaponRaycast = Physics2D.Raycast(shotDir.position, weaponDirection, maxShotDistance);
        transform.up = -weaponDirection;

        // To do: Сделать стрельбу автоматической через поле зрения (сейчас просто привязка к 1 игроку)
        if (shotTimer <= 0)
        {
            if (currentAmmo > 0 && weaponRaycast.collider != null && weaponRaycast.collider.CompareTag("Player") && isReloading == false) 
            {   
                // To do: Лучше сделать стрельбу через рейкаст а не через GameObject
                //ShotBullet(); 
            }
        }
        else
        {
            shotTimer -= Time.deltaTime; 
        }

        if (reloadTimer <= 0)
        {   
            if (isReloading == true) isReloading = false; 

            if  (currentAmmo <= 0)
            {
                ReloadAmmo();
            }
        }
        else
        {
            reloadTimer -= Time.deltaTime;
        }
    }


    void ShotBullet()
    {
        currentAmmo -= 1;
        DropBullet();
        audioSource.PlayOneShot(shotAudio);

        for (int i = 0; i < bulletCount; i++)
        {
            float randomSpread = Random.Range(-weaponSpread/2, weaponSpread/2);
            // To do: Пока тестовый вариант если буду менять устройство работы проекта надо переписать
            Quaternion bulletRotation = transform.rotation * Quaternion.Euler(0, 0, randomSpread);
            GameObject bullet = Instantiate(bulletPrefab, shotDir.position, bulletRotation);
            bullet.GetComponent<EnemyBulletSystem>().moveDirection = -shotDir.up;
        }

        GameObject flashShotObject = Instantiate(flashShotPrefab, shotDir.position, shotDir.rotation);
        flashShotObject.transform.SetParent(shotDir);
        Destroy(flashShotObject, 0.1f);

        shotTimer = shotTime;
        Debug.Log($"EnemyWeaponSystem: Противник {name} выстрелил {bulletCount} пуль. Текущий обьем магазина: {currentAmmo}/{magazineSize}.");
    }

    void ReloadAmmo() 
    {       
        isReloading = true;
        DropMagazine();
        currentAmmo = magazineSize;
        audioSource.PlayOneShot(reloadAudio);
        reloadTimer = reloadTime;
        Debug.Log($"EnemyWeaponSystem: Противник {name} заменил магазин на новый. Текущий обьем магазина: {currentAmmo}/{magazineSize}");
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
