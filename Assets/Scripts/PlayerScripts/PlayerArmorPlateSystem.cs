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
    [Tooltip("Уровень защиты (0–100)")]
    [Range(0, 100)]
    public float protectionLevel = 50f;
    [Tooltip("Максимальная прочность плиты")]
    public float maxDurability = 100f;
    
    private float currentDurability;
    private PlayerHealthSystem playerHealthSystem;



    void Start()
    {   
        playerHealthSystem = GetComponentInParent<PlayerHealthSystem>();
        if (playerHealthSystem == null) Debug.LogError($"PlayerArmorPlateSystem: {name} — компонент PlayerHealthSystem не найден на родителе!");
        currentDurability = maxDurability;
    }

    public void ApplyArmorDamage(float enterDamage, Vector2 attackerPosition)
    {   
        if (playerHealthSystem == null) return;

        // Если броня сломана — пропускаем
        if (currentDurability <= 0)
        {
            Debug.Log($"PlayerArmorPlateSystem: Броня разрушена, урон проходит напрямую.");
            playerHealthSystem.DamageUpdate(enterDamage, attackerPosition);
            return;
        }

        // Защита от невалидных значений
        float clampedProtection = Mathf.Clamp(protectionLevel, 0, 100);

        float roll = Random.Range(0f, 100f);

        if (roll < armorBreakChance)
        {
            float reducedDamage = enterDamage * (1f - clampedProtection / 100f);
            Debug.Log($"PlayerArmorPlateSystem: Бросок {roll:F1} < {armorBreakChance} — броня пробита, урон снижен с {enterDamage} до {reducedDamage}.");
            playerHealthSystem.DamageUpdate(reducedDamage, attackerPosition);
        }
        else
        {
            Debug.Log($"PlayerArmorPlateSystem: Бросок {roll:F1} >= {armorBreakChance} — броня выдержала, урон заблокирован.");
        }

        // Износ брони
        currentDurability -= 1f;
        Debug.Log($"PlayerArmorPlateSystem: Прочность брони: {currentDurability}/{maxDurability}");

        if (currentDurability <= 0)
        {
            Debug.Log($"PlayerArmorPlateSystem: Броня разрушена!");
            currentDurability = 0;
        }
    }
}
