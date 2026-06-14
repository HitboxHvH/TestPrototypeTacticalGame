using UnityEngine;

public class PlayerArmorSystem : MonoBehaviour
{   
    private PlayerHealthSystem playerHealthSystem;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerHealthSystem = GetComponent<PlayerHealthSystem>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TestMethod(float enterDamage, Vector2 attackerPosition)
    {
        enterDamage = enterDamage/2;
        playerHealthSystem.DamageUpdate(enterDamage, attackerPosition);
    }
}
