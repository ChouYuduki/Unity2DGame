using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;


[CreateAssetMenu(menuName = "Data/Event/FadeEventSO")]
public class FadeEventSO : ScriptableObject
{
    public UnityAction<Color, float, bool> OnEventStart;
    public void FadeIn(float Time) 
    {
        FadeEvent(Color.black, Time, true);
    }

    public void FadeOut(float Time)
    {
        FadeEvent(Color.clear, Time, false);
    }

    public void FadeEvent(Color target, float fadeTime, bool ifFadeIn)
    {
        OnEventStart?.Invoke(target, fadeTime, ifFadeIn);
    }

}
