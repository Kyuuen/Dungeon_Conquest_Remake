using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MenuUI : MonoBehaviour
{
    public SceneFader sceneFader;

    public Button loadBtn;

    public GameObject confirmForm;

    public GameObject btnStack;
    public GameObject SettingUI;
    public Text label;
    private void Start()
    {
        PlayerData data = SaveSystem.LoadPlayer();
        if(data == null)
        {
            loadBtn.interactable = false;
        }
        confirmForm.SetActive(false);
    }

    public void NewGame()
    {
        PlayerData data = SaveSystem.LoadPlayer();
        AudioManager.Instance.PlaySFX("Confirm");
        if (data == null)
        {            
            sceneFader.FadeTo("NewGameScene");
        }
        else
        {
            confirmForm.SetActive(true);
        }
        
    }

    public void LoadGame()
    {
        AudioManager.Instance.PlaySFX("Confirm");
        Shop_Manager.stLoad = false;
        SavedGameData data = SaveSystem.LoadGameData();
        Player.enemiesKilled = data.enemiesKilled;
        Level_Spawner.currentLevel = data.currentLevel;
        sceneFader.FadeTo("ShopScene");
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.S))
        {
            Setting();
        }
    }
    public void Quit()
    {
        Application.Quit();
    }

    public void Yes()
    {
        AudioManager.Instance.PlaySFX("Confirm");
        SaveSystem.DeleteShop();
        SaveSystem.DeletePlayer();
        sceneFader.FadeTo("NewGameScene");
    }

    public void No()
    {
        AudioManager.Instance.PlaySFX("Decline");
        confirmForm.SetActive(false);
    }

    public void Setting()
    {
        AudioManager.Instance.PlaySFX("Confirm");
        btnStack.SetActive(false);
        SettingUI.SetActive(true);
        label.text = "Setting";
    }

    public void CloseSetting()
    {
        AudioManager.Instance.PlaySFX("Decline");
        btnStack.SetActive(true);
        SettingUI.SetActive(false);
        label.text = "DUNGEON CONQUEST";
    }

    public void HowToPlay()
    {
        AudioManager.Instance.PlaySFX("Confirm");
        sceneFader.FadeTo("HowToPlay");
    }
}
