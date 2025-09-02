using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public FloatEventSO volumeEvent;

    public AudioMixer mixer;

    private void OnEnable()
    {
        volumeEvent.OnEventRaised += OnVolumeEvent;
    }

    private void OnDisable()
    {
        volumeEvent.OnEventRaised -= OnVolumeEvent;   
    }

    private void OnVolumeEvent(float amount)
    {
        mixer.SetFloat("MasterVolume",amount * 100 - 80);
    }

}


