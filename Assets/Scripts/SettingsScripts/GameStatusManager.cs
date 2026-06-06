using UnityEngine;
using UnityEngine.InputSystem;

public class GameStatusManager : MonoBehaviour
{
    /* Hitbox:
    Менеджер состояния игры
    Управляет паузой и другими глобальными состояниями
    */

    private bool isPaused = false;



    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {       
            /* To do:
            В текущий момент во время паузы игрок при попытке ходьбы издает звук передвижения(потом как будет другая система ходьбы баг уйдет)
            А также добавить UI кнопку для тех кто не понял как включить паузу
            */
            
            TogglePause(); 
        }
    }


    void TogglePause()
    {
        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0f : 1f;
        Debug.Log($"GameStatusManager: Игра {(isPaused ? "на паузе" : "продолжается")}.");
    }
}
