using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameWinUI : MonoBehaviour
{
    public SceneFader sceneFader;
    public void MainMenu()
    {
        AudioManager.Instance.PlaySFX("Confirm");
        AudioManager.Instance.themeSource.Stop();
        AudioManager.Instance.RandomTrack();
        SaveSystem.DeletePlayer();
        SaveSystem.DeleteShop();
        sceneFader.FadeTo("MenuScene");
    }
}
