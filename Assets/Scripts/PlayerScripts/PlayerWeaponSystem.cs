using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerWeaponSystem : MonoBehaviour
{
    /* Hitbox:
    Система стрельбы и управления боеприпасами,
    включает поворот оружия за курсором, стрельбу с задержкой,
    а также перезарядку с учетом размера магазина и запаса,
    UI отображение и звуковую обратную связь
    */

    [Header("Настройки стрельбы:")]
    [Tooltip("Кол-во выпускаемых пуль")]
    public int bulletCount; 
    [Tooltip("Разброс пули (в градусах)")]
    public float spreadAngle; 

    [Tooltip("Таймер задержки между выстрелами (в секундах)")]
    public float shotTimer; // Таймер можно сделать приватным
    [Tooltip("Задержка между выстрелами (в секундах)")]
    public float startShotTime; // Это можно назвать просто ShotTime/шоткулдаун
    [Tooltip("Точка выстрела пули")] 
    public Transform shotDir; 
    [Tooltip("Смещение точки выстрела")]
    public float offset;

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
    public float reloadTimer; // Таймер можно сделать приватным
    [Tooltip("Время перезарядки (в секундах)")]
    public float startReloadTime; // А это можно назвать просто ReloadTime
    private bool isReloading = false;

    [Tooltip("Префаб магазина (полу-пустой)")]
    public GameObject fullMagazinePrefab; 
    [Tooltip("Префаб магазина (пустой)")]
    public GameObject emptyMagazinePrefab;

    
    [Header("Настройки отображения:")]
    [Tooltip("Обычный спрайт игрока")]
    public Sprite defaultPlayerSprite; 
    [Tooltip("Спрайт при стрельбе игрока")]
    public Sprite shotPlayerSprite; // Сделать потом анимацию 
    private SpriteRenderer spriteRenderer;
    private Animator animator;

    [Header("Настройки звука:")]
    [Tooltip("Звук выстрела")]
    public AudioClip shotAudio; 
    [Tooltip("Звук перезарядки")]
    public AudioClip reloadAudio; 
    private AudioSource audioSource;



    void Start()
    {   
        if (shotDir == null) shotDir = transform.Find("ShotDir");
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
    }


    void Update()
    {
        Vector3 difference = Camera.main.ScreenToWorldPoint(new Vector3(Mouse.current.position.value.x, Mouse.current.position.value.y, 0)) - transform.position;
        float rotateZ = Mathf.Atan2(difference.y, difference.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, rotateZ + offset + 90);
        
        if (shotTimer <= 0) 
        {
            if (Mouse.current.leftButton.isPressed && currentAmmo > 0 && allAmmo > 0 && isReloading == false)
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

            if (Mouse.current.leftButton.wasPressedThisFrame && allAmmo > 0 && currentAmmo <= 0 && shotTimer <= 0)  
            {       
                ReloadAmmo(); 
            } 
            else if (Keyboard.current.rKey.wasPressedThisFrame && allAmmo > 0 && currentAmmo < magazineSize) 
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
        //DropBullet(); //Вернуть если будут пули для сброса
        currentAmmo -= 1; 
        allAmmo -= 1; 
        audioSource.PlayOneShot(shotAudio);
        //spriteRenderer.sprite = shotPlayerSprite; // (Test)
        //animator.SetTrigger("Shot");  // Анимаций нет надо добавить

        for (int i = 0; i < bulletCount; i++)
        {    
            float randomSpread = Random.Range(-spreadAngle/2, spreadAngle/2);
            // To do: Пока тестовый вариант если буду менять устройство работы проекта надо переписать
            Quaternion bulletRotation = transform.rotation * Quaternion.Euler(0, 0, randomSpread);
            GameObject bullet = Instantiate(bulletPrefab, shotDir.position, bulletRotation);
            bullet.GetComponent<PlayerBulletSystem>().moveDirection = -shotDir.up;
        }

        GameObject flashShotObject = Instantiate(flashShotPrefab, shotDir.position, shotDir.rotation);
        flashShotObject.transform.SetParent(shotDir);
        Destroy(flashShotObject, 0.1f);

        //spriteRenderer.sprite = defaultPlayerSprite; // (Test)
        shotTimer = startShotTime; 
        Debug.Log($"PlayerWeaponSystem: Выстрел {bulletCount} пуль. Текущее кол-во боеприпасов: {currentAmmo}/{allAmmo}/{maxAmmo}");
    }

    private void ReloadAmmo() //To do: можно будет сделать через корутину
    {   
        isReloading = true;
        //DropMagazine();  //Вернуть если будут магазины

        if (allAmmo >= magazineSize)
        {   
            currentAmmo = magazineSize;
        }
        else
        {   
            currentAmmo = allAmmo;
        }
        audioSource.PlayOneShot(reloadAudio);
        //animator.SetTrigger("Reload"); // Анимаций нет надо добавить

        reloadTimer = startReloadTime;
        Debug.Log($"PlayerWeaponSystem: Перезарядка окончена. Текущее кол-во боеприпасов: {currentAmmo}/{allAmmo}/{maxAmmo}");
    }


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
