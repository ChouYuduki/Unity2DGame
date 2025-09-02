using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HP_Controller : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField]  Image hpImage;
    float hpMax = 100;
    float currentHP;

    private void Awake()
    {
        currentHP = hpMax;
    }

    public void SkeleHPChange(float newHP)
    {
        hpImage.fillAmount = newHP / hpMax;
        currentHP = newHP;
    }

    public float GetCurrentHP()
    {
        return currentHP;
    }

}
