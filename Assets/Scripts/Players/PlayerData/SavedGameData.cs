using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[System.Serializable]
public class SavedGameData
{
    public int enemiesKilled;
    public int currentLevel;

    public SavedGameData(int enemiesKilled, int currentLevel)
    {
        this.currentLevel = currentLevel;
        this.enemiesKilled = enemiesKilled;
    }
}
