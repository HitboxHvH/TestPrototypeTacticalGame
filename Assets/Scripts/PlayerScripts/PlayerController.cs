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
    - Сделать механику построения пути через объект, который идет за мышью во время планирования (так можно будет избежать баг с некорректным исчезновением пути)
    */

    [Header("Настройки передвижения:")]
    [Tooltip("Скорость передвижения")]
    public float moveSpeed = 1f;
    private Rigidbody2D rb2D;
    private List<Vector2> pathPoints = new List<Vector2>();
    private int currentPointIndex = 0;
    private bool isPathSet = false;


    private Camera cam;
    private Vector2 mousePosition;
    private RaycastHit2D playerHit;
    private LayerMask pathBlockLayer;
    private Vector2 leftClickPressPosition;
    private Vector2 rightClickPressPosition;
    private float minPointDistance = 0.05f;
    private float minWallDistance = 0.125f;
    private float minDragDistance = 0.1f;
    private static bool isGlobalDragging = false; 
    private bool isLocalDragging = false;
    private static bool isGlobalRotating = false;
    private bool isLocalRotating = false;


    //To do: В теор по идее можно сделать отдельным скриптом это
    private PlayerGrenadePlanningSystem grenadePlanning;
    private bool grenadeInputReady = false;
    //private bool isGrenadeMode = false; //To do: Сделать потом локальный и глобальный(статик) флаги
    private bool isGrenadeMode = false;
    private static bool isGlobalGrenadeMode = false; //Test new code


    [Header("Настройки отображения:")]
    [Tooltip("UX панель")]
    public GameObject uxPanel;
    private UXManager uxManager;
    private SpriteRenderer indicatorSpriteRenderer;
    private LineRenderer bodyLineRenderer;
    private LineRenderer legsLineRenderer;
    private Animator legsAnimator;


    [Header("Настройки звука:")]
    [Tooltip("Звук ходьбы")]
    public AudioClip walkAudio;
    private AudioSource legsAudioSource;



    void Start()
    {       
        //To do: Потом когда систему гранат вынесу отдельно надо сделать будет изменение пути из любой точки +когда добавляешь гранату на N точке чтобы боец подходя к ней останавливался и кидал гранату а потом как кинул продолжал путь
        if (isGlobalDragging == true) isGlobalDragging = false; //To do: Если потом будет механика спавна бойцов она может поломать логику
        if (isGlobalRotating == true) isGlobalRotating = false; //To do: Если потом будет механика спавна бойцов она может поломать логику
        rb2D = GetComponent<Rigidbody2D>(); if (rb2D == null) Debug.LogError($"PlayerController: Компонент Rigidbody2D не найден!");
        cam = Camera.main; if (cam == null) Debug.LogError($"PlayerController: Компонент Camera не найден!");
        pathBlockLayer = LayerMask.GetMask("Wall", "Obstacle");
        grenadePlanning = GetComponent<PlayerGrenadePlanningSystem>(); if (grenadePlanning == null) Debug.LogError($"PlayerController: Компонент PlayerGrenadePlanningSystem не найден!");  //To do: пока временно потом будет менять либо убираться либо выпиливаться
        uxManager = uxPanel.GetComponent<UXManager>(); if (uxManager == null) Debug.LogError($"PlayerController: Компонент UXManager не найден!");
        indicatorSpriteRenderer = transform.Find("HoverIndicator").GetComponent<SpriteRenderer>(); if (indicatorSpriteRenderer == null) Debug.LogError($"PlayerController: Компонент SpriteRenderer на обьекте HoverIndicator не найден!");
        bodyLineRenderer = GetComponent<LineRenderer>(); if (bodyLineRenderer == null) Debug.LogError($"PlayerController: Компонент bodyLineRederer не найден!");
        legsLineRenderer = transform.Find("Legs").GetComponent<LineRenderer>(); if (legsLineRenderer == null) Debug.LogError($"PlayerController: Компонент legsLineRederer не найден!");
        legsAnimator = transform.Find("Legs").GetComponent<Animator>(); if (legsAnimator == null) Debug.LogError($"PlayerController: Компонент legsAnimator не найден!");
        legsAudioSource = transform.Find("Legs").GetComponent<AudioSource>(); if (legsAudioSource == null) Debug.LogError($"PlayerController: Компонент legsAudioSource не найден!");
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
        UpdateLegsLineRenderer();    
    }


    void HandleLeftClick()
    {   
        //if (Mouse.current.leftButton.wasPressedThisFrame && isGlobalRotating == false && playerHit.collider != null && playerHit.collider.gameObject == gameObject) //Old code
        if (Mouse.current.leftButton.wasPressedThisFrame && isGlobalRotating == false && isGlobalGrenadeMode == false && playerHit.collider != null && playerHit.collider.gameObject == gameObject)
        {   
            leftClickPressPosition = mousePosition;
            isLocalDragging = true;
        }

        if (isLocalDragging == true)
        {
            if (isGlobalDragging == false && Vector2.Distance(mousePosition, leftClickPressPosition) > minDragDistance)
            {   
                isGlobalDragging = true;
                pathPoints.Clear();
                currentPointIndex = 0;
                uxManager.CloseStopIndicator();
                legsLineRenderer.positionCount = 1;
                legsLineRenderer.SetPosition(0, transform.position);
                Debug.Log($"PlayerController: Боец {name} начал строить путь.");
            }
 
            if (isGlobalDragging == true)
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
                            isPathSet = true;
                            pathPoints.Add(mousePosition);
                            legsLineRenderer.positionCount++;
                            legsLineRenderer.SetPosition(legsLineRenderer.positionCount - 1, mousePosition);
                            //Тут лога не хватает надо дополнить   
                        }
                    }
                }
                else
                {
                    Debug.Log("PlayerController: Курсор на стене, точка не добавлена.");
                }
            }
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame && isLocalDragging == true)
        {   
            isLocalDragging = false;
        
            if (isGlobalDragging == true)
            {
                isGlobalDragging = false;
                isPathSet = true;
                Debug.Log($"PlayerController: Боец {name} идёт по пути из {pathPoints.Count} точек.");
            }
            else
            {
                if (uxManager.stopped == false)
                {   
                    rb2D.linearVelocity = Vector2.zero;
                    isPathSet = false;
                    uxManager.OpenStopIndicator();
                    Debug.Log($"PlayerController: Боец {name} остановлен isPathSet: {isPathSet}.");
                }
                else
                {
                    isPathSet = pathPoints.Count > 0;
                    uxManager.CloseStopIndicator();
                    Debug.Log($"PlayerController: Боец {name} продолжает путь isPathSet: {isPathSet}.");
                }
            }
        }
    }

    void HandleRightClick()
    {
        //if (Mouse.current.rightButton.wasPressedThisFrame && isGlobalDragging == false && playerHit.collider != null && playerHit.collider.gameObject == gameObject) //Old code
        if (Mouse.current.rightButton.wasPressedThisFrame && isGlobalDragging == false && isGlobalGrenadeMode == false && playerHit.collider != null && playerHit.collider.gameObject == gameObject)
        {
            rightClickPressPosition = mousePosition;
            isLocalRotating = true;
        }

        //To do: Боец поворачивается во время паузы хотя не должен
        if (isLocalRotating == true)
        {
            if (isGlobalRotating == false && Vector2.Distance(mousePosition, rightClickPressPosition) > minDragDistance)
            {
                isGlobalRotating = true;
                bodyLineRenderer.positionCount = 2;
                bodyLineRenderer.SetPosition(0, transform.position);
            }

            if (isGlobalRotating == true)
            {
                bodyLineRenderer.SetPosition(1, mousePosition);

                Vector2 direction = mousePosition - (Vector2)transform.position;
                if (direction != Vector2.zero)
                {
                    float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                    transform.rotation = Quaternion.Euler(0, 0, angle + 90f);
                }
            }
        }
 
        if (Mouse.current.rightButton.wasReleasedThisFrame && isLocalRotating == true)
        {
            isLocalRotating = false;

            if (isGlobalRotating == true)
            {
                isGlobalRotating = false;
                bodyLineRenderer.positionCount = 0;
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
        isGlobalGrenadeMode = true; //Test new code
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
            isGlobalGrenadeMode = false; //Test new code
            grenadePlanning.ThrowGrenade();
        }

        if (Mouse.current.rightButton.wasReleasedThisFrame)
        {
            isGrenadeMode = false;
            isGlobalGrenadeMode = false; //Test new code
            grenadePlanning.CancelPlanning();
        }
    }
    // ##########################################


    void UpdateUXIndicators()
    {   
        //bool isHovered = isGlobalDragging == false && isGlobalRotating == false && playerHit.collider != null && playerHit.collider.gameObject == gameObject;//Old code
        bool isHovered = isGlobalDragging == false && isGlobalRotating == false && isGlobalGrenadeMode == false && playerHit.collider != null && playerHit.collider.gameObject == gameObject; //Test new code

        //To do: Сделать так чтобы индикатор во время поворота на бойце работал а на других бойцах не работал
        if (isHovered == true && indicatorSpriteRenderer.enabled == false)
        {   
            indicatorSpriteRenderer.enabled = true;
        }
        else if (isHovered == false && indicatorSpriteRenderer.enabled == true)
        {
            indicatorSpriteRenderer.enabled = false;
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

    void UpdateLegsLineRenderer()
    {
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


    public void ClearPathPoints()
    {      
        if (pathPoints.Count == 0 && isPathSet == false)
        {
            Debug.Log($"PlayerController: Путь бойца {name} уже пуст, очистка невозможна.");
            return;
        }

        isPathSet = false;
        isGlobalDragging = false; 
        //To do: Добавить сброс поворота как будто бы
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
                    rb2D.linearVelocity = Vector2.zero; 
                    isPathSet = false;
                    Debug.Log($"PlayerController: Боец {name} дошёл до конца пути. Удалено {pathPoints.Count} точек.");
                    pathPoints.Clear();
                    currentPointIndex = 0;
                }
            }
        }
        else
        {
            rb2D.linearVelocity = Vector2.zero;
        }
    }
}
