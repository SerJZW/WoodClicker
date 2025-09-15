using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Music : MonoBehaviour
{
    public Slider sliderMusic;
    public AudioSource GameMusic;
    public float volume;
    // Start is called before the first frame update
    void Start()
    {
        Load();
        ValueMusic();

    }
    public void SliderMusic()
    {
        volume = sliderMusic.value;
        Save();
        ValueMusic();
    }
    private void ValueMusic()
    {
        GameMusic.volume = volume;
        sliderMusic.value = volume;

    }
    private void Save()
    {
        PlayerPrefs.SetFloat("volume", volume);
    }
    private void Load()
    {
        volume = PlayerPrefs.GetFloat("volume", volume);
    }
}