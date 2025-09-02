using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Round and Track")]
    [Range(0, 10)] public float roundSpeed, trackSpeed;
    public float currentSpeed;

    Rigidbody2D _rb;
    Animator _anim;
    public Vector3 faceDir;

    Transform target;

    private void Awake()
    {
        _anim = GetComponentInChildren<Animator>();
        _rb = GetComponent<Rigidbody2D>();
        currentSpeed = roundSpeed;
    }

    private void Update()
    {
        faceDir = new Vector3(-transform.localScale.x, 0 ,0);

    }

    public void FixedUpdate()
    {
        Move();
    }

    public void Move()
    {
        _rb.velocity = new Vector2(currentSpeed * faceDir.x * Time.deltaTime, _rb.velocity.y);

    }

}
