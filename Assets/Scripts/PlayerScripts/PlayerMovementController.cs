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
    
    //Идея: можно будет позже реализовать механику многоуровневости позициионирования: то есть один боец может сидеть и друго за ним стоять что позволит обоим стрелять и не блокировать обзор
    */

    [Header("Настройки передвижения:")]
    [Tooltip("Скорость бега")]
    [SerializeField] private float runningSpeed = 1.5f; //To do: Пока не используется, будет задействоваться позже
    [Tooltip("Скорость ходьбы")]
    [SerializeField] private float walkingSpeed = 1f;
    private Rigidbody2D rb2D;


    [Header("Настройки планирования пути:")]
    [Tooltip("Минимальная дистанция для драга")]
    [SerializeField] private float minDragDistance = 0.1f;  
    [Tooltip("Минимальная дистанция от стены")]
    [SerializeField] private float minWallDistance = 0.125f;
    [Tooltip("Минимальная дистанция между точками")]
    [SerializeField] private float minPointDistance = 0.05f;
    [Tooltip("Максимальное кол-во точек пути")]
    [SerializeField] private int maxPathPoints = 500;
    //To do: Есть идея по улучшению оптимизации сделать скрипт или единый рейкаст на который будут ссылаться все экземпляры класса PlayerMovementController
    private Camera cam;
    private Vector2 mousePosition;
    private LayerMask selectableMask;
    private RaycastHit2D playerHit;
    private Vector2 leftClickPressPosition;
    private Vector2 rightClickPressPosition;
    //To do: По факту локальные версии драга и поворота несут не корректную информацию. Они являются лишь инпутом клавиш ЛКМ и ПКМ
    private bool isLocalDragging = false;
    private static bool isGlobalDragging = false;
    private bool isLocalRotating = false;
    private static bool isGlobalRotating = false;
    private bool isLocalHovered = false;
    private static bool isGlobalHovered = false;
    private List<Vector2> pathPoints = new List<Vector2>();
    private int currentPointIndex = 0;
    private LayerMask pathBlockLayer;
    private bool isPathSet = false;
    private bool isStopped = false;
    //To do: Есть предположение что нужно сделать статик глобал ховер && Позже может понадобится property isGlobalHovered
    public bool hovered => isLocalHovered;
    public bool hasPath => isPathSet;
    public bool stopped => isStopped;


    [Header("Настройки отображения:")]
    [Tooltip("UX панель")]
    [SerializeField] private GameObject uxPanel; //To do: Можно напрямую UXManager назначать вместо панели
    private UXManager uxManager;
    private SpriteRenderer hoverIndicatorSprRend;//
    private LineRenderer bodyLineRenderer;
    private LineRenderer legsLineRenderer;
    private Animator legsAnimator;


    [Header("Настройки звука:")]
    [Tooltip("Звук бега")]
    [SerializeField] private AudioClip runningSound; //To do: Пока не используется, будет задействоваться позже
    [Tooltip("Звук ходьбы")]
    [SerializeField] private AudioClip walkingSound;
    private AudioSource legsAudioSource;

    //Test new unstable code
    private PlayerVisionSystem visionSystem;



    void Start()
    {       
        //To do: Потом когда систему гранат вынесу отдельно надо сделать будет изменение пути из любой точки +когда добавляешь гранату на N точке чтобы боец подходя к ней останавливался и кидал гранату а потом как кинул продолжал путь
        if (isGlobalDragging == true) isGlobalDragging = false;
        if (isGlobalRotating == true) isGlobalRotating = false;
        rb2D = GetComponent<Rigidbody2D>(); if (rb2D == null) Debug.LogError($"PlayerMovementController: Обьект {name} компонент Rigidbody2D не найден!");
        cam = Camera.main; if (cam == null) Debug.LogError($"PlayerMovementController: Обьект {name} компонент Camera не найден!");
        selectableMask = LayerMask.GetMask("Player");
        pathBlockLayer = LayerMask.GetMask("Wall", "Obstacle");
        uxManager = uxPanel.GetComponent<UXManager>(); if (uxManager == null) Debug.LogError($"PlayerMovementController: Обьект {name} компонент UXManager не найден!");
        hoverIndicatorSprRend = transform.Find("HoverIndicator").GetComponent<SpriteRenderer>(); if (hoverIndicatorSprRend == null) Debug.LogError($"PlayerController: Обьект {name} компонент SpriteRenderer на обьекте HoverIndicator не найден!");
        bodyLineRenderer = GetComponent<LineRenderer>(); if (bodyLineRenderer == null) Debug.LogError($"PlayerMovementController: Обьект {name} компонент bodyLineRederer не найден!");
        legsLineRenderer = transform.Find("Legs").GetComponent<LineRenderer>(); if (legsLineRenderer == null) Debug.LogError($"PlayerMovementController: Обьект {name} компонент legsLineRederer не найден!");
        legsAnimator = transform.Find("Legs").GetComponent<Animator>(); if (legsAnimator == null) Debug.LogError($"PlayerMovementController: Обьект {name} компонент legsAnimator не найден!");
        legsAudioSource = transform.Find("Legs").GetComponent<AudioSource>(); if (legsAudioSource == null) Debug.LogError($"PlayerMovementController: Обьект {name} компонент legsAudioSource не найден!");
        legsAudioSource.clip = walkingSound; if (legsAudioSource.clip == null) Debug.Log($"PlayerMovementController: Обьект {name} legsAudioSource.clip не назначен!");
    
        //Test new unstable code
        visionSystem = GetComponent<PlayerVisionSystem>(); 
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
                ResumeMovement();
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
 
                    if (wallBetween.collider == null && nearWall == null && pathPoints.Count < maxPathPoints)
                    {
                        if (legsLineRenderer.positionCount == 0 || Vector2.Distance(legsLineRenderer.GetPosition(legsLineRenderer.positionCount - 1), mousePosition) > minPointDistance)
                        {   
                            isPathSet = true;
                            pathPoints.Add(mousePosition);
                            legsLineRenderer.positionCount++;
                            legsLineRenderer.SetPosition(legsLineRenderer.positionCount - 1, mousePosition); 
                        }
                    }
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
                if (isStopped == false)
                {
                    StopMovement();
                }
                else
                {
                    ResumeMovement();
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

                //To do: Это не совсем правильно, поворот должен быть в FixedUpdate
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


    private void UpdateUXIndicators() //Временный код
    {   
        /* To do:
        Исправить баг поворота индикатора за бойцом выносом в ввиде UX элемента в Canvas. 
        В игре референсе при зажатии пкм автоматом закрывается StatsIndicator. 
        Также требуется полностью вынести всю логику UX из этого скрипта в скрипт UX manager я уже пытался это сделать 
        но это привело к еще большим багам решено пока отложить но препдположительно вина в том что ховер не UX элемент а дочерний gameObject обьект бойца 
        */

        //To do: Позже переработать формулу расчета чтобы не выносить проперти драга и поворота
        //To do: В игре референсе зовер индикатор является дочеркой бойца и еще он там не поворачивается а у нас поворачивается. Получается выносить в UX нет смысла
        isGlobalHovered = isLocalDragging && isGlobalDragging == true || isLocalRotating && isGlobalRotating == true;
        isLocalHovered = isGlobalDragging == false && isGlobalRotating == false && PlayerGrenadePlanning.grenadePlanning == false && playerHit.collider != null && playerHit.collider.gameObject == gameObject;

        //To do: Попробовать сделать еще несколько похожих исполнений и попробовать одно из них вынести в UXManager
        if (isGlobalHovered == true || isLocalHovered == true)
        {
            hoverIndicatorSprRend.enabled = true;
        }
        else if (isLocalHovered == false && isGlobalDragging == false && isGlobalRotating == false)
        {
            hoverIndicatorSprRend.enabled = false;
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


    private void StopMovement()
    {
        isStopped = true;
        isPathSet = false;
        rb2D.linearVelocity = Vector2.zero;
        Debug.Log($"PlayerMovementController: Боец {name} движение остановлено.");
    }

    private void ResumeMovement() 
    {
        isStopped = false;
        isPathSet = pathPoints.Count > 0;
        Debug.Log($"PlayerMovementController: Боец {name} движение возобновлено.");
    }


    public void ClearPathPoints()
    {
        //To do: После переработки гранат их надо будет удалять из пути в этом методе
        if (pathPoints.Count == 0 && isPathSet == false && isStopped == false)
        {
            Debug.Log($"PlayerMovementController: Путь бойца {name} уже пуст, очистка невозможна.");
            return;
        }
        
        isStopped = false;
        isPathSet = false;

        if (isLocalDragging == true && isGlobalDragging == true)
        {
            isLocalDragging = false;
            isGlobalDragging = false;
        }

        if (isLocalRotating == true && isGlobalRotating == true)
        {
            isLocalRotating = false;
            isGlobalRotating = false;
        }

        legsLineRenderer.positionCount = 0;
        Debug.Log($"PlayerMovementController: Путь бойца {name} очищен. Удалено {pathPoints.Count} точек.");
        pathPoints.Clear();
    }


    void FixedUpdate()
    {   
        //To do: Если он шел по пути и по нему попали он развернулся и ответил противнику в игре референсе но у нас он пытается повернуться но не может\
        //To do: Чисто теоритически можно сделать метод поворота к цели и сделать флаги при которых FixedUpdate() не будет перетирать поворот
        //To do: Тоесть он поворачивается если цели нет он обратно идет по пути и следует приоритету FixedUpdate
        //To do: Когда добавлю метод для поворота с запоминанием вектора можно его будет использовать для фикса поворота на паузе
        if (isPathSet && pathPoints.Count > 0 && currentPointIndex < pathPoints.Count)
        {
            Vector2 currentPoint = pathPoints[currentPointIndex];
            Vector2 directionToPoint = (currentPoint - rb2D.position).normalized;
            rb2D.linearVelocity = directionToPoint * walkingSpeed;
            
            //if (isLocalRotating == false && directionToPoint != Vector2.zero) //Old stable code
            if (isLocalRotating == false && directionToPoint != Vector2.zero && visionSystem.target == null) //Test new unstable code
            {
                float angleToPoint = Mathf.Atan2(directionToPoint.y, directionToPoint.x) * Mathf.Rad2Deg;

                /* To do:
                Расчитать оптимальное максимальное значение скорость для плавного поворта,
                а позже добавить отдельную переменную которая будет скейлить эту скорость тем самым каждый боец будет уникален по статам.
                А позже будет прокачка стат через частую игру с этим бойцом.
                */
                
                //Test new unstable code
                Quaternion pointRotation = Quaternion.Euler(0, 0, angleToPoint + 90f);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, pointRotation, 360f * Time.fixedDeltaTime);
                //transform.rotation = Quaternion.Euler(0, 0, angleToPoint + 90f); //Old stable code
            }

            if (Vector2.Distance(rb2D.position, currentPoint) < 0.1f)
            {
                currentPointIndex++;
                if (currentPointIndex >= pathPoints.Count)
                {   
                    isPathSet = false;
                    rb2D.linearVelocity = Vector2.zero;
                    legsLineRenderer.positionCount = 0;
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
