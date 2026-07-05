using UnityEngine;
using System.Collections.Generic;

public static class GameLogger
{   
    /* Hitbox:
    Временный вариант сбора логов враппер
    GameLogger.Log(gameObject, "Сообщение"); чтобы воспользоваться
    */


    public static Dictionary<string, List<string>> objectLogs = new Dictionary<string, List<string>>();

    public static void Log(GameObject obj, string message)
    {
        string key = obj.name;

        if (!objectLogs.ContainsKey(key))
        {
            objectLogs[key] = new List<string>();
        }

        objectLogs[key].Add($"[{System.DateTime.Now:HH:mm:ss}] {message}");
        Debug.Log($"[{obj.name}] {message}");
    }

    public static void Clear()
    {
        objectLogs.Clear();
    }
}
