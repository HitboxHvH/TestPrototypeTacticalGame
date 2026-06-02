using UnityEditor.EditorTools;
using UnityEngine;

public class EnemyWeaponSystem : MonoBehaviour
{   
    /* Hitbox:
    Система стрельбы врага с прицеливанием на игрока,
    включает ограниченный боезапас, перезарядку,
    звуковую и визуальную обратную связь 
    */

    [Header("Настройки стрельбы:")]
    [Tooltip("Кол-во выпускаемых пуль")]
    public int bulletCount; 
    [Tooltip("Разброс пули (в градусах)")]
    public float spreadAngle;
    [Tooltip("Максимальная дистанция выстрела")]
    public float maxShotDistance;
    private Vector2 weaponDirection;
    private RaycastHit2D weaponRaycast;

    [Tooltip("Таймер задержки между выстрелами (в секундах)")]
    public float shotTimer; 
    [Tooltip("Задержка между выстрелами (в секундах)")]
    public float startShotTime;
    private Transform shotDir;

    [Tooltip("Префаб вспышки от выстрела")]
    public GameObject flashShotPrefab;
    [Tooltip("Префаб выпускаемой пули")]
    public GameObject bulletPrefab; 
    [Tooltip("Префаб боеприпаса (для сброса)")]
    public GameObject ammoPrefab;


    [Header("Настройки перезарядки:")]
    [Tooltip("Текушие боеприпасы в магазине")]
    public int currentAmmo = 30;
    [Tooltip("Размер магазина")]
    public int magazineSize = 30;
    [Tooltip("Боеприпасы в запасе")]
    public int allAmmo = 60;
    [Tooltip("Максимальная вместимость запаса")]
    public int maxAmmo = 150;

    [Tooltip("Таймер перезарядки (в секундах)")]
    public float reloadTimer; 
    [Tooltip("Время перезарядки (в секундах)")]
    public float startReloadTime; 
    private bool isReloading = false;

    [Tooltip("Префаб магазина (полу-пустой)")]
    public GameObject fullMagazinePrefab; 
    [Tooltip("Префаб магазина (пустой)")]
    public GameObject emptyMagazinePrefab;

    // Блок отображения (потом допилить)
    private Transform playerTransform;
    private Transform weaponTransform; 
    
    [Header("Настройки звука:")]
    [Tooltip("Звук выстрела")]
    public AudioClip shotAudio; 
    [Tooltip("Звук перезарядки")]
    public AudioClip reloadAudio; 
    private AudioSource audioSource;



    void Start()
    {       
        // To do: Перекопать систему оружия она не совсем подходит под данный тип игры
        shotDir = transform.Find("ShotDir");
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        weaponTransform = transform;
        audioSource = GetComponent<AudioSource>();
    }



    void Update()
    {
        weaponDirection = playerTransform.position - transform.position;
        weaponRaycast = Physics2D.Raycast(shotDir.position, weaponDirection, maxShotDistance);
        transform.up = -weaponDirection;

        if (shotTimer <= 0)
        {
            if (currentAmmo > 0 && weaponRaycast.collider != null && weaponRaycast.collider.CompareTag("Player") && isReloading == false) 
            {
                ShotBullet(); 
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
        //DropBullet(); // Потом как понадобится вернуть
        currentAmmo -= 1;
        audioSource.PlayOneShot(shotAudio);
        //animator.SetTrigger("Shot"); // Анимаций нет

        for (int i = 0; i < bulletCount; i++)
        {
            float randomSpread = Random.Range(-spreadAngle/2, spreadAngle/2);
            // To do: Пока тестовый вариант если буду менять устройство работы проекта надо переписать
            Quaternion bulletRotation = transform.rotation * Quaternion.Euler(0, 0, randomSpread);
            GameObject bullet =Instantiate(bulletPrefab, shotDir.position, bulletRotation);
            bullet.GetComponent<EnemyBulletSystem>().moveDirection = -shotDir.up;
        }

        GameObject flashShotObject = Instantiate(flashShotPrefab, shotDir.position, shotDir.rotation);
        flashShotObject.transform.SetParent(shotDir);
        Destroy(flashShotObject, 0.1f); // Тут могут быть проблемы

        shotTimer = startShotTime;
        Debug.Log($"EnemyWeaponSystem: Выстрел {bulletCount} пуль. Текущее кол-во боеприпасов: {currentAmmo}/{magazineSize}");
    }

    void ReloadAmmo() 
    {       
        isReloading = true;
        DropMagazine();
        
        currentAmmo = magazineSize;
        audioSource.PlayOneShot(reloadAudio);
        //animator.SetTrigger("Reload"); 

        reloadTimer = startReloadTime;
        Debug.Log($"EnemyWeaponSystem: Перезарядка оконченна. Текущее кол-во боеприпасов: {currentAmmo}/{magazineSize}");
    }


    // To do: В теор можно логику обьеденить в 1 метод
    private void DropBullet() 
    {
        if (ammoPrefab != null)
        {   
            Vector3 position = transform.position + Vector3.down * 1f;
            Quaternion randomRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
            Instantiate(ammoPrefab, position, randomRotation);
        }
    }

    private void DropMagazine()
    {   
        if (currentAmmo > 0)
        {   
            if (fullMagazinePrefab != null)
            {
                Vector3 position = transform.position + Vector3.down * 1f;
                Quaternion randomRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
                Instantiate(fullMagazinePrefab, position, randomRotation);
            }
        }
        else
        {  
            if (emptyMagazinePrefab != null)
            {
                Vector3 position = transform.position + Vector3.down * 1f;
                Quaternion randomRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
                Instantiate(emptyMagazinePrefab, position, randomRotation);
            }
        }
    }
}
