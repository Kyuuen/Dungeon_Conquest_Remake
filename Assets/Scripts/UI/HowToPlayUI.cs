using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HowToPlayUI : MonoBehaviour
{
    public GameObject[] pageList;
    int pageStatic;

    public Button bwBtn, fwBtn;
    public SceneFader sceneFader;
    // Start is called before the first frame update
    void Start()
    {
        pageStatic = 0;
        bwBtn.interactable = false;
    }
    
    public void Forward()
    {
        if(!bwBtn.interactable) bwBtn.interactable = true;
        pageList[pageStatic].SetActive(false);
        pageStatic++;
        pageList[pageStatic].SetActive(true);
        if(pageStatic == pageList.Length - 1) fwBtn.interactable = false;
    }

    public void BackWard()
    {
        if (!fwBtn.interactable) fwBtn.interactable = true;
        pageList[pageStatic].SetActive(false);
        pageStatic--;
        pageList[pageStatic].SetActive(true);
        if (pageStatic == 0) bwBtn.interactable = false;
    }

    public void Return()
    {
        AudioManager.Instance.PlaySFX("Decline");
        sceneFader.FadeTo("MenuScene");
    }
}
