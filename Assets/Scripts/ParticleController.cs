using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticleController : MonoBehaviour
{
    [SerializeField] ParticleSystem _runParticle;
    [SerializeField] ParticleSystem _fallParticle;

    [SerializeField] Rigidbody2D playerRb;

    [Range(0, 10)]
    [SerializeField] int occurAfterVelocity;

    [Range(0f, 0.2f)]
    [SerializeField] float dustFormationPeriod;

    float counter;
    bool isOnGround;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ground"))
        {
            _fallParticle.Play();
            isOnGround = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Ground"))
        {
            isOnGround = false;
        }
    }

    private void Update()
    {
        counter += Time.deltaTime;

        if(isOnGround && Mathf.Abs(playerRb.velocity.x) > occurAfterVelocity)
        {
            if(counter > dustFormationPeriod)
            {
                _runParticle.Play();
                counter = 0;
            }
        }

    }
}
