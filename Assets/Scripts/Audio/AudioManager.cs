using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public Sounds[] theme, sfx, combatEffect, gunEffect;
    public AudioSource themeSource, sfxSource, combatEffectSource, gunSource;

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        RandomTrack();
    }
    public void RandomTrack()
    {
        int i = UnityEngine.Random.Range(2, 5);
        string trackName = "track " + i;
        PlayTheme(trackName);
    }
    public void PlayTheme(string name)
    {
        Sounds s = Array.Find(theme, x => x.name == name);

        if(s == null) 
        {
            Debug.Log("Sound not found");
        }
        else
        {
            themeSource.clip = s.clip;
            themeSource.Play();
        }
    }

    //public void PlayCombatTheme(string name)
    //{
    //    Sounds s = Array.Find(combatTheme, x => x.name == name);

    //    if (s == null)
    //    {
    //        Debug.Log("Sound not found");
    //    }
    //    else
    //    {
    //        combatThemeSource.clip = s.clip;
    //        combatThemeSource.Play();
    //    }
    //}

    public void PlayCombatSFX(string name)
    {
        Sounds s = Array.Find(combatEffect, x => x.name == name);

        if (s == null)
        {
            Debug.Log("Sound not found");
        }
        else
        {
            combatEffectSource.clip = s.clip;
            combatEffectSource.Play();
        }
    }

    public void PlaySFX(string name)
    {
        Sounds s = Array.Find(sfx, x => x.name == name);

        if (s == null)
        {
            Debug.Log("Sound not found");
        }
        else
        {
            sfxSource.clip = s.clip;
            sfxSource.Play();
        }
    }

    public void PlayGunSFX(string name)
    {
        Sounds s = Array.Find(gunEffect, x => x.name == name);

        if (s == null)
        {
            Debug.Log("Sound not found");
        }
        else
        {
            gunSource.clip = s.clip;
            gunSource.Play();
        }
    }

    public void ToggleTheme()
    {
        themeSource.mute = !themeSource.mute;
    }

    public void ToggleSound()
    {
        sfxSource.mute = !sfxSource.mute;
        combatEffectSource.mute = !combatEffectSource.mute;
    }

    public void ThemeVolume(float volume)
    {
        themeSource.volume = volume;
    }

    public void SoundVolume(float volume)
    {
        sfxSource.volume = volume;
    }
    public void CombatVolume(float volume)
    {
        combatEffectSource.volume = volume;
    }

    public void GunVolume(float volume)
    {
        gunSource.volume = volume;
    }
}
