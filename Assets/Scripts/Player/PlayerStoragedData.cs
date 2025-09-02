using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStoragedData : MonoBehaviour, ISaveable
{
    public int RedHealthMax = 100;
    int RedHealthCurrent;
    public Canvas gameOverCanvas;
    [SerializeField] PlayerInput playerInput;

    void Start()
    {
        RedHealthCurrent = RedHealthMax;
        HealthBar.HealthMax = RedHealthMax;
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnEnable()
    {
        ISaveable saveable = this;
        saveable.RegisterSaveData();
    }

    void OnDisable()
    {
        ISaveable saveable = this;
        saveable.UnRegisterSaveData();
    }


    public void DamagePlayer(int damage)
    {
        RedHealthCurrent -= damage;
        HealthBar.HealthCurrent = RedHealthCurrent;

        if(RedHealthCurrent <= 0)
        {
            RedHealthCurrent = 0;
            // Destroy(gameObject);
            Debug.Log("Game Over!!!");
            gameOverCanvas.enabled = true;
            
            playerInput.EnablePauseMenuInput();
            Time.timeScale = 0f;
            RedHealthCurrent = RedHealthMax;
            HealthBar.HealthCurrent = RedHealthCurrent;
        }
    }

    public DataDefination GetDataID()
    {
        return GetComponent<DataDefination>();
    }

    public void GetSaveData(Data data)
    {
        if (data.charaPosDict.ContainsKey(GetDataID().ID))
        {
            data.charaPosDict[GetDataID().ID] = new SerializeVector3(transform.position);
            data.intSaveData[GetDataID().ID + "health"] = this.RedHealthCurrent;
            data.intSaveData[GetDataID().ID + "coinNum"] = CoinUI.currentCoinNum;
           
        }
        else
        {
            data.charaPosDict.Add(GetDataID().ID, new SerializeVector3(transform.position));
            data.intSaveData.Add(GetDataID().ID + "health", this.RedHealthCurrent);
            data.intSaveData.Add(GetDataID().ID + "coinNum", CoinUI.currentCoinNum);
        }
    }

    public void LoadData(Data data)
    {
        if (data.charaPosDict.ContainsKey(GetDataID().ID))
        {
            transform.position = data.charaPosDict[GetDataID().ID].ToVector3();
            this.RedHealthCurrent = data.intSaveData[GetDataID().ID + "health"];
            CoinUI.currentCoinNum = data.intSaveData[GetDataID().ID + "coinNum"];
            HealthBar.HealthCurrent = RedHealthCurrent;
        }
    }

}
