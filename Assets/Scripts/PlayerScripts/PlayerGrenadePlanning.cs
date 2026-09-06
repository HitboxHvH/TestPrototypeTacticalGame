using UnityEngine.InputSystem;
using UnityEngine;

public class PlayerGrenadePlanning : MonoBehaviour
{
    /* Hitbox:
    Нужно сделать так чтобы инпут гранаты удалялся в очистке но это если граната будет устроенна как в игре референсе
    А нужно еще сделать 2 вида гранат осколочные и светошумовые 
    */

    [Header("Настройки:")]
    [Tooltip("Максимальное кол-во гранат")]
    [SerializeField] private int maxGrenades = 2;
    private int currentGrenades;
    public int grenades => currentGrenades;


    //Test new code
    [Tooltip("Боковое смещение")]
    [SerializeField] private float sideOffset = 0.5f;

    private Camera cam;
    private Vector2 mousePos;
    private Vector2 throwTarget;
    private LayerMask wallLayer;
    private static bool isGlobalGrenadePlanning = false;
    private bool isLocalGrenagePlanning = false; 
    public static bool grenadePlanning => isGlobalGrenadePlanning;
    private bool isGrenadeBuffered = false;

    private bool grenadeInputReady = false;//Test
    Vector2 spawnPos; //Test 


    [Header("Визуальное отображение:")]
    [Tooltip("Префаб гранаты")]
    [SerializeField] private GameObject grenadePrefab;
    private LineRenderer armorLineRenderer;


    [Header("Настройки звука:")]
    [Tooltip("Звук выдергивания чеки")] //To do: Потом в дальнейшем сделать возможность чеку обратно вставить
    [SerializeField] private AudioClip pinPullSound;
    private AudioSource audioSource;



    void Start()
    {
        currentGrenades = maxGrenades;
        cam = Camera.main; if (cam == null) Debug.LogError($"PlayerGrenadePlanning: Обьект {name} компонент 'Camera' не найден! ");
        wallLayer = LayerMask.GetMask("Wall");
        if (isGlobalGrenadePlanning == true) isGlobalGrenadePlanning = false;
        armorLineRenderer = transform.Find("Armor").GetComponent<LineRenderer>(); 
        if (armorLineRenderer == null) Debug.LogError($"PlayerGrenadePlanning: Обьект {name} комопонент 'ArmorLineRenderer' не найден!");
        audioSource = GetComponent<AudioSource>(); if (audioSource == null) Debug.LogError($"PlayerGrenadePlanning: Обьект {name} компонент 'AudioSource' не найден!");
    }

    void Update()
    {
        if (isGrenadeBuffered == true && PauseManager.paused == false)
        {
            ThrowGrenade();
        }

        //To do: Если не планируется другое поведение лучше сделать ранний выход 'return'
        if (isLocalGrenagePlanning == true)
        {   
            mousePos = cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            
            if (grenadeInputReady == false) //To do: Потом будет убираться так как это костыль
            {
                grenadeInputReady = true;
                return;
            }

            if (isGlobalGrenadePlanning == false)
            {
                isGlobalGrenadePlanning = true;
                armorLineRenderer.positionCount = 2;
            }

            if (isGlobalGrenadePlanning == true)
            {   
                //To do: Рефактор сделать нового кода
                //Test new unstable code
                Vector2 dirToMousePos = mousePos - (Vector2)transform.position;
                RaycastHit2D hitToMousePos = Physics2D.Raycast(transform.position, dirToMousePos.normalized, dirToMousePos.magnitude, wallLayer);

                if (hitToMousePos.collider == null)
                {   
                    spawnPos = transform.position; //Test
                    throwTarget = mousePos; //Test
                    armorLineRenderer.positionCount = 2;
                    armorLineRenderer.SetPosition(0, transform.position);
                    armorLineRenderer.SetPosition(1, mousePos);
                }
                else
                {
                    Vector2 rightDirection = new Vector2(dirToMousePos.y, -dirToMousePos.x).normalized;
                    RaycastHit2D hitRightPoint = Physics2D.Raycast(transform.position, rightDirection, rightDirection.magnitude, wallLayer);

                    if (hitRightPoint.collider == null)
                    {
                        Vector2 rightPoint = (Vector2)transform.position + rightDirection * sideOffset;
                        Vector2 directionRightPointToMousePos = mousePos - rightPoint;
                        RaycastHit2D hitRightPointToMousePos = Physics2D.Raycast(rightPoint, directionRightPointToMousePos.normalized, directionRightPointToMousePos.magnitude, wallLayer);

                        if (hitRightPointToMousePos.collider == null)
                        {   
                            spawnPos = rightPoint; //Test
                            throwTarget = mousePos; //Test
                            armorLineRenderer.positionCount = 3;
                            armorLineRenderer.SetPosition(0, transform.position);
                            armorLineRenderer.SetPosition(1, rightPoint);
                            armorLineRenderer.SetPosition(2, mousePos);
                        }
                    }
                    else
                    {
                        Vector2 leftDirection = new Vector2(-dirToMousePos.y, dirToMousePos.x).normalized;
                        RaycastHit2D hitLeftpoint = Physics2D.Raycast(transform.position, leftDirection, leftDirection.magnitude, wallLayer);

                        if (hitLeftpoint.collider == null)
                        {
                            Vector2 leftPoint = (Vector2)transform.position + leftDirection * sideOffset;
                            Vector2 directionLeftPointToMousePos = mousePos - leftPoint;
                            RaycastHit2D hitLeftPointToMousePos = Physics2D.Raycast(leftPoint, directionLeftPointToMousePos.normalized, directionLeftPointToMousePos.magnitude, wallLayer);

                            if (hitLeftPointToMousePos.collider == null)
                            {   
                                spawnPos = leftPoint; //Test
                                throwTarget = mousePos; //Test
                                armorLineRenderer.positionCount = 3; 
                                armorLineRenderer.SetPosition(0, transform.position);
                                armorLineRenderer.SetPosition(1, leftPoint);
                                armorLineRenderer.SetPosition(2, mousePos);
                            }
                        }
                    }
                }

                //Old stable code
                //throwTarget = mousePos; //To do: Потом переделать чтобы сбоку можно было кидать
                //To do: Вернуть потом
                //armorLineRenderer.SetPosition(0, transform.position);
                //armorLineRenderer.SetPosition(1, mousePos);
            }

            //To do: Более защищенный вариант надо сделать но пока сейчас этого хватит
            if (Mouse.current.leftButton.wasReleasedThisFrame)
            {
                ThrowGrenade();
            }
        }
    }

    public void HandleGrenadeInput() //To do: rename current name is bad
    {
        if (currentGrenades <= 0)
        {
            Debug.Log($"PlayerGrenadePlanning: Боец {name} гранат нет!");
            return;
        }

        isLocalGrenagePlanning = true;
        grenadeInputReady = false; //To do: Временное решение
        Debug.Log($"PlayerGrenadePlanning: Боец {name} в режиме броска гранаты.");//To do: Доработать лог
    }

    private void ThrowGrenade()
    {
        /* To do:
        Надо сделать метод в котором будет очищаться инпут гранаты из кэшированной isGrenadeBuffered
        вызовывать очистку при удалении пути в PlayerMovementController а также при нажатии клавишей ПКМ удалять только инпут гранаты 
        так же как в игре референсе есть получится можно будет реализовать
        */

        /* To do:
        Стоит добавить возможность потом изменить позицию инпута гранаты после не удачной попытки
        */

        if (grenadePrefab == null)
        {
            Debug.LogWarning($"PlayerGrenadePlanning: Боец {name} префаб 'grenadePrefab' не назначен. Бросок гранаты отменен без потери боезапаса. ");
            return;
        }
        
        if (PauseManager.paused == true)
        {
            isGrenadeBuffered = true;
            isLocalGrenagePlanning = false;
            Debug.Log($"PlayerGrenadeSystem: Боец {name} не может кинуть гранату во время паузы, его действие будет закешировано.");
            return;
        }

        currentGrenades --;
        if (isGrenadeBuffered == true) isGrenadeBuffered = false;
        isLocalGrenagePlanning = false; //To do: Как будто бы надо метод очистки сделать как в PlayerMovementController
        isGlobalGrenadePlanning = false;
        armorLineRenderer.positionCount = 0;
        //To do: Текущая позиция гранаты это позиция бойца если реализовывать механику броска боком как в игре референсе надо менять
        //GameObject grenade = Instantiate(grenadePrefab, transform.position, Quaternion.identity); //Old stable code
        GameObject grenade = Instantiate(grenadePrefab, spawnPos, Quaternion.identity); //Test new unstable code
        grenade.GetComponent<PlayerGrenadeSystem>().GrenadeInitialization(throwTarget);
        audioSource.PlayOneShot(pinPullSound);
        Debug.Log($"PlayerGrenadePlanning: Боец {name} бросил гранату в {throwTarget}. Текущее кол-во гранат {currentGrenades}/{maxGrenades}.");
    }
}
