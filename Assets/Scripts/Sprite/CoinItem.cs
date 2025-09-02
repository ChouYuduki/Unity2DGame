using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinItem : MonoBehaviour
{
    [SerializeField] AudioClip pickUpSound;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            CoinUI.currentCoinNum += 1;
            DialogEffectsPlayer.DialogAudioSource.PlayOneShot(pickUpSound);

            Destroy(gameObject);
        }

        
    }

}
