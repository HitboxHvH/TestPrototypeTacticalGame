using UnityEngine;

public class PlayerBulletSystem : MonoBehaviour
{       
    /* Hitbox:
    Система управления поведением пули игрока с физикой перемещения,
    включает обработку столкновений с обьектами/тайлмапами,
    автоматическое удаление при столкновении или по истечению времени
    */

    [Header("Настройки пули:")]
    [Tooltip("Скорость пули")]
    public float bulletSpeed; 
    [Tooltip("Урон пули")]
    public float bulletDamage;
    [Tooltip("Время жизни пули (в секундах)")]
    public float destroyTime;  
    
    [Tooltip("Режим прострела через врагов")]
    public bool bulletPassMode; 
    private Rigidbody2D rb2D;
    


    public void BulletInitializtion(Vector2 moveDirection)
    {    
        rb2D = GetComponent<Rigidbody2D>();
        rb2D.linearVelocity = moveDirection * bulletSpeed;
        Invoke("DestroyByLifetime", destroyTime);
    }


    void DestroyByLifetime() 
    {   
        Debug.Log($"PlayerBulletSystem: Пуля {name} удалена по истечению времени {destroyTime}.");
        Destroy(gameObject);
    }

    void DestroyBulletByCollision(Collider2D other) 
    {   
        Debug.Log($"PlayerBulletSystem: Пуля {name} попала в {other.name} с тегом {other.tag}.");
        Destroy(gameObject);
    }


    void OnTriggerEnter2D(Collider2D other) 
    {           
        if (other.CompareTag("Enemy"))
        {   
            other.gameObject.GetComponent<EnemyHealthSystem>().DamageUpdate(bulletDamage, transform.position);
            
            if (bulletPassMode == false)
            {   
                DestroyBulletByCollision(other);          
            }
        }
        else if (other.CompareTag("Wall"))
        {   
            DestroyBulletByCollision(other);
        }
    }
}
