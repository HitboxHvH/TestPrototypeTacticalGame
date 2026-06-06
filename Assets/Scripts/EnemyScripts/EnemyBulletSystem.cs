using UnityEngine;

public class EnemyBulletSystem : MonoBehaviour
{   
    /* Hitbox:
    Система управления поведением пули противника с физикой перемещения,
    включает обработку столкновений с обьектами/тайлмапами,
    автоматическое удаление при столкновении или по истечению времени
    */

    [Header("Настройки пули:")]
    [Tooltip("Скорость пули")]
    public float speed;
    [Tooltip("Урон пули")]
    public float bulletDamage;
    [Tooltip("Время жизни пули (в секундах)")]
    public float destroyTime;
    private Rigidbody2D rb2D;



    public void BulletInitializtion(Vector2 moveDirection)
    {    
        rb2D = GetComponent<Rigidbody2D>();
        rb2D.linearVelocity = moveDirection * speed;
        Invoke("DestroyByLifetime", destroyTime);
    }


    void DestroyByLifetime()
    {   
        Debug.Log($"EnemyBulletSystem: Пуля {name} удалена.");
        Destroy(gameObject);
    }

    void DestroyBulletByCollision(Collider2D other) 
    {
        Debug.Log($"EnemyBulletSystem: Пуля {name} попала в {other.name} с тегом {other.tag}.");
        Destroy(gameObject);
    }


    void OnTriggerEnter2D(Collider2D other) 
    {
        if (other.CompareTag("Player"))
        {
            other.gameObject.GetComponent<PlayerHealthSystem>().DamageUpdate(bulletDamage);
            DestroyBulletByCollision(other);
        }
        else if (other.CompareTag("Wall"))
        {
            DestroyBulletByCollision(other);
        }
    }
}
