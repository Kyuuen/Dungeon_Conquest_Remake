using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameOverMenu : MonoBehaviour
{
    public SceneFader sceneFader;

    public Text enemiesKilled;
    public Text waveReached;

    
    private void Start()
    {
        enemiesKilled.text = "Enemies Killed: " + Player.enemiesKilled;
        waveReached.text = "Wave Reached: " + (Level_Spawner.currentLevel + 1);
    }

    public void Menu()
    {
        AudioManager.Instance.PlaySFX("Confirm");
        AudioManager.Instance.themeSource.Stop();
        AudioManager.Instance.RandomTrack();
        SaveSystem.DeletePlayer();
        sceneFader.FadeTo("MenuScene");
    }
}
