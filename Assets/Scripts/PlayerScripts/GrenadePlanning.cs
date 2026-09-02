using UnityEngine.InputSystem;
using UnityEngine;

public class GrenadePlanning : MonoBehaviour //To do: Rename GrenadePlanning to PlayerGrenadePlanning
{
    /* Hitbox:
    Нужно сделать так чтобы инпут гранаты удалялся в очистке но это если граната будет устроенна как в игре референсе
    А нужно еще сделать 2 вида гранат осколочные и светошумовые 
    */

    [Header("Настройки:")]
    [Tooltip("Максимальное кол-во гранат")]
    [SerializeField] private int maxGrenades = 2;
    private int currentGrenades;
    public int grenades => currentGrenades;



    void Start()
    {
        currentGrenades = maxGrenades;
    }

}
