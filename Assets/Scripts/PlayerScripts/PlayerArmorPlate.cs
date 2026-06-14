using UnityEngine;

public class PlayerArmorPlate : MonoBehaviour
{   
    public PlayerArmorSystem playerArmorSystem;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Добавить обнаружение армор системы через поиск на главном обьекте родителе
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void TestMethod(float eneterDamage, Vector2 attackerPosition)
    {
        playerArmorSystem.TestMethod(eneterDamage, attackerPosition);
    }
}
