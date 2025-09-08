using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using UnityEngine;

public class WeaponSwitching : MonoBehaviour
{
    public GameObject[] weapons;
    public float gunChangeTime;
    private float timeDelay;
    private void Start()
    {
        WeaponSwitch(0);
        timeDelay = gunChangeTime;
    }
    private void Update()
    {
        timeDelay -= Time.deltaTime;
        if (Input.GetKeyDown(KeyCode.Alpha1) && timeDelay <= 0)
        {
            WeaponSwitch(0);
            timeDelay = gunChangeTime;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2) && timeDelay <= 0)
        {
            WeaponSwitch(1);
            timeDelay = gunChangeTime;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3) && timeDelay <= 0)
        {
            WeaponSwitch(2);
            timeDelay = gunChangeTime;
        }
    }
    private void WeaponSwitch(int key)
    {
        foreach (GameObject weapon in weapons)
        {
            if (weapon != weapons[key])
            {
                weapon.SetActive(false);
            }
            else
            {
                weapon.SetActive(true);
            }
        }
    }
}
