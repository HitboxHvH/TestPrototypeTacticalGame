using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    /* Hitbox:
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
    [Tooltip("Минимальное расстояние для драга")]
    public float minDragDistance = 0.1f;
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
    private GameObject stopIndicator; // Test
    private SpriteRenderer hoverIndicatorSpriteRenderer;
    private Animator legsAnimator;


    private PlayerGrenadePlanningSystem grenadePlanning;
    private bool isGrenadeMode = false;
    

    [Header("Настройки звука:")]
    [Tooltip("Звук ходьбы")]
    public AudioClip walkAudio;
    private AudioSource legsAudioSource;



    void Start()
    {   
        rb2D = GetComponent<Rigidbody2D>();
        pathBlockLayer = LayerMask.GetMask("Wall", "Obstacle");
        bodyLineRenderer = GetComponent<LineRenderer>();
        legsLineRenderer = transform.Find("Legs").GetComponent<LineRenderer>();
        uxManager = uxPanel.GetComponent<UXManager>();
        stopIndicator = uxPanel.transform.Find("StopIndicator").gameObject; // Test
        hoverIndicatorSpriteRenderer = transform.Find("HoverIndicator").GetComponent<SpriteRenderer>();
        legsAnimator = transform.Find("Legs").GetComponent<Animator>();
        grenadePlanning = GetComponent<PlayerGrenadePlanningSystem>(); //To do: пока временно потом будет менять либо убираться либо выпиливаться
        legsAudioSource = transform.Find("Legs").GetComponent<AudioSource>();
    }


    void Update()
    {
        mousePosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

        if (UXManager.uxOpen == false) 
        {
            playerHit = Physics2D.Raycast(mousePosition, Vector2.zero);
        }
        else if (UXManager.uxOpen == true && playerHit != default)
        {
            playerHit = default;
        }

        HandleLeftClick();
        HandleRightClick();
        HandleGrenadeInput(); //To do: Потом интегрировать в UX менеджер (переделать в общем)
        UpdateStopIndicator(); // To do: можно обьеденить индикаторы в 1 метод допустим UpdateUXIndicators
        UpdateHoverIndicator(); // To do: можно обьеденить индикаторы в 1 метод допустим UpdateUXIndicators
        UpdateMovementAudioAndAnimation();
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
                anyoneIsDragging = true;
                legsLineRenderer.positionCount = 1;
                legsLineRenderer.SetPosition(0, transform.position);
                Debug.Log($"PlayerController: Боец {name} начал строить путь.");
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
                    if (wallBetween.collider != null) Debug.Log("PlayerController: Путь заблокирован стеной между точками.");
 
                    Collider2D nearWall = Physics2D.OverlapCircle(mousePosition, minWallDistance, pathBlockLayer);
                    if (nearWall != null) Debug.Log("PlayerController: Слишком близко к стене.");
 
                    if (wallBetween.collider == null && nearWall == null)
                    {
                        if (legsLineRenderer.positionCount == 0 || Vector2.Distance(legsLineRenderer.GetPosition(legsLineRenderer.positionCount - 1), mousePosition) > minPointDistance)
                        {
                            legsLineRenderer.positionCount++;
                            legsLineRenderer.SetPosition(legsLineRenderer.positionCount - 1, mousePosition);
                            Debug.Log($"PlayerController: Точка пути добавлена. Всего точек: {legsLineRenderer.positionCount}.");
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
                pathPoints.Clear();
        
                for (int i = 0; i < legsLineRenderer.positionCount; i++) 
                {
                    pathPoints.Add(legsLineRenderer.GetPosition(i));
                }
        
                currentPointIndex = 0;
                isPathSet = true;
                Debug.Log($"PlayerController: Боец {name} идёт по пути из {pathPoints.Count} точек.");
            }
            else // добавить потом связующий метод в UX для отображения (Стоп индикатор потом добавить по аналогии с ховер индикатор)
            {
                if (isStopped == false)
                {
                    isStopped = true;
                    rb2D.linearVelocity = Vector2.zero;
                    isPathSet = false;
                    Debug.Log($"PlayerController: Боец {name} остановлен."); //Допилить лог
                }
                else
                {
                    isStopped = false;
                    isPathSet = true;
                    Debug.Log($"PlayerController: Боец {name} продолжает путь."); //Допилить лог
                }
            }
        }
    }

    void HandleRightClick() //Не много потом подразобраться в коде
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
                // Тяг — поворот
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
                // Клик — открываем UX
                uxManager.OpenUX();
            }
        }
    }

    void HandleGrenadeInput()
    {   
        //To do: Допилить/логи прикрутить
        if (Keyboard.current.gKey.wasPressedThisFrame && playerHit.collider != null && playerHit.collider.gameObject == gameObject)
        {   
            isGrenadeMode = true;
            grenadePlanning.StartPlanning(transform.position);
        }

        if (isGrenadeMode && Keyboard.current.gKey.isPressed)
        {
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

        if (Keyboard.current.gKey.wasReleasedThisFrame)
        {
            isGrenadeMode = false;
            grenadePlanning.CancelPlanning();
        }
    }


    void UpdateStopIndicator()
    {
        stopIndicator.SetActive(isStopped);
    }

    void UpdateHoverIndicator()
    {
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
            legsAudioSource.PlayOneShot(walkAudio);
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
        legsLineRenderer.positionCount = 0;
        Debug.Log($"PlayerController: Путь бойца {name} очищен. Удалено {pathPoints.Count} точек.");
        pathPoints.Clear(); 
    }


    void FixedUpdate()
    {
        if (isPathSet == true && pathPoints.Count > 0)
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

            //To do: Нужно работать с визуалом в Update а не в FixedUpdate иначе будут рассинхроны визуальные
            legsLineRenderer.positionCount = pathPoints.Count - currentPointIndex;
            for (int i = 0; i < legsLineRenderer.positionCount; i++)
            {
                legsLineRenderer.SetPosition(i, pathPoints[currentPointIndex + i]);
            }

            if (Vector2.Distance(rb2D.position, currentTarget) < 0.1f)
            {
                currentPointIndex++;
                if (currentPointIndex >= pathPoints.Count)
                {   
                    rb2D.linearVelocity = Vector2.zero;
                    isPathSet = false;
                    Debug.Log($"PlayerController: Боец {name} дошёл до конца пути. Удалено {pathPoints.Count} точек.");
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
