using UnityEngine;

public static class VolumeManager
{
    private static float _globalVolume = 1f;
    private static bool _isLoaded = false;

   
    public static void LoadVolume()
    {
        if (_isLoaded) return;

        _globalVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
        _isLoaded = true;
    }

  
    public static void SetGlobalVolume(float volume)
    {
        _globalVolume = Mathf.Clamp01(volume);
    }

  
    public static float GetVolume()
    {
        if (!_isLoaded) LoadVolume();
        return _globalVolume;
    }
}