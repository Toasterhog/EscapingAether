using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSettings : MonoBehaviour
{
    [SerializeField] private AudioMixer Mixer;
    [SerializeField] private Slider MainSlider;
    [SerializeField] private Slider MusicSlider;
    [SerializeField] private Slider SoundSlider;

    private void Start()
    {
        if (PlayerPrefs.HasKey("MainVolume"))
        {
            LoadVolume();
        }
        else
        {
            SetMainVolume();
            SetMusicVolume();
            SetSoundVolume();
        }
    }
    public void SetMainVolume()
    {
        float volume = MainSlider.value;
        Mixer.SetFloat("Master", volume);
        PlayerPrefs.SetFloat("MainVolume", volume);
    }
    public void SetMusicVolume()
    {
        float volume = MusicSlider.value;
        Mixer.SetFloat("Music", volume);
        PlayerPrefs.SetFloat("MusicVolume", volume);
    }
    public void SetSoundVolume()
    {
        float volume = SoundSlider.value;
        Mixer.SetFloat("Sound", volume);
        PlayerPrefs.SetFloat("SoundVolume", volume);
    }
    private void LoadVolume()
    {
        MainSlider.value = PlayerPrefs.GetFloat("MainVolume");
        MusicSlider.value = PlayerPrefs.GetFloat("MusicVolume");
        SoundSlider.value = PlayerPrefs.GetFloat("SoundVolume");

        SetMainVolume();
        SetMusicVolume();
        SetSoundVolume();
    }
}
