using UnityEngine.InputSystem;
using UnityEngine;

public class PlayerGrenadePlanning : MonoBehaviour
{
    /* Hitbox:
    Система планирования броска гранаты игрока.
    Отвечает за:
    - Визуализацию траектории броска через LineRenderer
    - Ограничение дальности броска до maxThrowDistance
    - Спавн префаба гранаты в точке броска
    Планируется: передача цели и скорости в скрипт гранаты,
    логика полёта и физики гранаты
    */
    
    [Header("Настройки гранат:")]
    [Tooltip("Максимальное кол-во гранат")]
    [SerializeField] private int maxGrenades = 2;
    private int currentGrenades;
    public int grenades => currentGrenades;
    //To do: есть баг когда гранаты летят бесконечно сделать как то фикс этого бага


    [Header("Настройки планирования:")]
    [Tooltip("Максимальная дистанция броска")]
    [SerializeField] private float maxThrowDistance = 6f;
    private Vector2 throwTarget;
    //To do: Если будет 1 рейкаст скрипт то тогда не придется высчитывать все эти лишние вычисления
    private Camera cam;
    private Vector2 mousePosition;
    //To do: невозможно сейчас убрать, требуется переработка для замены костыля на нормальное решение
    private bool grenadeInputReady = false; //To do: это был костыль для защиты от бага (если убрать этот флаг то граната будет моментально кидаться)
    private static bool isGlobalGrenadePlanning = false;
    private bool isLocalGrenagePlanning = false; 
    public static bool grenadePlanning => isGlobalGrenadePlanning;

    /*To do (предложение от нейронки) (также если эта теория верна то можно будет не использовать глобальные/локальные вариации флагов):
    Заменить isLocalGrenadePlanning и isGlobalGrenadePlanning на private static PlayerGrenadePlanning activePlanner
    Свойство isPlanning => activePlanner == this. Убирает баг с одновременным планированием у нескольких бойцов
    */


    [Header("Визуальное отображение:")]
    [Tooltip("Префаб гранаты")]
    [SerializeField] private GameObject grenadePrefab;
    private LineRenderer armorLineRenderer;


    [Header("Настройки звука:")]
    [Tooltip("Звук выдергивания чеки")] //To do: Потом в дальнейшем сделать возможность чеку обратно вставить
    [SerializeField] private AudioClip pinPullAudio;
    private AudioSource audioSource;
    


    void Start() //To do: Потом переписать скрипт
    {   
        if (isGlobalGrenadePlanning == true) isGlobalGrenadePlanning = false;
        currentGrenades = maxGrenades;
        cam = Camera.main;
        armorLineRenderer = transform.Find("Armor").GetComponent<LineRenderer>();
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {   
        if (isLocalGrenagePlanning == true)
        {
            mousePosition = cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());

            if (grenadeInputReady == false) //To do: Потом будет убираться так как это костыль
            {
                grenadeInputReady = true;
                return;
            }

            if (isGlobalGrenadePlanning == false)
            {
                isGlobalGrenadePlanning = true;
                armorLineRenderer.positionCount = 2;
                //armorLineRenderer.SetPosition(0, transform.position); //OLd code
            }

            if (isGlobalGrenadePlanning == true)
            {   
                //To do: Временное решение бага #89 (Потом после рефакторинга и переработки это решение убрать)
                armorLineRenderer.SetPosition(0, transform.position);//Tes new code
                Vector2 direction = mousePosition - (Vector2)transform.position;
                if (direction.magnitude > maxThrowDistance) mousePosition = (Vector2)transform.position + direction.normalized * maxThrowDistance;
                throwTarget = mousePosition;
                armorLineRenderer.SetPosition(1, mousePosition);
            }

            if (Mouse.current.leftButton.wasReleasedThisFrame)
            {
                ThrowGrenade();
            }
            else if (Mouse.current.rightButton.wasReleasedThisFrame)
            {
                CancelPlanning();
            }   
        }
    }

    public void HandleGrenadeInput() //Rename (точка входа ее трогать не надо)
    {   
        if (currentGrenades <= 0)
        {
            Debug.Log("PlayerGrenadePlanning: Нет гранат!");
            return;
        }

        isLocalGrenagePlanning = true;
        grenadeInputReady = false;
        StartPlanning(transform.position);
        Debug.Log($"PlayerGrenadePlanning: Боец {name} в режиме броска гранаты.");//To do: Доработать лог
    }


    void StartPlanning(Vector2 startPosition)
    {   
        //To do: Это можно потом будет в апдейт перенести
        armorLineRenderer.positionCount = 2;
        //armorLineRenderer.SetPosition(0, startPosition); //Old code
    }

    public void ThrowGrenade()
    {
        if (grenadePrefab != null) //Test new code
        {   
            currentGrenades --;
            isLocalGrenagePlanning = false;
            isGlobalGrenadePlanning = false;
            armorLineRenderer.positionCount = 0;
            
            Vector2 spawnPos = (Vector2)transform.position + ((throwTarget - (Vector2)transform.position).normalized * 0.1f);
            GameObject grenade = Instantiate(grenadePrefab, spawnPos, Quaternion.identity);    
            audioSource.PlayOneShot(pinPullAudio); //To do: Надо сделать спавн гранаты позже звука + звук играет во время паузы
            //grenade.GetComponent<PlayerGrenadeSystem>().GrenadeInitialization(throwTarget, GetComponent<Collider2D>());
            grenade.GetComponent<PlayerGrenadeSystem>().GrenadeInitialization(throwTarget); //Test new code
            Debug.Log($"PlayerGrenadePlanning: Боец {name} бросил гранату в {throwTarget}. Текущее кол-во гранат {currentGrenades}/{maxGrenades}.");
        }
    }

    public void CancelPlanning()
    {   
        isLocalGrenagePlanning = false;
        isGlobalGrenadePlanning = false;
        armorLineRenderer.positionCount = 0;
        Debug.Log($"PlayerGrenadePlanningSystem: Бросок гранаты отменён.");
    }
}
