using UnityEngine;

public class TriggerScript : MonoBehaviour
{   
    /* Hitbox:
    Временный!!
    Тестовый триггер скрипт пока временно до момента появления нормальной системы видимости как у игры референса
    */

    [Header("Настройки")]
    public GameObject targetObject;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {   
            targetObject.SetActive(true);
            Debug.Log($"[TriggerLogger] Player entered trigger '{gameObject.name}' at {Time.time:F2}s");
            Destroy(gameObject); //Test new code
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log($"[TriggerLogger] Player exited trigger '{gameObject.name}' at {Time.time:F2}s");
        }
    }
}
