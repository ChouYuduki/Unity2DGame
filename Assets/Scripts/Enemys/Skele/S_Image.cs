using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class S_Image : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject attackBox;
    public GameObject Skele;

    [SerializeField] Canvas HPCanvas;

    public void SetAttackColliderOn()
    {
        attackBox.SetActive(true);
    }

    public void SetAttackColliderOff()
    {
        attackBox.SetActive(false);
    }

    public void SetDie()
    {
        Destroy(Skele);
    }

    public void SetHpOff()
    {
        HPCanvas.enabled = false;
    }
}
