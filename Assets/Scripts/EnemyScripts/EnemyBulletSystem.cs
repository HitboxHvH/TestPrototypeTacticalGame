using UnityEngine;

public class EnemyBulletSystem : MonoBehaviour
{   
    /* Hitbox:
    Система управления поведением пули противника с физикой перемещения,
    включает обработку столкновений с обьектами/тайлмапами,
    автоматическое удаление при столкновении или по истечению времени
    */

    [Header("Настройки пули:")]
    [Tooltip("Направление пули")]
    public Vector2 moveDirection; // Потом сделать private
    [Tooltip("Скорость пули")]
    public float speed;
    [Tooltip("Урон пули")]
    public float bulletDamage;
    [Tooltip("Время жизни пули (в секундах)")]
    public float destroyTime;  



    void Start()
    {   
        // To do: Добавить доп логирование с каким обьектом столкнулась пуля
        Invoke("DestroyBullet", destroyTime);
    }


    void Update()
    {
        transform.Translate(moveDirection * speed * Time.deltaTime, Space.World);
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
