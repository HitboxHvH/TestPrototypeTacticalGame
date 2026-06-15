using UnityEditor.MPE;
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
    public float bulletSpeed;
    [Tooltip("Урон пули")]
    public float bulletDamage;
    [Tooltip("Время жизни пули (в секундах)")]
    public float destroyTime;
    private Rigidbody2D rb2D;



    public void BulletInitializtion(Vector2 moveDirection)
    {    
        rb2D = GetComponent<Rigidbody2D>();
        rb2D.linearVelocity = moveDirection * bulletSpeed;
        Invoke("DestroyByLifetime", destroyTime);
    }


    void DestroyByLifetime()
    {   
        Debug.Log($"EnemyBulletSystem: Пуля {name} удалена по истечению времени {destroyTime}.");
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
            //To do: Урон может теоретически даблиться если он захватит хитбокс с броней и без брони
            PlayerArmorPlateSystem playerArmorPlateSystem = other.gameObject.GetComponent<PlayerArmorPlateSystem>();
        
            if (playerArmorPlateSystem != null)
            {
                playerArmorPlateSystem.TestMethod(bulletDamage, transform.position);
            }
            else
            {   
                other.gameObject.GetComponent<PlayerHealthSystem>().DamageUpdate(bulletDamage, transform.position);
            }

            DestroyBulletByCollision(other);
        }
        else if (other.CompareTag("Wall"))
        {
            DestroyBulletByCollision(other);
        }
    }
}
