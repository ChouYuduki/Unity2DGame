using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogEffectsPlayer : MonoBehaviour
{
    public static AudioSource DialogAudioSource {  get; private set; }

    private void Awake()
    {
        DialogAudioSource = GetComponent<AudioSource>();
        DialogAudioSource.playOnAwake = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
