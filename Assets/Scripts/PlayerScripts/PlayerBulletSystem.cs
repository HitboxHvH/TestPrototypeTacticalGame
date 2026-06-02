using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class PlayerBulletSystem : MonoBehaviour
{       
    /* Hitbox:
    Система управления поведением пули игрока с физикой перемещения,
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
    
    [Tooltip("Режим прострела через врагов")]
    public bool bulletPassMode; 
    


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
        Debug.Log($"PlayerBulletSystem: Пуля {name} удалена.");
    }


    void OnTriggerEnter2D(Collider2D other) 
    {           
        if (other.CompareTag("Enemy"))
        {   
            other.gameObject.GetComponent<EnemyHealthSystem>().DamageUpdate(bulletDamage);
            
            if (bulletPassMode == false)
            {   
                DestroyBullet();           
            }
        }
        else if (other.CompareTag("Wall"))
        {   
            DestroyBullet();
        }   
    }   
}
