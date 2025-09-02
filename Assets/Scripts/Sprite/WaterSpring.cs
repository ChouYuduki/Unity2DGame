using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;

public class WaterSpring : MonoBehaviour
{
    private int waveIndex = 0;  // current wavepoint in index
    [SerializeField]
    private static SpriteShapeController spriteShapeController = null;
    [System.NonSerialized]
    public float velocity = 0;  // current velocity of water spring
    private float force = 0;  // power of current water spring
    [System.NonSerialized]
    public float height = 0f;  // current water spring height
    private float target_height = 0f;
    private float resistance = 30f;

    // Initalize, setting
    public void Init(SpriteShapeController ssc)
    {
        var index = transform.GetSiblingIndex(); // return obj index in father obj
        waveIndex = index + 1;
        spriteShapeController = ssc;

        velocity = 0;
        height = transform.localPosition.y;
        target_height = transform.localPosition.y;
    }

    /*The function for updating the state of the water springs,
    with parameters for elasticity coefficient and damping coefficient*/
    public void WaveSpringUpdate(float springStiffness, float dampening)
    {
        height = transform.localPosition.y;
        var x = height - target_height;
        var loss = -dampening * velocity;

        force = -springStiffness * x + loss;
        velocity += force;
        var y = transform.localPosition.y;
        transform.localPosition = new Vector3(transform.localPosition.x, y + velocity, transform.localPosition.z);
   
    }

    // update wavepoint
    public void WavePointUpdate()
    {
        if (spriteShapeController != null)
        {
            Spline waterSpline = spriteShapeController.spline;
            Vector3 wavePosition = waterSpline.GetPosition(waveIndex);
            waterSpline.SetPosition(waveIndex, new Vector3(wavePosition.x, transform.localPosition.y, wavePosition.z));
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag.Equals("Player"))
        {
            //FallingObject fallingObject = other.gameObject.GetComponent<FallingObject>();
            //Rigidbody2D rb = fallingObject.GetComponent<Rigidbody2D>();
            PlayerController playerController = other.gameObject.GetComponent<PlayerController>();
            Rigidbody2D rb = playerController.GetComponent<Rigidbody2D>();
            var speed = rb.velocity;

            velocity += speed.y / resistance;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.tag.Equals("Player"))
        {
            //FallingObject fallingObject = other.gameObject.GetComponent<FallingObject>();
            //Rigidbody2D rb = fallingObject.GetComponent<Rigidbody2D>();
            PlayerController playerController = other.gameObject.GetComponent<PlayerController>();
            Rigidbody2D rb = playerController.GetComponent<Rigidbody2D>();
            var speed = rb.velocity;

            velocity += speed.y / resistance;
        }
    }

    //private void OnTriggerStay2D(Collider2D other)
    //{
    //    if (other.gameObject.tag.Equals("Player"))
    //    {
    //        //FallingObject fallingObject = other.gameObject.GetComponent<FallingObject>();
    //        //Rigidbody2D rb = fallingObject.GetComponent<Rigidbody2D>();
    //        PlayerController playerController = other.gameObject.GetComponent<PlayerController>();
    //        Rigidbody2D rb = playerController.GetComponent<Rigidbody2D>();
    //        var speed = rb.velocity;

    //        velocity += speed.y / resistance;
    //    }
    //}
}
