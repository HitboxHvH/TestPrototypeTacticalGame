using UnityEngine;

public class EnemyBulletSystem : MonoBehaviour
{   
    /* Hitbox:
    (Переписать комментарий потом)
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
    private bool isHit = false;
    private int indexWallLayer;
    private Rigidbody2D rb2D;



    public void BulletInitialization(Vector2 moveDirection, string wallLayerName)
    {   
        indexWallLayer = LayerMask.NameToLayer(wallLayerName);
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
        Debug.Log($"EnemyBulletSystem: Пуля {name} попала в {other.name} на слое {other.gameObject.layer} (Layer: {LayerMask.LayerToName(other.gameObject.layer)}) с тегом {other.tag}.");
        Destroy(gameObject);
    }


    void OnTriggerEnter2D(Collider2D other) 
    {   
        if (isHit == true) return;

        if (other.CompareTag("Player"))
        {   
            isHit = true;

            if (other.TryGetComponent<PlayerArmorPlateSystem>(out var playerArmorPlateSystem))
            {   
                playerArmorPlateSystem.TestMethod(bulletDamage, transform.position);
            }
            else
            {   
                Debug.LogWarning($"EnemyBulletSystem: Пуля {name} попала в {other.name}, но у него нет брони, проверяем здоровье...");

                if (other.TryGetComponent<PlayerHealthSystem>(out var playerHealthSystem))
                {
                    playerHealthSystem.DamageUpdate(bulletDamage, transform.position);
                }
                else
                {
                    Debug.LogWarning($"EnemyBulletSystem: Пуля {name} попала в {other.name}, но у него нет компонента PlayerHealthSystem.");
                }
            }
        
            DestroyBulletByCollision(other);
        }
        else if (other.gameObject.layer == indexWallLayer)
        {
            DestroyBulletByCollision(other);
        }
    }
}
