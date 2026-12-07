using UnityEngine;

public class BGMPlayer : MonoBehaviour
{
    public AudioSource audioSource;

    void Awake()
    {
        VolumeManager.LoadVolume();
    }

    void Start()
    {
        audioSource.Play();
    }

 
    void Update()
    {
        audioSource.volume = VolumeManager.GetVolume();
    }
}