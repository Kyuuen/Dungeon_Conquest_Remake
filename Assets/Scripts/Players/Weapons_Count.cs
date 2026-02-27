using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapons_Count : MonoBehaviour
{
    Transform[] weaponSlots;
    public GameObject[] weapon;
    GameObject choosenWeapon;
    public Player player;

    public int weaponLevel;
    private void Awake()
    {
        weaponSlots = new Transform[transform.childCount];
        for (int i = 0; i < weaponSlots.Length; i++)
        {
            weaponSlots[i] = transform.GetChild(i);
            //Debug.Log("Founded child "+ i);
        }
    }
    public void SpawnWeapon()
    {
        choosenWeapon = weapon[player.weaponTypeIndex];
        weaponLevel = player.weaponLevel;
        for (int i=0; i <= player.weaponIndex; i++) 
        {
            GameObject newWeapon = (GameObject)Instantiate(choosenWeapon, weaponSlots[i].position, Quaternion.identity);
            newWeapon.transform.SetParent(weaponSlots[i], true);
            Player_Weapons newWeaponCs = newWeapon.GetComponent<Player_Weapons>();
            switch (player.weaponTypeIndex)
            {
                case 0:
                    {
                        newWeaponCs.weaponEffect = "classic";
                        break;
                    }
                case 1:
                    {
                        newWeaponCs.weaponEffect = "hunter";
                        break;
                    }
                case 2:
                    {
                        newWeaponCs.weaponEffect = "sharpShooter";
                        break;
                    }
            }
            newWeaponCs.critChance = player.critChance;
            newWeaponCs.GetComponent<Player_Weapons>().StatsModify(weaponLevel);
        }
            
    }
}
