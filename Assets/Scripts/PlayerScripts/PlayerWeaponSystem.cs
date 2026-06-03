using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerWeaponSystem : MonoBehaviour
{
    /* Hitbox:
    Система стрельбы игрока включает в себя:
    Возможность настраивать разброс оружия, кол-во выпускаемых пуль
    выпуск использованных пуль и магазинов на пол 
    время перезарядки, задержки между выстрелами а также время реакции игрока на противника
    */

    [Header("Настройки стрельбы:")]
    [Tooltip("Кол-во выпускаемых пуль")]
    public int bulletCount; 
    [Tooltip("Разброс оружия")]
    public float weaponSpread; 

    // ##################################################
    [Tooltip("Максимальная дистанция выстрела")]
    public float maxShotDistance;
    private PlayerVisionSystem playerVisionSystem; 
    private Vector2 weaponDirection;
    private RaycastHit2D weaponRaycast;
    // ##################################################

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


    [Header("Настройки звука:")]
    [Tooltip("Звук выстрела")]
    public AudioClip shotAudio; 
    [Tooltip("Звук перезарядки")]
    public AudioClip reloadAudio; 
    private AudioSource audioSource;



    void Start()
    {   
        // ###############################################################
        playerVisionSystem = GetComponent<PlayerVisionSystem>(); // Test
        // ###############################################################
        shotDir = transform.Find("ShotDir");
        currentAmmo = magazineSize;
        audioSource = GetComponent<AudioSource>();
    }


    void Update()
    {   
        // Можно вынести в блок ниже я думаю смысла нету это все отрисовывать каждый кадр
        weaponRaycast = Physics2D.Raycast(shotDir.position, weaponDirection, maxShotDistance); //To do: потом выделение в гизмос сделать стоит

        //Vector3 difference = Camera.main.ScreenToWorldPoint(new Vector3(Mouse.current.position.value.x, Mouse.current.position.value.y, 0)) - transform.position;
        //float rotateZ = Mathf.Atan2(difference.y, difference.x) * Mathf.Rad2Deg;
        //transform.rotation = Quaternion.Euler(0f, 0f, rotateZ + 90);

        //###################################################################
        if (playerVisionSystem.nearestTarget != null)
        {   
            // To do: Доработать систему (позже систему приказов надо добавить)
            weaponDirection = playerVisionSystem.nearestTarget.position - transform.position;
            transform.up = -weaponDirection;
        }
        //###################################################################


        if (shotTimer <= 0)
        {
            if (currentAmmo > 0 && weaponRaycast.collider != null && weaponRaycast.collider.CompareTag("Enemy") && isReloading == false) 
            {   
                // To do: Лучше сделать стрельбу через рейкаст а не через GameObject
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
                //To do: Сделать перезарядку через корутину чтобы в начале флаг включался а в конце выключался дабы избежать костылей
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
            bullet.GetComponent<PlayerBulletSystem>().moveDirection = -shotDir.up;
        }

        GameObject flashShotObject = Instantiate(flashShotPrefab, shotDir.position, shotDir.rotation);
        flashShotObject.transform.SetParent(shotDir);
        Destroy(flashShotObject, 0.1f);

        shotTimer = shotTime;
        Debug.Log($"PlayerWeaponSystem: Игрок {name} выстрелил {bulletCount} пуль. Текущий обьем магазина: {currentAmmo}/{magazineSize}.");
    }

    private void ReloadAmmo() 
    {   
        isReloading = true; 
        currentAmmo = magazineSize;
        DropMagazine();
        audioSource.PlayOneShot(reloadAudio);
        reloadTimer = reloadTime;
        Debug.Log($"PlayerWeaponSystem: Игрок {name} заменил магазин на новый. Текущий обьем магазина: {currentAmmo}/{magazineSize}");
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
