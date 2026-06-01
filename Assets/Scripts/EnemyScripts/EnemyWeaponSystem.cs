using UnityEngine;

public class EnemyWeaponSystem : MonoBehaviour
{   
    private Transform shotDir;
    private Transform playerTransform;
    private Transform weaponTransform; 
    private Vector2 weaponDirection;



    void Start()
    {   
        shotDir = transform.Find("ShotDir");
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        weaponTransform = transform;
    }



    void Update()
    {
        weaponDirection = playerTransform.position - transform.position;
        transform.up = -weaponDirection;
    }
}
