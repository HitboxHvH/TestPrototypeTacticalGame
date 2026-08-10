using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine;

public class PlayerMovementController : MonoBehaviour
{
    /* Hitbox (Переписать комментарий):
    Система управления бойцом игроком через приказы.
    Отвечает за:
    - Построение и выполнение пути движения бойца (ЛКМ тяг)
    - Остановку и возобновление движения бойца (ЛКМ клик)
    - Поворот бойца (ПКМ тяг)
    - Открытие UX-панели управления бойцом (ПКМ клик)
    - Визуальную обратную связь при наведении курсора
    - Анимацию и звук ходьбы в зависимости от состояния движения
    Планируется: продление пути из любой точки,
    To do: Сделать механику построения пути через объект, который идет за мышью во время планирования (так можно будет избежать баг с некорректным исчезновением пути)
    To do: Потом сделать так чтобы во время движению по пути он останавливался и перезаряжался. Но если он будет в режиме перебежки он будет делать это на ходу.
    To do: Сделать комбинацию клавиш для перебежки shift + drag(пути) по аналогии с ctrl + drag(поворота) из дор кикерса. Комбинация очень удачная должна быть удобной
    */

    [Header("Настройки передвижения:")]
    [Tooltip("Скорость передвижения")]
    [SerializeField] private float moveSpeed = 1f; //Сделать 2 разные скорости. Одну для ходьбы другую для бега
    private Rigidbody2D rb2D;


    [Header("Настройки планирования пути:")]
    [Tooltip("Минимальная дистанция для драга")]
    [SerializeField] private float minDragDistance = 0.1f;  
    [Tooltip("Минимальная дистанция от стены")]
    [SerializeField] private float minWallDistance = 0.125f;
    [Tooltip("Минимальная дистанция между точками")]
    [SerializeField] private float minPointDistance = 0.05f;
    [Tooltip("Максимальное кол-во точек пути")] //Test new unstable code
    [SerializeField] private int maxPathPoints = 500; //Test new unstable code
    //To do: Есть идея по улучшению оптимизации сделать скрипт или единый рейкаст на который будут ссылаться все экземпляры класса PlayerMovementController
    private Camera cam;
    private Vector2 mousePosition;
    private LayerMask selectableMask; //Test new code(потом SerializeField добавить для отображения в инспекторе)
    private RaycastHit2D playerHit;
    private Vector2 leftClickPressPosition;
    private Vector2 rightClickPressPosition;
    private bool isLocalDragging = false;
    private static bool isGlobalDragging = false;
    private bool isLocalRotating = false;
    private static bool isGlobalRotating = false;
    private List<Vector2> pathPoints = new List<Vector2>();
    private int currentPointIndex = 0;
    private LayerMask pathBlockLayer;
    private bool isPathSet = false;
    public bool hasPath => isPathSet;


    //Test new unstable code
    private bool isLocalHovered = false;
    private static bool isGlobalHovered = false;
    //public bool isHovered => isLocalHovered; //Test new unstable code




    [Header("Настройки отображения:")]
    [Tooltip("UX панель")]
    [SerializeField] private GameObject uxPanel;
    private UXManager uxManager;
    private SpriteRenderer indicatorSpriteRenderer;//To do: Можно добавить потом приписку Hover
    private LineRenderer bodyLineRenderer;
    private LineRenderer legsLineRenderer;
    private Animator legsAnimator;


    [Header("Настройки звука:")]
    [Tooltip("Звук ходьбы")]
    [SerializeField] private AudioClip walkAudio;
    private AudioSource legsAudioSource;



    void Start()
    {       
        //To do: Потом когда систему гранат вынесу отдельно надо сделать будет изменение пути из любой точки +когда добавляешь гранату на N точке чтобы боец подходя к ней останавливался и кидал гранату а потом как кинул продолжал путь
        if (isGlobalDragging == true) isGlobalDragging = false; //To do: Если потом будет механика спавна бойцов она может поломать логику
        if (isGlobalRotating == true) isGlobalRotating = false; //To do: Если потом будет механика спавна бойцов она может поломать логику
        rb2D = GetComponent<Rigidbody2D>(); if (rb2D == null) Debug.LogError($"PlayerMovementController: Обьект {name} компонент Rigidbody2D не найден!");
        cam = Camera.main; if (cam == null) Debug.LogError($"PlayerMovementController: Обьект {name} компонент Camera не найден!");
        selectableMask = LayerMask.GetMask("Player");
        pathBlockLayer = LayerMask.GetMask("Wall", "Obstacle");
        uxManager = uxPanel.GetComponent<UXManager>(); if (uxManager == null) Debug.LogError($"PlayerMovementController: Обьект {name} компонент UXManager не найден!");
        indicatorSpriteRenderer = transform.Find("HoverIndicator").GetComponent<SpriteRenderer>(); if (indicatorSpriteRenderer == null) Debug.LogError($"PlayerController: Обьект {name} компонент SpriteRenderer на обьекте HoverIndicator не найден!");
        bodyLineRenderer = GetComponent<LineRenderer>(); if (bodyLineRenderer == null) Debug.LogError($"PlayerMovementController: Обьект {name} компонент bodyLineRederer не найден!");
        legsLineRenderer = transform.Find("Legs").GetComponent<LineRenderer>(); if (legsLineRenderer == null) Debug.LogError($"PlayerMovementController: Обьект {name} компонент legsLineRederer не найден!");
        legsAnimator = transform.Find("Legs").GetComponent<Animator>(); if (legsAnimator == null) Debug.LogError($"PlayerMovementController: Обьект {name} компонент legsAnimator не найден!");
        legsAudioSource = transform.Find("Legs").GetComponent<AudioSource>(); if (legsAudioSource == null) Debug.LogError($"PlayerMovementController: Обьект {name} компонент legsAudioSource не найден!");
        legsAudioSource.clip = walkAudio; if (legsAudioSource.clip == null) Debug.Log($"PlayerMovementController: Обьект {name} legsAudioSource.clip не назначен!");
    }


    void Update()
    {   
        //To do: Дополнение к нижесказанной идее. Сделать 1 скрипт управляющий и сделать так чтобы он вычислял данные первый в Update а его потребители получали данные и использовали их позже допустим в  LateUpdate 
        //To do: Сейчас каждый экземпляр PlayerMovementController имеет свой Raycast. В идеале должен быть 1 глобальный рейкаст на который будут ссылаться все экземпляры (Не критично чуть позже будет доработано)
        if (PlayerGrenadePlanning.grenadePlanning == false) mousePosition = cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        if (UXManager.uxOpen == false && UIManager.uiOpen == false) playerHit = Physics2D.Raycast(mousePosition, Vector2.zero, Mathf.Infinity, selectableMask);
        else if (playerHit != default && UXManager.uxOpen == true || playerHit != default && UIManager.uiOpen == true) playerHit = default;
    
        HandleLeftClick();
        HandleRightClick();
        UpdateUXIndicators();
        UpdateMovementAudioAndAnimation();
        UpdateLegsLineRenderer();
    }


    private void HandleLeftClick()
    {   
        if (Mouse.current.leftButton.wasPressedThisFrame && isGlobalRotating == false && PlayerGrenadePlanning.grenadePlanning == false && playerHit.collider != null && playerHit.collider.gameObject == gameObject)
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
                Debug.Log($"PlayerMovementController: Боец {name} начал строить путь.");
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
                        //To do: Потом стоит сделать так чтобы лог 1 раз воспроизвелся и все чтобы не было спама
                        if (pathPoints.Count >= maxPathPoints)
                        {
                            Debug.Log($"PlayerMovementController: Боец {name} достиг лимита точек пути ({maxPathPoints}), точка не добавлена.");
                        }
                        else if (legsLineRenderer.positionCount == 0 || Vector2.Distance(legsLineRenderer.GetPosition(legsLineRenderer.positionCount - 1), mousePosition) > minPointDistance)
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
                    Debug.Log("PlayerMovementController: Курсор на стене, точка не добавлена."); 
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
                Debug.Log($"PlayerMovementController: Боец {name} идёт по пути из {pathPoints.Count} точек.");
            }
            else
            {   
                if (uxManager.stopped == false)
                {   
                    rb2D.linearVelocity = Vector2.zero;
                    isPathSet = false;
                    uxManager.OpenStopIndicator();
                    Debug.Log($"PlayerMovementController: Боец {name} остановлен.");
                }
                else
                {
                    isPathSet = pathPoints.Count > 0;
                    uxManager.CloseStopIndicator();
                    Debug.Log($"PlayerMovementController: Боец {name} продолжает путь.");
                }
            }
        }
    }

    private void HandleRightClick()
    {
        if (Mouse.current.rightButton.wasPressedThisFrame && isGlobalDragging == false && PlayerGrenadePlanning.grenadePlanning == false && playerHit.collider != null && playerHit.collider.gameObject == gameObject)
        {
            rightClickPressPosition = mousePosition;
            isLocalRotating = true;
        }

        //To do: Есть баг когда во время смерти бойца держать поворот то другие бойцы не реагируют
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
                bodyLineRenderer.SetPosition(0, transform.position);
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


    private void UpdateUXIndicators()
    {   
        //To do: в игре референсе при зажатии пкм автоматом закрывается StatsIndicator
        //To do (low): Требуется полностью вынести всю логику UX из этого скрипта в скрипт UX manager 
        //To do: Есть баг когда индикатор поворачивается за бойцом
        isGlobalHovered = isLocalDragging && isGlobalDragging == true || isLocalRotating && isGlobalRotating == true;
        isLocalHovered = isGlobalDragging == false && isGlobalRotating == false && PlayerGrenadePlanning.grenadePlanning == false && playerHit.collider != null && playerHit.collider.gameObject == gameObject;
        
        //Old stable code
        if (isGlobalHovered == true || isLocalHovered == true)
        {
            if (isLocalHovered == true) uxManager.OpenStatsIndicator();
            else uxManager.CloseStatsIndicator(); //To do: Костыльное решение потом заменить при рефакторинге
            indicatorSpriteRenderer.enabled = true;
        }
        else if (isLocalHovered == false && isGlobalDragging == false && isGlobalRotating == false)
        {
            uxManager.CloseStatsIndicator();
            indicatorSpriteRenderer.enabled = false;
        }
    }

    private void UpdateMovementAudioAndAnimation()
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

    private void UpdateLegsLineRenderer()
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
        //To do: Если один боец умрет во время планирования другого бойца произойдет не большой визуальный баг
        if (pathPoints.Count == 0 && isPathSet == false)
        {
            Debug.Log($"PlayerMovementController: Путь бойца {name} уже пуст, очистка невозможна.");
            return;
        }

        isPathSet = false;
        isGlobalDragging = false;
        //To do: даже учитывая данный фикс при зажатом пкм взаимодействовать с другими бойцами нельзя (В игре рефернсе такой проблемы нету)
        //To do: Временные затычки для фикса бага (позже надо разобраться в причине и исправить этот участок кода)
        isLocalRotating = false; //Test unstable code
        isGlobalRotating = false; //Test unstable code
        legsLineRenderer.positionCount = 0;
        Debug.Log($"PlayerMovementController: Путь бойца {name} очищен. Удалено {pathPoints.Count} точек.");
        pathPoints.Clear(); 
    }


    void FixedUpdate()
    {   
        //To do: Сделать приоритет системы прицеливания над системой поворота во время движения
        //To do: Сделать плавный доворот через RotateTowards вместо мгновенного snap (сейчас может дёргаться при резких углах)
        if (isPathSet && pathPoints.Count > 0 && currentPointIndex < pathPoints.Count)
        {
            Vector2 currentTarget = pathPoints[currentPointIndex];
            Vector2 direction = (currentTarget - rb2D.position).normalized;
            rb2D.linearVelocity = direction * moveSpeed;

            Vector2 directionToTarget = currentTarget - rb2D.position;
            if (isLocalRotating == false && directionToTarget != Vector2.zero)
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
                    Debug.Log($"PlayerMovementController: Боец {name} дошёл до конца пути. Удалено {pathPoints.Count} точек.");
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
