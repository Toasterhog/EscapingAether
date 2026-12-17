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
        SetMainVolume();
        SetMusicVolume();
        SetSoundVolume();
    }
    public void SetMainVolume()
    {
        float volume = MainSlider.value;
        Mixer.SetFloat("Master", volume);
    }
    public void SetMusicVolume()
    {
        float volume = MusicSlider.value;
        Mixer.SetFloat("Music", volume);
    }
    public void SetSoundVolume()
    {
        float volume = SoundSlider.value;
        Mixer.SetFloat("Sound", volume);
    }
}
