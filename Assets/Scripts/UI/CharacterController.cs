using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;
using UnityEngine.UI;
public class CharacterController : MonoBehaviour
{
    public GameObject[] character;

    public CinemachineVirtualCamera cvCam;

    public HealthBar healthBar;
    public Text moneyText;
    GameObject player;
    private void Awake()
    {
        if (Player.playerClass == null)
        {
            PlayerData data = SaveSystem.LoadPlayer();
            Player.playerClass = data.className;
        }
        if (Player.playerClass == "Classic")
        {
            player = Instantiate(character[0], transform.position, Quaternion.identity);
        }else if(Player.playerClass == "Hunter")
        {
            player = Instantiate(character[1], transform.position, Quaternion.identity);
        }else if(Player.playerClass == "SharpShooter")
        {
            player = Instantiate(character[2], transform.position, Quaternion.identity);
        }else if(Player.playerClass == "Demo")
        {
            player = Instantiate(character[3], transform.position, Quaternion.identity);
        }

        Level_Spawner.player = player.GetComponent<Player>();

        cvCam.Follow = player.transform;
        player.GetComponent<Player>().healthBar = healthBar;
        player.GetComponent<Player>().moneyText = moneyText;
    }
}
