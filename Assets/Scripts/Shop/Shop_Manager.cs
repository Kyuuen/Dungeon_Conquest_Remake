using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Shop_Manager : MonoBehaviour
{
    //UI
    public Text moneyText;
    public Text nextLevelText;
    public Text addNewWeaponText;
    public Text updateWeaponText;
    public Text healthText;
    public Text speedText;
    public Text critChanceText;
    public Text armorText;

    //Status Info UI
    public Text maxHealthText;
    public Text curSpeedText;
    public Text curCritText;
    public Text curArmorText;
    public Text[] fillSlot;

    //Base Price
    public float basePrice;
    [HideInInspector] public float weaponPrice;
    [HideInInspector] public float statusPrice;

    //Price modifier
    float priceModifier = 0.25f;

    //Modify percent
    public float speedModifier;
    public float critChanceModifier;
    public int armorModifier;

    //Player load data
    public Player player;

    //Shop data load
    public static bool stLoad = true;

    //Weapon Button
    public Button weaponBtn;
    public Button upgradeBtn;
    
    private void Start()
    {
        player = GetComponent<Player>();
        LoadPlayer();
        if (stLoad)
        {
            weaponPrice = basePrice;
            statusPrice = weaponPrice;
        }else
        {
            LoadShop();
        }

        moneyText.text = player.money.ToString() + " gems";
        nextLevelText.text = "Next level: " + (Level_Spawner.currentLevel + 1).ToString();

        AudioManager.Instance.PlayTheme("shop");
        weaponBtn.interactable = true;
        upgradeBtn.interactable = true;
        if(player.weaponIndex == 5)
        {
            weaponBtn.interactable = false;
            addNewWeaponText.text = "Max";
        }else addNewWeaponText.text = "Add new weapon " + (int)weaponPrice;


        if (player.weaponLevel == 6)
        {
            upgradeBtn.interactable = false;
            updateWeaponText.text = "Max";
        }else updateWeaponText.text = "Upgrade weapons " + (int)weaponPrice;


        UpdateStatusPrice();

        maxHealthText.text = "Health: " + player.maxHealth.ToString();
        curSpeedText.text = "Speed: " + player.speed.ToString();
        curCritText.text = "Crit Chance: " + player.critChance.ToString();
        curArmorText.text = "Armor: " + player.armor.ToString();


        for (int i = 0; i <= player.weaponIndex; i++)
        {
            fillSlot[i].text = "level" + (player.weaponLevel + 1).ToString();
        }
        stLoad = false;
    }

    void UpdateStatusPrice()
    {
        healthText.text = ((int)statusPrice).ToString();
        speedText.text = ((int)statusPrice).ToString();
        critChanceText.text = ((int)statusPrice).ToString();
        armorText.text = ((int)statusPrice).ToString();
    }
    public void StartNewLevel()
    {
        AudioManager.Instance.themeSource.Stop();
        AudioManager.Instance.PlaySFX("StartGame");
        SaveSystem.SavePlayer(player);
        SaveSystem.SaveShop(this);
        FindFirstObjectByType<SceneFader>().FadeTo("GameScene");
        AudioManager.Instance.PlayTheme("combatTheme");
    }

    void LoadPlayer()
    {
        PlayerData data = SaveSystem.LoadPlayer();
        if (data == null) {
            Debug.Log("No data return");
            return;
        }
        Player.playerClass = data.className;
        player.money = data.money;
        player.weaponTypeIndex = data.weaponTypeIndex;
        player.weaponIndex = data.weaponIndex;
        player.weaponLevel = data.weaponLevel;
        player.maxHealth = data.maxHealth;
        player.speed = data.speed;
        player.critChance = data.critChance;
        player.armor = data.armor;
    }

    void LoadShop()
    {
        ShopData data = SaveSystem.LoadShop();
        if (data == null) 
        {
            Debug.Log("No data return");
            return;
        }
        weaponPrice = data.weaponPrice;
        statusPrice = data.statusPrice;
    }
    public void PurchaseWeapon()
    {
        if (player.money < weaponPrice)
        {
            Debug.Log("You don't have enough money");
            return;
        }
        else
        {
            AudioManager.Instance.PlaySFX("Buy");
            player.weaponIndex++;
            player.money -= (int)weaponPrice;
            moneyText.text = player.money.ToString() + " gold";
            weaponPrice += weaponPrice * 0.5f;
            addNewWeaponText.text = "Add new weapon " + (int)weaponPrice;
            if (player.weaponIndex == 5)
            {
                weaponBtn.interactable = false;
                addNewWeaponText.text = "Max";
            }
            if (upgradeBtn.interactable)
            {
                updateWeaponText.text = "Upgrade weapons " + (int)weaponPrice;
            }
            for (int i = 0; i <= player.weaponIndex; i++)
            {
                fillSlot[i].text = "level" + player.weaponLevel.ToString();
            }
        }
    }

    public void UpgradeWeapon()
    {
        if (player.money < weaponPrice)
        {
            Debug.Log("You don't have enough money to upgrade weapons");
            return;
        }
        else
        {
            AudioManager.Instance.PlaySFX("Buy");
            player.weaponLevel++;
            player.money -= (int)weaponPrice;
            moneyText.text = player.money.ToString() + " gems";
            weaponPrice += weaponPrice * 0.5f;
            updateWeaponText.text = "Upgrade weapons " + (int)weaponPrice;
            if(player.weaponLevel == 6)
            {
                upgradeBtn.interactable = false;
                updateWeaponText.text = "Max";
            }
            if (weaponBtn.interactable)
            {
                addNewWeaponText.text = "Add new weapon " + (int)weaponPrice;
            }
            
            for (int i = 0; i <= player.weaponIndex; i++)
            {
                fillSlot[i].text = "level" + player.weaponLevel.ToString();
            }
        }
    }

    public void UpgradeHealth()
    {
        if (player.money < statusPrice)
        {
            Debug.Log("You don't have enough money to upgrade health");
            return;
        }
        else
        {
            AudioManager.Instance.PlaySFX("Buy");
            player.maxHealth = player.maxHealth + 4;

            if (Player.playerClass == "Classic") player.maxHealth += 4;

            player.money -= (int)statusPrice;
            statusPrice += statusPrice * priceModifier;
            UpdateStatusPrice();
            maxHealthText.text = "Health: " + player.maxHealth.ToString();
            moneyText.text = player.money.ToString() + " gems";
        }
    }

    public void UpgradeSpeed()
    {
        if (player.money < statusPrice)
        {
            Debug.Log("You don't have enough money to upgrade speed");
            return;
        }
        else
        {
            AudioManager.Instance.PlaySFX("Buy");
            player.speed = player.speed + speedModifier;
            Debug.Log(speedModifier);
            if (Player.playerClass == "SharpShooter") player.speed = player.speed + (speedModifier * .5f);
            if (Player.playerClass == "Hunter") player.speed = player.speed - (speedModifier * .5f);

            player.money -= (int)statusPrice;
            statusPrice += statusPrice * priceModifier;
            UpdateStatusPrice();
            curSpeedText.text = "Speed: " + player.speed.ToString();
            moneyText.text = player.money.ToString() + " gems";
        }
    }

    public void UpgradeCritChance()
    {
        if (player.money < statusPrice)
        {
            Debug.Log("You don't have enough money to upgrade crit chance");
            return;
        }
        else
        {
            AudioManager.Instance.PlaySFX("Buy");
            player.critChance = player.critChance + critChanceModifier;

            if (Player.playerClass == "SharpShooter") player.critChance += (critChanceModifier * .5f);
            if (Player.playerClass == "Hunter") player.critChance -= critChanceModifier;

            player.money -= (int)statusPrice;
            statusPrice += statusPrice * priceModifier;
            UpdateStatusPrice();
            curCritText.text = "Crit Chance: " + player.critChance.ToString();
            moneyText.text = player.money.ToString() + " gems";
        }
    }

    public void UpgradeArmor()
    {
        if (player.money < statusPrice)
        {
            Debug.Log("You don't have enough money to upgrade armor");
            return;
        }
        else
        {
            AudioManager.Instance.PlaySFX("Buy");
            player.armor = player.armor + armorModifier;

            if (Player.playerClass == "SharpShooter") player.armor -= armorModifier;
            if (Player.playerClass == "Hunter") player.armor += armorModifier;

            player.money -= (int)statusPrice;
            statusPrice += statusPrice * priceModifier;
            UpdateStatusPrice();
            curArmorText.text = "Armor: " + player.armor.ToString();
            moneyText.text = player.money.ToString() + " gems";
        }
    }
}
