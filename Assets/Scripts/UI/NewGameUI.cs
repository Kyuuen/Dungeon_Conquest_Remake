using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class NewGameUI : MonoBehaviour
{
    public SceneFader sceneFader;

    public Player classicData;
    public Player hunterData;
    public Player shooterData;

    public GameObject infoFieldUI;

    public Text healhTxt;
    public Text startMoneyTxt;
    public Text critChanceTxt;
    public Text speedTxt;
    public Text armorTxt;
    public Text descriptionTxt;

    public GameObject closeBtn;
    public GameObject classicBtn;
    public GameObject hunterBtn;
    public GameObject shooterBtn;
    public GameObject demoBtn;
    GameObject clickedBtn;

    Vector2 dir;
    private void Start()
    {
        infoFieldUI.SetActive(false);
        closeBtn.SetActive(false);
    }

    public void StartGame()
    {
        AudioManager.Instance.themeSource.Stop();
        AudioManager.Instance.PlaySFX("StartGame");
        AudioManager.Instance.PlayTheme("combatTheme");
        Level_Spawner.currentLevel = 0;
        Shop_Manager.stLoad = true;
        sceneFader.FadeTo("GameScene");
    }
    public void Return()
    {
        AudioManager.Instance.PlaySFX("Decline");
        sceneFader.FadeTo("MenuScene");
    }

    public void Close()
    {
        AudioManager.Instance.PlaySFX("Decline");
        infoFieldUI.SetActive(false);
        classicBtn.SetActive(true);
        hunterBtn.SetActive(true);
        shooterBtn.SetActive(true);
        clickedBtn.transform.Translate(-dir);
        closeBtn.SetActive(false);
        demoBtn.SetActive(true);
    }

    public void Demo()
    {
        Player.playerClass = "Demo";
        AudioManager.Instance.themeSource.Stop();
        AudioManager.Instance.PlaySFX("StartGame");
        AudioManager.Instance.PlayTheme("combatTheme");
        Level_Spawner.currentLevel = 9;
        sceneFader.FadeTo("GameScene");
    }
    public void Classic()
    {
        AudioManager.Instance.PlaySFX("PickChar");
        demoBtn.SetActive(false);
        Player.playerClass = "Classic";
        dir = Vector2.zero;
        clickedBtn = classicBtn;
        infoFieldUI.SetActive(true);
        hunterBtn.SetActive(false);
        shooterBtn.SetActive(false);
        healhTxt.text = "Health: " + classicData.maxHealth;
        startMoneyTxt.text = "Start Money: " + classicData.money;
        critChanceTxt.text = "Crit chance: " + classicData.critChance + "%";
        speedTxt.text = "Speed: " + classicData.speed;
        armorTxt.text = "Armor: " + classicData.armor;
        descriptionTxt.text = "Weapon: Rifle " +
            "\nModifier: 200% purchase health value";
        closeBtn.SetActive(true);
    }
    public void Hunter()
    {
        AudioManager.Instance.PlaySFX("PickChar");
        demoBtn.SetActive(false);
        Player.playerClass = "Hunter";
        if(classicBtn.transform.position - hunterBtn.transform.position != Vector3.zero) 
        {
            dir = classicBtn.transform.position - hunterBtn.transform.position;
            hunterBtn.transform.Translate(dir);
        }
        clickedBtn = hunterBtn;
        infoFieldUI.SetActive(true);
        classicBtn.SetActive(false);
        shooterBtn.SetActive(false);
        healhTxt.text = "Health: " + hunterData.maxHealth;
        startMoneyTxt.text = "Start Money: " + hunterData.money;
        critChanceTxt.text = "Crit chance: " + hunterData.critChance + "%";
        speedTxt.text = "Speed: " + hunterData.speed;
        armorTxt.text = "Armor: " + hunterData.armor;
        descriptionTxt.text = "Weapon: Shotgun " +
            "\nModifier: 200% purchase armor value " +
            "\n50% purchase speed value " +
            "\n0% purchase crit chance value";
        closeBtn.SetActive(true);
    }
    public void SharpShooter()
    {
        AudioManager.Instance.PlaySFX("PickChar");
        demoBtn.SetActive(false);
        Player.playerClass = "SharpShooter";
        if(classicBtn.transform.position - shooterBtn.transform.position != Vector3.zero)
        {
            dir = classicBtn.transform.position - shooterBtn.transform.position;
            shooterBtn.transform.Translate(dir);
        }
        clickedBtn = shooterBtn;
        infoFieldUI.SetActive(true);
        hunterBtn.SetActive(false);
        classicBtn.SetActive(false);
        healhTxt.text = "Health: " + shooterData.maxHealth;
        startMoneyTxt.text = "Start Money: " + shooterData.money;
        critChanceTxt.text = "Crit chance: " + shooterData.critChance + "%";
        speedTxt.text = "Speed: " + shooterData.speed;
        armorTxt.text = "Armor: " + shooterData.armor;
        descriptionTxt.text = "Weapon: Sniper " +
            "\nModifier: 150% purchase speed & crit chance value " +
            "\n0% purchase armor value";
        closeBtn.SetActive(true);
    }
}
