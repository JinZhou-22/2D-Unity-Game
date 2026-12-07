using UnityEngine;
using UnityEngine.UI;

public class UIVolumeSlider : MonoBehaviour
{
    public Slider volumeSlider;

    void Start()
    {
     
        float savedVol = PlayerPrefs.GetFloat("MasterVolume", 1f);
        volumeSlider.value = savedVol;

    
        volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
    }

    void OnVolumeChanged(float value)
    {
      
        PlayerPrefs.SetFloat("MasterVolume", value);
        PlayerPrefs.Save();

        VolumeManager.SetGlobalVolume(value);
    }
}