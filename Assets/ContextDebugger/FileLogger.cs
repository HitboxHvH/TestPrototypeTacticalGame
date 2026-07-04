using System;
using System.IO;
using UnityEngine;

public class FileLogger : MonoBehaviour
{
    private static string logPath;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Init()
    {
    #if !UNITY_EDITOR
        logPath = Path.Combine(Application.dataPath, "..", $"log_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.txt");

        Application.logMessageReceived += (condition, stackTrace, type) =>
        {
            string line = $"[{DateTime.Now:HH:mm:ss}] [{type}] {condition}";
            if (type == LogType.Error || type == LogType.Exception)
                line += $"\n{stackTrace}";
            File.AppendAllText(logPath, line + "\n");
        };

        File.AppendAllText(logPath, $"=== Session start: {DateTime.Now} ===\n");
    #endif
    }
}
