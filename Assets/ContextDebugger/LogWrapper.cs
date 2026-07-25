using UnityEngine;

public class LogWrapper : MonoBehaviour
{
    /*Hitbox:
    Враппер логов

    Нейронка 
    🧠 Что такое LogWrapper
    Это скрипт, который перехватывает все логи в игре. Когда ты пишешь Debug.Log("Что-то") — этот текст пролетает через твой скрипт,
     и ты можешь с ним что-то сделать: сохранить, отфильтровать, показать в своём интерфейсе.
    */


    void Awake()
    {
        Application.logMessageReceived += OnLogReceived;
    }

    void OnLogReceived(string condition, string stackTrace, LogType type)
    {
        // Обработка всех логов (чуть позже сделать сортировку логов)

        // Форматируем лог с типом
        string prefix = type switch
        {
            LogType.Error => "❌ ERROR",
            LogType.Warning => "⚠️ WARNING",
            LogType.Exception => "💥 EXCEPTION",
            _ => "ℹ️ LOG"
        };
        
        // Добавляем в статическое хранилище
        //LogStorage.AddLog($"{prefix}: {condition}");
    }
}
