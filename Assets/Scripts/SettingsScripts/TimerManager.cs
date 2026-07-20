using UnityEngine.UI;
using UnityEngine;
using TMPro;

public class TimerManager : MonoBehaviour
{   
    /*Hitbox:
    Менеджер таймер игры который отвечает за отсчет времени во время миссии. (Чуть позже дополнить коммент)
    */

    [Header("Настройки:")]
    [Tooltip("Text компонент таймера")]
    [SerializeField] private TextMeshProUGUI timerText;
    private float currentTime = 0f;
    private int currentMinutes;
    private int currrentSeconds;
    public int minutes => currentMinutes;
    public int seconds => currrentSeconds;



    void Start()
    {
        if (timerText == null)
        {
            timerText = GetComponent<TextMeshProUGUI>();
            if (timerText == null) Debug.LogError($"TimerManager: компонент TextMeshProUGUI не найден!");
        }
    }

    void Update()
    {
        currentTime += Time.deltaTime;
        UpdateUI();
    }

    private void UpdateUI()
    {
        currentMinutes = Mathf.FloorToInt(currentTime / 60);
        currrentSeconds = Mathf.FloorToInt(currentTime % 60);
        timerText.text = $"{currentMinutes:00}:{currrentSeconds:00}";
    }
}
