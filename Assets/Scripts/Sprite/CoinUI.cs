using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CoinUI : MonoBehaviour
{
    public int startCoinNum = 0;
    public TextMeshProUGUI CoinText;

    public static int currentCoinNum;

    // Start is called before the first frame update
    void Start()
    {
        currentCoinNum = startCoinNum;
    }

    // Update is called once per frame
    void Update()
    {
        CoinText.text = "¡Á  " + currentCoinNum.ToString();
    }
}
