using UnityEngine;

public class PlayerArmorSystem : MonoBehaviour
{   
    private PlayerHealthSystem playerHealthSystem;



    void Start()
    {
        playerHealthSystem = GetComponent<PlayerHealthSystem>();
    }


    public void TestMethod(float enterDamage, Vector2 attackerPosition)
    {   
        //To do: складывается мнение что не нужно делать каскадный вызов через эту систему лучше напрямую через систему плит это делать
        //enterDamage = enterDamage/2;
        playerHealthSystem.DamageUpdate(enterDamage, attackerPosition);
    }
}
