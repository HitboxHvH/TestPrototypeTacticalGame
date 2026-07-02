using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    /* Hitbox:
    Переписать систему управления бойцом есть много не особо гуд решений нужно будет переработать (но не сейчас ближе к 3 этапу)
    Система управления бойцом игроком через приказы.
    Отвечает за:
    - Построение и выполнение пути движения бойца (ЛКМ тяг)
    - Остановку и возобновление движения бойца (ЛКМ клик)
    - Поворот бойца (ПКМ тяг)
    - Открытие UX-панели управления бойцом (ПКМ клик)
    - Визуальную обратную связь при наведении курсора
    - Анимацию и звук ходьбы в зависимости от состояния движения
    Планируется: продление пути из любой точки, 
    немедленное движение во время построения пути
    */

    [Header("Настройки передвижения:")]
    [Tooltip("Скорость передвижения")]
    public float moveSpeed = 1f;
    private bool isPathSet = false;
    private Rigidbody2D rb2D;


    [Header("Настройки построения пути:")] 
    [Tooltip("Минимальное расстояние между точками")]
    public float minPointDistance = 0.05f;
    [Tooltip("Минимальное расстояние до стены")]
    public float minWallDistance = 0.115f;
    private List<Vector2> pathPoints = new List<Vector2>();
    private int currentPointIndex = 0;
    private float minDragDistance = 0.1f;
    private Vector2 leftClickPressPosition;
    private Vector2 rightClickPressPosition;
    private static bool anyoneIsDragging = false;
    private bool isDragging = false;
    private bool isStopped = false;
    private LayerMask pathBlockLayer;
    private LineRenderer bodyLineRenderer;
    private LineRenderer legsLineRenderer;
    private bool isRotating = false;
    private Vector2 mousePosition;
    private RaycastHit2D playerHit;


    [Header("Настройки отображения:")]
    [Tooltip("UX панель")]
    public GameObject uxPanel;
    private UXManager uxManager;
    private GameObject stopIndicator;
    private SpriteRenderer hoverIndicatorSpriteRenderer;
    private Animator legsAnimator;

    private Camera cam; // Test

    private PlayerGrenadePlanningSystem grenadePlanning;
    private bool grenadeInputReady = false;
    private bool isGrenadeMode = false; //To do: скорее всего надо сделать локальной в методе
    

    [Header("Настройки звука:")]
    [Tooltip("Звук ходьбы")]
    public AudioClip walkAudio;
    private AudioSource legsAudioSource;



    void Start()
    {   
        //To do: S2 — добавить null-проверки на transform.Find или перейти на SerializeField
        rb2D = GetComponent<Rigidbody2D>();
        if (anyoneIsDragging == true) anyoneIsDragging = false; //To do: Если потом будет механика спавна бойцов она может поломать логику
        pathBlockLayer = LayerMask.GetMask("Wall", "Obstacle");
        bodyLineRenderer = GetComponent<LineRenderer>();
        legsLineRenderer = transform.Find("Legs").GetComponent<LineRenderer>();
        uxManager = uxPanel.GetComponent<UXManager>();
        stopIndicator = uxPanel.transform.Find("StopIndicator").gameObject;
        hoverIndicatorSpriteRenderer = transform.Find("HoverIndicator").GetComponent<SpriteRenderer>();
        legsAnimator = transform.Find("Legs").GetComponent<Animator>();
        cam = Camera.main; // Test
        grenadePlanning = GetComponent<PlayerGrenadePlanningSystem>(); //To do: пока временно потом будет менять либо убираться либо выпиливаться
        legsAudioSource = transform.Find("Legs").GetComponent<AudioSource>();
        legsAudioSource.clip = walkAudio;
    }


    void Update()
    {
        mousePosition = cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        if (UXManager.uxOpen == false) playerHit = Physics2D.Raycast(mousePosition, Vector2.zero);
        else if (UXManager.uxOpen == true && playerHit != default) playerHit = default;
    
        HandleLeftClick();
        HandleRightClick();
        UpdateGrenadeInput(); //To do: Потом интегрировать в UX менеджер (переделать в общем)
        UpdateUXIndicators();
        UpdateMovementAudioAndAnimation();

        //To do: Потом можно будет вынести весь лишний код апдейта в метод(я про обновление позиции мыши рейкаста и лайнрендера)
        //To do: В теор можно потом в отдельный метод вынести UpdateLegsLineRenderer()
        //To do: Сделать так чтобы участок пути не удалялся пока его полностью не пройдешь или сделать чтобы путь рисовался более корректно
        //To do: Сделать механику построения пути через обьект который идет за мышью во время планирования так можно будет избежать баг с некорректным исчезновением пути

        if (isPathSet && pathPoints.Count > 0 && currentPointIndex < pathPoints.Count)
        {
            int pointsToDraw = pathPoints.Count - currentPointIndex + 1;
            legsLineRenderer.positionCount = pointsToDraw;
            legsLineRenderer.SetPosition(0, transform.position);

            for (int i = 1; i < pointsToDraw; i++)
            {
                legsLineRenderer.SetPosition(i, pathPoints[currentPointIndex + i - 1]);
            }
        }
    }


    void HandleLeftClick()
    {   
        if (Mouse.current.leftButton.wasPressedThisFrame && playerHit.collider != null && playerHit.collider.gameObject == gameObject)
        {   
            leftClickPressPosition = mousePosition;
            isDragging = true;
        }
 
        if (isDragging == true)
        {
            if (anyoneIsDragging == false && Vector2.Distance(mousePosition, leftClickPressPosition) > minDragDistance)
            {   
                pathPoints.Clear();
                legsLineRenderer.positionCount = 0;
                currentPointIndex = 0;
                anyoneIsDragging = true;
                legsLineRenderer.positionCount = 1;
                legsLineRenderer.SetPosition(0, transform.position);
                //Debug.Log($"PlayerController: Боец {name} начал строить путь.");
            }
 
            if (anyoneIsDragging == true)
            {
                RaycastHit2D wallHit = Physics2D.Raycast(mousePosition, Vector2.zero, 0f, pathBlockLayer);
 
                if (wallHit.collider == null)
                {
                    Vector2 lastPoint = legsLineRenderer.positionCount > 1 ? (Vector2)legsLineRenderer.GetPosition(legsLineRenderer.positionCount - 1) : rb2D.position;
                    Vector2 directionToMouse = (mousePosition - lastPoint).normalized;
                    float distanceToMouse = Vector2.Distance(lastPoint, mousePosition);
 
                    RaycastHit2D wallBetween = Physics2D.Raycast(lastPoint, directionToMouse, distanceToMouse, pathBlockLayer);
                    Collider2D nearWall = Physics2D.OverlapCircle(mousePosition, minWallDistance, pathBlockLayer);
 
                    if (wallBetween.collider == null && nearWall == null)
                    {
                        if (legsLineRenderer.positionCount == 0 || Vector2.Distance(legsLineRenderer.GetPosition(legsLineRenderer.positionCount - 1), mousePosition) > minPointDistance)
                        {
                            legsLineRenderer.positionCount++;
                            legsLineRenderer.SetPosition(legsLineRenderer.positionCount - 1, mousePosition);
                            pathPoints.Add(mousePosition);
                            isPathSet = true;    
                        }
                    }
                }
                else
                {
                    Debug.Log("PlayerController: Курсор на стене, точка не добавлена.");
                }
            }
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame && isDragging == true)
        {
            isDragging = false;

            if (anyoneIsDragging == true)
            {
                anyoneIsDragging = false;
                isStopped = false;
                isPathSet = true;
                Debug.Log($"PlayerController: Боец {name} идёт по пути из {pathPoints.Count} точек.");
            }
            else 
            {
                if (isStopped == false)
                {
                    isStopped = true;
                    rb2D.linearVelocity = Vector2.zero;
                    isPathSet = false;
                    Debug.Log($"PlayerController: Боец {name} остановлен.");
                }
                else
                {
                    isStopped = false;
                    isPathSet = true;
                    Debug.Log($"PlayerController: Боец {name} продолжает путь.");
                }
            }
        }
    }

    void HandleRightClick()
    {   
        if (Mouse.current.rightButton.wasPressedThisFrame && playerHit.collider != null && playerHit.collider.gameObject == gameObject && UXManager.uxOpen == false)
        {
            rightClickPressPosition = mousePosition;
            isRotating = true;
        }
 
        if (isRotating == true)
        {
            if (anyoneIsDragging == false && Vector2.Distance(mousePosition, rightClickPressPosition) > minDragDistance)
            {
                anyoneIsDragging = true;
                bodyLineRenderer.positionCount = 2;
                bodyLineRenderer.SetPosition(0, transform.position);
            }
 
            if (anyoneIsDragging == true)
            {
                bodyLineRenderer.SetPosition(1, mousePosition);
            }
        }
 
        if (Mouse.current.rightButton.wasReleasedThisFrame && isRotating == true)
        {
            isRotating = false;
 
            if (anyoneIsDragging == true)
            {
                anyoneIsDragging = false;
                bodyLineRenderer.positionCount = 0;
 
                Vector2 direction = mousePosition - (Vector2)transform.position;
                if (direction != Vector2.zero)
                {
                    float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                    transform.rotation = Quaternion.Euler(0, 0, angle + 90f);
                }
            }
            else
            {
                uxManager.OpenUX();
            }
        }
    }

    // ########################################
    public void HandleGrenadeInput()//To do: Чуть позже допилить
    {   
        isGrenadeMode = true;
        grenadeInputReady = false;
        grenadePlanning.StartPlanning(transform.position);
        Debug.Log($"PlayerController: Боец {name} в режиме броска гранаты.");
    }

    void UpdateGrenadeInput()
    {   
        if (isGrenadeMode == false) return;

        if (grenadeInputReady == false)
        {
            grenadeInputReady = true;
            return;
        }

        grenadePlanning.UpdatePlanning(mousePosition);

        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            isGrenadeMode = false;
            grenadePlanning.ThrowGrenade();
        }

        if (Mouse.current.rightButton.wasReleasedThisFrame)
        {
            isGrenadeMode = false;
            grenadePlanning.CancelPlanning();
        }
    }
    // ##########################################


    void UpdateUXIndicators()
    {   
        if (isStopped == true && stopIndicator.activeSelf == false)
        {
            stopIndicator.SetActive(true);
        }
        else if (isStopped == false && stopIndicator.activeSelf == true)
        {
            stopIndicator.SetActive(false);
        }


        bool isHovered = isDragging == false && anyoneIsDragging == false && playerHit.collider != null && playerHit.collider.gameObject == gameObject;

        //To do: Сделать так чтобы индикатор во время поворота на бойце работал а на других бойцах не работал
        if (isHovered == true && hoverIndicatorSpriteRenderer.enabled == false)
        {   
            hoverIndicatorSpriteRenderer.enabled = true;
        }
        else if (isHovered == false && hoverIndicatorSpriteRenderer.enabled == true)
        {
            hoverIndicatorSpriteRenderer.enabled = false;
        }
    }

    void UpdateMovementAudioAndAnimation()
    {
        bool isMoving = isPathSet == true && rb2D.linearVelocity.magnitude > 0.1f && PauseManager.paused == false;
        legsAnimator.SetBool("IsWalking", isMoving);

        if (isMoving == true && legsAudioSource.isPlaying == false)
        {
            legsAudioSource.Play();
        }
        else if (isMoving == false && legsAudioSource.isPlaying == true)
        {
            legsAudioSource.Stop();
        }
    }


    public void ClearPathPoints()
    {      
        if (pathPoints.Count == 0 && isPathSet == false)
        {
            Debug.Log($"PlayerController: Путь бойца {name} уже пуст, очистка невозможна.");
            return;
        }

        isPathSet = false;
        isDragging = false;
        anyoneIsDragging = false;
        legsLineRenderer.positionCount = 0;
        Debug.Log($"PlayerController: Путь бойца {name} очищен. Удалено {pathPoints.Count} точек.");
        pathPoints.Clear(); 
    }


    void FixedUpdate()
    {   
        if (isPathSet && pathPoints.Count > 0 && currentPointIndex < pathPoints.Count)
        {
            Vector2 currentTarget = pathPoints[currentPointIndex];
            Vector2 direction = (currentTarget - rb2D.position).normalized;
            rb2D.linearVelocity = direction * moveSpeed;

            Vector2 directionToTarget = currentTarget - rb2D.position;
            if (directionToTarget != Vector2.zero)
            {
                float angle = Mathf.Atan2(directionToTarget.y, directionToTarget.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.Euler(0, 0, angle + 90f);
            }

            if (Vector2.Distance(rb2D.position, currentTarget) < 0.1f)
            {
                currentPointIndex++;
                if (currentPointIndex >= pathPoints.Count)
                {   
                    //To do: Когда боец практически дошел и если продолжить строить путь он остановится
                    rb2D.linearVelocity = Vector2.zero;
                    anyoneIsDragging = false; // TEst
                    isPathSet = false;
                    //Debug.Log($"PlayerController: Боец {name} дошёл до конца пути. Удалено {pathPoints.Count} точек.");
                    pathPoints.Clear();
                }
            }
        }
        else
        {
            rb2D.linearVelocity = Vector2.zero;
        }
    }
}
