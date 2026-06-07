using UnityEngine;
using UnityEngine.InputSystem;

public class CameraTest : MonoBehaviour
{
    /* Hitbox:
    Система управления камерой
    Перемещение по миру через правую кнопку мыши
    */

    [Header("Настройки камеры:")]
    [Tooltip("Скорость перемещения камеры")]
    public float moveSpeed = 5f;

    private Vector2 lastMousePosition;
    private bool isDragging = false;



    void Update()
    {
        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            isDragging = true;
            lastMousePosition = Mouse.current.position.ReadValue();
        }

        if (Mouse.current.rightButton.wasReleasedThisFrame)
        {
            isDragging = false;
        }

        if (isDragging)
        {
            Vector2 currentMousePosition = Mouse.current.position.ReadValue();
            Vector2 delta = currentMousePosition - lastMousePosition;

            transform.position -= new Vector3(delta.x, delta.y, 0) * moveSpeed * Time.deltaTime;

            lastMousePosition = currentMousePosition;
        }
    }
}
