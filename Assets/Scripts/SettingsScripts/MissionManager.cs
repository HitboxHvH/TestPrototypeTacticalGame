using System.Collections.Generic;
using UnityEngine;

public class MissionManager : MonoBehaviour
{   
    /* Hitbox:
    Менеджер миссий управляет целями миссии условиями победы/поражения одной из сторон
    */

    public static List<GameObject> players = new List<GameObject>();
    public static List<GameObject> enemies = new List<GameObject>();
    private UIManager uiManager;



    void Awake()
    {
        players.Clear(); //To do: добавить проверку если не пусты то очистка
        enemies.Clear();
        uiManager = FindFirstObjectByType<UIManager>();
    }


    void Update()
    {
        if (enemies.Count <= 0)//To do: Оно будет по кд вызывать панель надо сделать чтобы 1 раз вызывало
        {
            uiManager.OpenWictoryMenu(); //Test
        }

        if (players.Count <= 0)
        {
            uiManager.OpenLoseMenu(); //Test
        }
    }
}
