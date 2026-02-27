using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ImportCharacterUI : MonoBehaviour
{
    public SceneFader sceneFader;

    Player player;
    public string characterName;
    public float money;
    public int weaponTypeIndex;
    public int weaponIndex;
    public int weaponLevel;
    public float maxHealth;
    public float speed;
    public float pickupRadius;
    public int armor;

    private void Start()
    {
        player = new Player();
    }
    //public void GetMoney(string s)
    //{
    //    player.money = Convert.ToInt32(s);
    //}
    //public void GetWeaponType(string s)
    //{
    //    player.weaponTypeIndex = Convert.ToInt32(s);
    //}
    //public void GetWeaponNum(string s)
    //{
    //    player.weaponIndex = Convert.ToInt32(s);
    //}
    //public void GetWeaponLevel(string s)
    //{
    //    player.weaponLevel = Convert.ToInt32(s);
    //}
    //public void GetMaxHealth(string s)
    //{
    //    player.maxHealth = Convert.ToInt32(s);
    //}
    //public void GetSpeed(string s)
    //{
    //    player.speed = Convert.ToInt32(s);
    //}
    //public void GetPickRad(string s)
    //{
    //    player.pickupRadius = Convert.ToInt32(s);
    //}
    //public void GetArmor(string s)
    //{
    //    player.armor = Convert.ToInt32(s);
    //}

    //public void SaveCharacter()
    //{
    //    player.money = money;
    //    player.weaponTypeIndex = weaponTypeIndex;
    //    player.weaponLevel = weaponLevel;
    //    player.maxHealth = maxHealth;
    //    player.speed = speed;
    //    player.pickupRadius = pickupRadius;
    //    player.armor = armor;
    //    player.weaponIndex = weaponIndex;
    //    player.weaponLevel = weaponLevel;
    //    SaveSystem.SaveBasePlayer(player, characterName);
    //}

    //public void LoadCharacter()
    //{
    //    SaveSystem.LoadBasePlayer(characterName);
    //    money = player.money;
    //    weaponTypeIndex = player.weaponTypeIndex;
    //    weaponLevel = player.weaponLevel;
    //    maxHealth = player.maxHealth;
    //    speed = player.speed;
    //    pickupRadius = player.pickupRadius;
    //    armor = player.armor;
    //}
    //public void Back()
    //{
    //    sceneFader.FadeTo("MenuScene");
    //}
}
