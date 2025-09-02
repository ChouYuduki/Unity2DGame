using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class R_picture : MonoBehaviour
{
    public GameObject attackBox;

    private void Awake()
    {
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if(spriteRenderer != null)
        {
            spriteRenderer.flipX = true;
        }
    }

    public void SetAttackColliderOn()
    {
        attackBox.SetActive(true);
    }

    public void SetAttackColliderOff()
    {
        attackBox.SetActive(false);
    }
}
