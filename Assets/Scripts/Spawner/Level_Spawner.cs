using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Level_Spawner : MonoBehaviour
{
    public static Level_Spawner instance;
    public Levels[] levels;
    public static bool isBossLevel;
    public static int currentLevel = 0;

    public float levelBaseTime;
    float levelTime;
    public float levelTimeModify;

    public Text levelTimerText;
    public Text levelText;

    Enemy_Random_Spawn spawner;
    public static Player player;
    bool loading;

    public static int enemiesKilledThisLevel;

    private void Start()
    {
        levelText.text = "Level: " + (currentLevel+1);
        enemiesKilledThisLevel = 0;
        isBossLevel = false;
        loading = false;
        if(instance == null) instance = this;
        spawner = GetComponent<Enemy_Random_Spawn>();
        levelTime = levelBaseTime + currentLevel * 3;
        StartCoroutine(StartNewLevel());
        if(currentLevel == 0)
        {
            Player.enemiesKilled = 0;
        }
    }

    private void Update()
    {
        if(levelTime > 0)
        {
            levelTime -= Time.deltaTime;
            levelTimerText.text = string.Format("{0:00}", levelTime);
        }
        else if(levelTime <= 0 && !loading)
        {
            OnLevelComplete();
        }
    }

    void OnLevelComplete()
    {
        if (currentLevel == 9)
        {
            GameManager.playerWin = true;
            return;
        }
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (GameObject enemy in enemies)
        {
            Destroy(enemy);
        }
        levelTimerText.text = "00";
        SaveSystem.SavePlayer(player);
        Player.enemiesKilled += enemiesKilledThisLevel;
        GameObject[] moneies = GameObject.FindGameObjectsWithTag("Money");
        foreach(GameObject money in moneies)
        {
            Destroy(money);
        }
        FindObjectOfType<SceneFader>().FadeTo("ShopScene");
        currentLevel++;
        loading = true;
    }
    public IEnumerator StartNewLevel()
    {
        yield return new WaitForSeconds(1.5f);
        levelTime = levelBaseTime + levelTimeModify * currentLevel;
        for (int i = 0; i < levels[currentLevel].enemyType.Length; i++)
        {
            StartCoroutine(SpawnType(i));
        }
    }

    public IEnumerator SpawnType(int i)
    {
        new WaitForSeconds(levels[currentLevel].timeTillSpawn[i]);
        for (int j = 0; j < levels[currentLevel].count[i]; j++)
        {
            AudioManager.Instance.PlayCombatSFX("enemySpawn");
            spawner.CallSpawner(levels[currentLevel].enemyType[i]);
            yield return new WaitForSeconds(1f / levels[currentLevel].spawnRate[i]);
        }
    }
}
