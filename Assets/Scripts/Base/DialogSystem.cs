using BehaviorDesigner.Runtime.Tasks.Movement;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogSystem : MonoBehaviour
{
    public TextMeshProUGUI textLabel;
    public Image faceImage;
    public Canvas HP_UI;
    public GameObject Icon;
    public GameObject witch;
    public GameObject gipsy;
    public PlayerInput input;

    [Header("Text File")]
    public TextAsset textfile;
    public int index;
    public float textSpeed = 0.2f;

    [Header("Avator")]
    public Sprite faceR;
    public Sprite faceW;

    [Header("DialogAudio")]
    [SerializeField] AudioClip[] dialogAudioList;

    bool ifTextFinished;

    int layerWitch;
    int layerGipsy;

    List<string> textList = new List<string>();

    // Start is called before the first frame update
    void Awake()
    {
        GetTextFromFile(textfile);
        layerWitch = LayerMask.NameToLayer("Witch");
        layerGipsy = LayerMask.NameToLayer("Gipsy");
    }

    private void OnEnable()
    {
        ifTextFinished = true;
        StartCoroutine(SetTextUI());
        //textLabel.text = textList[index];
        //index++;
    }

    // Update is called once per frame
    void Update()
    {
        if(witch == null) 
        {
            GameObject[] objWs = GameObject.FindGameObjectsWithTag("canCheck");
            foreach( var objW in objWs)
            {
                if (objW.layer == layerWitch)
                {
                    witch = objW; 
                    break;
                }
            }
            
        }
        
        if(gipsy == null)
        {

        }
        GameObject[] objGs = GameObject.FindGameObjectsWithTag("canCheck");
        foreach( var objG in objGs)
        {
            if(objG.layer == layerGipsy)
            {
                gipsy = objG;
                break;
            }
        }


        if (input.Check && index == textList.Count)
        {
            Debug.Log("checking");
            foreach(Transform child in gameObject.transform)
            {
                child.gameObject.SetActive(false);
            }

            //HP_UI.enabled = true;
            index = 0;
            Icon.SetActive(false);
            witch.SetActive(false);
            return;
        }

        if(input.Check && ifTextFinished)
        {
            Debug.Log("checking");
            //textLabel.text = textList[index];
            //index++;
            StartCoroutine(SetTextUI());
        }
    }

    void GetTextFromFile(TextAsset file)
    {
        textList.Clear();
        index = 0;

        var lineDate = file.text.Split('\n');

        foreach(var line in lineDate)
        {
            textList.Add(line);
        }

    }

    IEnumerator SetTextUI()
    {
        //HP_UI.enabled = false;
        ifTextFinished = false;
        textLabel.text = "";

        // change avator
        switch (textList[index].Trim().ToString())
        {
            case "Red Hood":
                faceImage.sprite = faceR;
                //Debug.Log(index);
                //DialogEffectsPlayer.DialogAudioSource.PlayOneShot(dialogAudioList[index / 2]);
                index++;  break;
            case "Witch":
                faceImage.sprite = faceW;
                index++;
                break;
        }

        for(int i = 0; i < textList[index].Length; i++) 
        {
            textLabel.text += textList[index][i];

            yield return new WaitForSeconds(textSpeed);
        }
        ifTextFinished = true;
        index++;  // after loop, to the next line

    }

}
