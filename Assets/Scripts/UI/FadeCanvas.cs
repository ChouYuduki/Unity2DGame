using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class FadeCanvas : MonoBehaviour
{
    [Header("Event Listen")]
    public FadeEventSO fadeEventSO;

    public Image fadeImage;

    private void OnEnable()
    {
        fadeEventSO.OnEventStart += OnFadeEvent;
    }

    private void OnDisable()
    {
        fadeEventSO.OnEventStart -= OnFadeEvent;
    }

    private void OnFadeEvent(Color target, float fadeTime, bool ifFadeIn)
    {
        fadeImage.DOBlendableColor(target, fadeTime);
    }
}
