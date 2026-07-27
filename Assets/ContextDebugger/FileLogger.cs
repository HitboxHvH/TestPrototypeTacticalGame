using System;
using System.IO;
using UnityEngine;

public class FileLogger : MonoBehaviour
{
    private static StreamWriter logWriter;
    private static bool disabled = false;
    private static int consecutiveFailures = 0;
    private const int MaxFailures = 3; // отключаем после 3 ошибок подряд

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Init()
    {
#if !UNITY_EDITOR
        // Гарантированно доступная папка для записи в любом билде
        string logDir = Path.Combine(Application.persistentDataPath, "Logs");
        Directory.CreateDirectory(logDir); // persistentDataPath всегда writable, но на всякий случай

        string logFile = $"log_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.txt";
        string logPath = Path.Combine(logDir, logFile);

        try
        {
            logWriter = new StreamWriter(logPath, append: false);
            logWriter.AutoFlush = true; // чтобы не потерять данные при краше
            logWriter.WriteLine($"=== Session start: {DateTime.Now} ===");
        }
        catch (Exception e)
        {
            Debug.LogError($"FileLogger: не удалось создать лог-файл по пути {logPath}. Логирование отключено. Ошибка: {e.Message}");
            disabled = true;
            return;
        }

        Application.logMessageReceived += HandleLog;
#endif
    }

    private static void HandleLog(string condition, string stackTrace, LogType type)
    {
        if (disabled || logWriter == null) return;

        string line = $"[{DateTime.Now:HH:mm:ss}] [{type}] {condition}";
        if (type == LogType.Error || type == LogType.Exception)
            line += $"\n{stackTrace}";

        try
        {
            logWriter.WriteLine(line);
            consecutiveFailures = 0; // сброс при успехе
        }
        catch (Exception e)
        {
            consecutiveFailures++;
            if (consecutiveFailures >= MaxFailures)
            {
                Debug.LogError($"FileLogger: отключён после {consecutiveFailures} ошибок записи подряд. Последняя ошибка: {e.Message}");
                disabled = true;
                Application.logMessageReceived -= HandleLog;
                logWriter?.Dispose();
                logWriter = null;
            }
        }
    }

    // Вызови этот метод по кнопке, чтобы тестер открыл папку с логами
    public static void OpenLogsFolder()
    {
        string logDir = Path.Combine(Application.persistentDataPath, "Logs");
        if (Directory.Exists(logDir))
            Application.OpenURL("file://" + logDir);
        else
            Debug.Log("Папка с логами ещё не создана.");
    }

    private void OnDestroy()
    {
        if (logWriter != null)
        {
            logWriter.WriteLine($"=== Session end: {DateTime.Now} ===");
            logWriter.Close();
            logWriter = null;
        }
    }
}