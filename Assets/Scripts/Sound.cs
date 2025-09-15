using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Sound : MonoBehaviour
{
    public AudioSource ButtonFx;
    public AudioClip ButtonclickFx;
    public AudioSource WoodFx;
    public AudioClip WoodClickFx;

    public float volume;
    public Slider sliderSound;
     void Start()
    {
        Load();
        ValueMusic();
    }

    public void ClickSound()
    {
        ButtonFx.PlayOneShot(ButtonclickFx);
    }
    public void WoodClickSound()
    {
        WoodFx.PlayOneShot(WoodClickFx);
    }
    public void Slidersound()
    {
        volume = sliderSound.value;
        Save();
        ValueMusic();
    }
    private void ValueMusic()
    {
        ButtonFx.volume = volume;
        WoodFx.volume = volume;
        sliderSound.value = volume;

    }
    private void Save()
    {
        PlayerPrefs.SetFloat("sound", volume);
    }
    private void Load()
    {
        volume = PlayerPrefs.GetFloat("sound", volume);
    }
}