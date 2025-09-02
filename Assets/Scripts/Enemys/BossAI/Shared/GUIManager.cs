using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using TMPro;

public class GUIManager : MonoBehaviour
{
    public static GUIManager Instance;

    public TextMeshProUGUI bossNameText;

    private void Awake()
    {
        if(Instance == null) { Instance = this; }
    }

    public void ShowBossName(string bossName)
    {
        bossNameText.gameObject.SetActive(true);
        bossNameText.text = bossName;
        bossNameText.color = new Color(1,1,1,0);
        DOTween.Sequence()
            .Append(bossNameText.DOFade(1.0f, 0.5f))
            .AppendInterval(2.0f)
            .Append(bossNameText.DOFade(0.0f, 0.5f));
    }

}
