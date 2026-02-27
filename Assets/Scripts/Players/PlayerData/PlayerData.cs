using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[System.Serializable]
public class PlayerData
{
    public string className;
    public int money;
    public int weaponTypeIndex;
    public int weaponIndex;
    public int weaponLevel;
    public float maxHealth;
    public float speed;
    public float critChance;
    public int armor;

    public PlayerData(Player player)
    {
        className = Player.playerClass;
        money = player.money;
        weaponTypeIndex = player.weaponTypeIndex;
        weaponIndex = player.weaponIndex;
        weaponLevel = player.weaponLevel;
        maxHealth = player.maxHealth;
        speed = player.speed;
        critChance = player.critChance;
        armor = player.armor;
    }
}
