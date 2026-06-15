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
    private PlayerArmorSystem playerArmorSystem;



    void Start()
    {
        playerArmorSystem = GetComponentInParent<PlayerArmorSystem>();
    }

    public void TestMethod(float enterDamage, Vector2 attackerPosition)
    {
        //To do: Уже чуть лучше но не идеал
        float roll = Random.Range(0f, 100f);

        if (roll < armorBreakChance)
        {
            // Броня пробита - урон снижается на protectionLevel%
            float reducedDamage = enterDamage * (1f - protectionLevel / 100f);
            Debug.Log($"PlayerArmorPlateSystem: Бросок {roll:F1} < {armorBreakChance} — броня пробита, урон снижен с {enterDamage} до {reducedDamage}.");
            playerArmorSystem.TestMethod(reducedDamage, attackerPosition);
        }
        else
        {
            // Броня выдержала - урон полностью заблокирован
            Debug.Log($"PlayerArmorPlateSystem: Бросок {roll:F1} >= {armorBreakChance} — броня выдержала, урон заблокирован.");
        }
    }
}
