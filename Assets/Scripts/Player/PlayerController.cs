using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Cinemachine;

public class PlayerController : MonoBehaviour
{
    PlayerGroundDetector _groundDetector;
    PlayerInput _input;
    public Rigidbody2D _rigidBody;
    Damager _damager;
    public CinemachineImpulseSource impulseSource;
    private PlayerStoragedData _playerStoragedData;

    public static PlayerController instance;

    public AudioSource PlayerSFX { get; set; }
    public bool canAttack {  get; set; } = true;
    public bool canAirJump {  get; set; } = true;
    public bool canDash { get; set; } = true;
    public bool isGrounded => _groundDetector.IsGrounded;
    public bool isFalling => _rigidBody.velocity.y <= 0f && !isGrounded;
    public bool ifDash { get; set; } = false;
    public bool isHurt { get; set; } = false;
    
    public float playerMoveSpeed => Mathf.Abs(_rigidBody.velocity.x);  // in order to get speed and change move smoothly

    private void Awake()
    {
        if(instance == null) { instance = this; }
        _groundDetector = GetComponentInChildren<PlayerGroundDetector>();
        _input = GetComponent<PlayerInput>();
        _rigidBody = GetComponent<Rigidbody2D>();
        PlayerSFX = GetComponentInChildren<AudioSource>();
        _damager = GetComponent<Damager>();
        impulseSource = GetComponent<CinemachineImpulseSource>();
        _playerStoragedData = GetComponent<PlayerStoragedData>();

    }

    private void Start()
    {
        _input.EnableGameplayInputs();  // enable input
        
    }

    public void Move(float speed)  // func to control player's move
    {
        //if (_input.ifMove)  // only when player move
        //{

        //    SetVelocityX(speed * _input.AxisX);

        //    if (_input.AxisX > 0)
        //    {
        //        LeanTween.rotate(gameObject, Vector3.zero, 0.1f).setEase(LeanTweenType.easeInOutSine);
        //    }
        //    else if (_input.AxisX < 0)
        //    {
        //        LeanTween.rotate(gameObject, new Vector3(0, 180f, 0), 0.1f).setEase(LeanTweenType.easeInOutSine);
        //    }

        //}
        if (_input.ifMove)
        {
            transform.localScale = new Vector3(_input.AxisX, 1f, 1f);
        }
        SetVelocityX(speed * _input.AxisX);

    }
    public void DamageTriggerOnce()
    {
        _damager.TriggerDamageOnce();
    }
    

        public void DashMove(Vector3 target, float DashSpeed)  // func to control player's dash
    {
        ifDash = true;
        StartCoroutine(TriggerDash(target, DashSpeed));

    }

    private IEnumerator TriggerDash(Vector3 target, float DashSpeed)
    {
        do
        {
            yield return null;

            _rigidBody.MovePosition(new Vector2(transform.position.x + transform.localScale.x * DashSpeed, transform.position.y));
            //Debug.Log(target.x+"  " + transform.position.x);
        } while (Mathf.Abs(target.x - transform.position.x) > 0.3f);
        Debug.Log("stop");
        ifDash = false;
        
    }


    public void Setvelocity(Vector3 velocity)  // directly modify rigidbody's velocity
    {
        _rigidBody.velocity = velocity;
    }

    public void SetVelocityX(float velocityX)  // reset velocity in axis X
    {

            _rigidBody.velocity = new Vector3(velocityX, _rigidBody.velocity.y);
        //Debug.Log("_rigidBody.velocity.x:" + _rigidBody.velocity.x + "velocityX:" + velocityX);

    }

    public void SetVelocityY(float velocityY)
    {
        _rigidBody.velocity = new Vector3(_rigidBody.velocity.x, velocityY);
    }

    public void SetUseGravity(float value)   // set if gravity is open or not
    {
        _rigidBody.gravityScale = value;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            
            if(_playerStoragedData != null) { _playerStoragedData.DamagePlayer(2); }
            
            isHurt = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "SkeleAttack")
        {
            
            if (_playerStoragedData != null) { _playerStoragedData.DamagePlayer(2); }

            isHurt = true;
        }

        if(collision.tag == "BossWave")
        {
            if (_playerStoragedData != null) { _playerStoragedData.DamagePlayer(2); }

            isHurt = true;
        }

        if(collision.tag == "BossBodyAttack" && !ifDash )
        {
            Debug.Log("BossBodyAttack");
            if (_playerStoragedData != null) { _playerStoragedData.DamagePlayer(5); }

            isHurt = true;
        }

    }


}
