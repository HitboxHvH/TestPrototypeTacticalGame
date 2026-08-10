using System.Collections.Generic;
using UnityEngine;
using System;

[DefaultExecutionOrder(100)]  //Test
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
    
    //To do: Чтобы избежать бага можно сделать списки не статиками и тогда эта проблема исчезнет а пока так как есть
    public static List<GameObject> players = new List<GameObject>();
    public static List<GameObject> enemies = new List<GameObject>();
    private UIManager uiManager;

    private bool isMissionEnd = false; //Test
    public bool missionEnd => isMissionEnd; //Test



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
        currentEnemy = Math.Max(0, maxEnemy - enemies.Count);
        currentPlayers = Math.Max(0, maxPlayers - players.Count);

        if (players.Count <= 0 && isMissionEnd == false)
        {
            isMissionEnd = true;
            uiManager.OpenDefeatMenu();
        }
        else if (enemies.Count <= 0 && isMissionEnd == false)
        {
            isMissionEnd = true;
            uiManager.OpenVictoryMenu();
        }
    }
}
