using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject ui;

    public SceneFader sceneFader;

    public GameObject infoUI;

    Player player;
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
        {
            Toggle();
        }

    }
    public void Toggle()
    {
        
        ui.SetActive(!ui.activeSelf);

        if (ui.activeSelf)
        {
            AudioManager.Instance.PlaySFX("Pause");
            Time.timeScale = 0f;
            infoUI.SetActive(false);

        }
        else
        {
            Time.timeScale = 1f;
            AudioManager.Instance.PlaySFX("Unpause");
            infoUI.SetActive(true);
        }
    }

    public void Menu()
    {
        Toggle();
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
        if (Level_Spawner.currentLevel != 0)
        {
            SaveSystem.SavePlayer(player);
            SaveSystem.SaveGameData(Player.enemiesKilled, Level_Spawner.currentLevel);
        }
        AudioManager.Instance.RandomTrack();
        sceneFader.FadeTo("MenuScene");
    }
}
