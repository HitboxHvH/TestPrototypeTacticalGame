using UnityEngine;

public class EnemyBulletSystem : MonoBehaviour
{   
    /* Hitbox:
    Система управления пулями противника с физикой перемещения.
    Включает обработку столкновений с игроком и объектами окружения по слоям,
    автоматическое удаление при столкновении или по истечению времени.
    */

    [Header("Настройки пули:")]
    [Tooltip("Скорость пули")]
    [SerializeField] private float bulletSpeed = 10f;
    [Tooltip("Урон пули")]
    [SerializeField] private float bulletDamage = 35f;
    [Tooltip("Время жизни пули (в секундах)")]
    [SerializeField] private float destroyTime = 2f;
    private bool isHit = false;
    private int indexWallLayer;
    private Rigidbody2D rb2D;



    public void BulletInitialization(Vector2 moveDirection) //To do: Если просто поставить префаб пули через редактор то пуля не будет корректно отображаться 
    {
        indexWallLayer = LayerMask.NameToLayer("Wall");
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

        if (other.CompareTag("Player") || other.CompareTag("PlayerArmor")) //To do: Не самое лучшее решение но до перевода на рейкаст более чем хватит
        {   
            isHit = true;

            if (other.TryGetComponent<PlayerArmorPlateSystem>(out var playerArmorPlateSystem))
            {   
                playerArmorPlateSystem.ApplyArmorDamage(bulletDamage, transform.position); //Заменить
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
