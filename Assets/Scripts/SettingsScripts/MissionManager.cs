using System.Collections.Generic;
using UnityEngine;

public class MissionManager : MonoBehaviour
{   
    /* Hitbox:
    Менеджер миссий управляет целями миссии условиями победы/поражения одной из сторон
    */

    //Test new unstable code
    public int maxEnemy;
    public int currentEnemy;
    public int maxPlayers;
    public int currentPlayers;
    

    public static List<GameObject> players = new List<GameObject>();
    public static List<GameObject> enemies = new List<GameObject>();
    private UIManager uiManager;



    void Awake()
    {
        players.Clear(); //To do: добавить проверку если не пусты то очистка
        enemies.Clear();
        uiManager = FindFirstObjectByType<UIManager>();
    }

    void Start()
    {   
        currentEnemy = enemies.Count;
        currentPlayers = players.Count;
        maxEnemy = enemies.Count;
        maxPlayers = players.Count;
    }

    void Update()
    {   
        //currentEnemy = maxEnemy - enemies.Count;
        //currentPlayers = maxPlayers - players.Count;

        currentEnemy = maxEnemy - enemies.Count;
        currentPlayers = maxPlayers;

        if (enemies.Count <= 0)//To do: Оно будет по кд вызывать панель надо сделать чтобы 1 раз вызывало
        {
            uiManager.OpenVictoryMenu();
        }

        if (players.Count <= 0)
        {
            uiManager.OpenDefeatMenu();
        }
    }
}
