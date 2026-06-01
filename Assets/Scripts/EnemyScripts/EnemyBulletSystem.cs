using UnityEditor.EditorTools;
using UnityEngine;

public class EnemyBulletSystem : MonoBehaviour
{   
    [Header("Настройки пули:")]
    // MoveDir добавить
    [Tooltip("Скорость пули")]
    public float speed;
    [Tooltip("Урон пули")]
    public float bulletDamage;
    [Tooltip("Время жизни пули (в секундах)")]
    public float destroyTime;  



    void Start()
    {
        Invoke("DestroyBullet", destroyTime);
    }


    void Update()
    {
        transform.Translate(Vector2.right * speed * Time.deltaTime);
    }


    void DestroyBullet()
    {
        Destroy(gameObject);
        Debug.Log($"EnemyBulletSystem: Пуля {name} удалена.");
    }


    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            other.gameObject.GetComponent<PlayerHealthSystem>().DamageUpdate(bulletDamage);
            DestroyBullet();
        }
        else if (other.CompareTag("Wall"))
        {
            DestroyBullet();
        }
    }
}
