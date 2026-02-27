using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject player;

    public GameObject GameOverUI;
    public GameObject GameWinUI;

    public static bool playerWin;
    private void Start()
    {
        playerWin = false;
        player = GameObject.FindGameObjectWithTag("Player");
    }

    private void Update()
    {
        if (playerWin)
        {
            GameWinUI.SetActive(true);
            player.GetComponent<Player>().invincibleTime = 1000f;
        }
        if (player == null)
        {
            GameOverUI.SetActive(true);
            Level_Spawner.instance.enabled = false;
        }
    }
}
