using UnityEngine;

public class PlayerArmorPlateSystem : MonoBehaviour
{   
    /* Hitbox:
    Система классов брони игрока
    конкретная плита
    (в будущем сделать систему классов как в доор кикерс)
    */
    
    [Header("Настройки плит:")]
    [Tooltip("Шанс пробития брони")]
    public float armorBreakChance = 75f;
    [Tooltip("Уровень защиты")]
    public float protectionLevel = 50f;
    private PlayerHealthSystem playerHealthSystem;



    void Start()
    {   
        playerHealthSystem = GetComponentInParent<PlayerHealthSystem>();
    }

    public void TestMethod(float enterDamage, Vector2 attackerPosition)
    {
        float roll = Random.Range(0f, 100f);

        if (roll < armorBreakChance)
        {
            float reducedDamage = enterDamage * (1f - protectionLevel / 100f);
            Debug.Log($"PlayerArmorPlateSystem: Бросок {roll:F1} < {armorBreakChance} — броня пробита, урон снижен с {enterDamage} до {reducedDamage}.");
            playerHealthSystem.DamageUpdate(reducedDamage, attackerPosition);
        }
        else
        {
            Debug.Log($"PlayerArmorPlateSystem: Бросок {roll:F1} >= {armorBreakChance} — броня выдержала, урон заблокирован.");
        }
    }
}
