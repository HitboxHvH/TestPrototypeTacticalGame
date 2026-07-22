using UnityEngine;

public class EnemyArmorPlateSystem : MonoBehaviour
{   
    [Header("Настройки плит:")]
    [Tooltip("Шанс пробития брони")]
    public float armorBreakChance = 75f;
    [Tooltip("Уровень защиты (0–100)")]
    [Range(0, 100)]
    public float protectionLevel = 50f;
    [Tooltip("Максимальная прочность плиты")]
    public float maxDurability = 100f;
    private float currentDurability;
    private EnemyHealthSystem enemyHealthSystem;



    void Start()
    {
        enemyHealthSystem = GetComponent<EnemyHealthSystem>(); 
        currentDurability = maxDurability;
    }

    public void ApplyArmorDamage(float enterDamage, Vector2 attackerPosition)
    {   
        if (enemyHealthSystem == null) return;

        // Если броня сломана — пропускаем
        if (currentDurability <= 0)
        {
            Debug.Log($"enemyArmorPlateSystem: Броня разрушена, урон проходит напрямую.");
            enemyHealthSystem.DamageUpdate(enterDamage, attackerPosition);
            return;
        }

        // Защита от невалидных значений
        float clampedProtection = Mathf.Clamp(protectionLevel, 0, 100);

        float roll = Random.Range(0f, 100f);

        if (roll < armorBreakChance)
        {
            float reducedDamage = enterDamage * (1f - clampedProtection / 100f);
            Debug.Log($"enemyArmorPlateSystem: Бросок {roll:F1} < {armorBreakChance} — броня пробита, урон снижен с {enterDamage} до {reducedDamage}.");
            enemyHealthSystem.DamageUpdate(reducedDamage, attackerPosition);
        }
        else
        {
            Debug.Log($"enemyArmorPlateSystem: Бросок {roll:F1} >= {armorBreakChance} — броня выдержала, урон заблокирован.");
        }

        // Износ брони
        currentDurability -= 1f;
        Debug.Log($"enemyArmorPlateSystem: Прочность брони: {currentDurability}/{maxDurability}");

        if (currentDurability <= 0)
        {
            Debug.Log($"enemyArmorPlateSystem: Броня разрушена!");
            currentDurability = 0;
        }
    }
}
