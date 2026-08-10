using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    /* Hitbox:
    Система управления камерой
    Перемещение по миру через среднюю кнопку мыши
    Зум через колесо мыши
    */

    [Header("Настройки камеры:")]
    [Tooltip("Скорость перемещения камеры")]
    public float moveSpeed = 0.5f;

    [Tooltip("Скорость зума")]
    public float zoomSpeed = 1f;
    [Tooltip("Минимальный зум")]
    public float minZoom = 2f;
    [Tooltip("Максимальный зум")]
    public float maxZoom = 15f;

    private Vector2 lastMousePosition;
    private bool isDragging = false;
    private Camera cam;



    void Start()
    {   
        //To do: UI элементы скейлятся за камерой надо будет что то изменить потом
        //To do: Переписать скрипт камеры
        cam = GetComponent<Camera>();
    }


    void Update()
    {   
        //To do: сделать во время открытого UX не возможность управлять
        if (UIManager.uiOpen == true || UXManager.uxOpen == true) //Test new code
        {
            if (isDragging == true) isDragging = false;
            return; 
        }

        if (Mouse.current.middleButton.wasPressedThisFrame)
        {
            isDragging = true;
            lastMousePosition = Mouse.current.position.ReadValue();
        }

        if (Mouse.current.middleButton.wasReleasedThisFrame)
        {
            isDragging = false;
        }

        if (isDragging)
        {
            Vector2 currentMousePosition = Mouse.current.position.ReadValue();
            Vector2 delta = currentMousePosition - lastMousePosition;

            transform.position -= new Vector3(delta.x, delta.y, 0) * moveSpeed * Time.unscaledDeltaTime;

            lastMousePosition = currentMousePosition;
        }

        float scroll = Mouse.current.scroll.ReadValue().y;
        if (scroll != 0)
        {
            cam.orthographicSize -= scroll * zoomSpeed * Time.unscaledDeltaTime;
            cam.orthographicSize = Mathf.Clamp(cam.orthographicSize, minZoom, maxZoom);
        }
    }
}
