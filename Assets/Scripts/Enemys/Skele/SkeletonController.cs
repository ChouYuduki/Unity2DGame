using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class SkeletonController : MonoBehaviour
{
    [Header("Round and Track")]
    [Range(0,10)]public float roundSpeed, trackSpeed;
    [Range(0,10)]public float roundRadius;
    [Range(0, 10)] public float searchRadius;
    public LayerMask searchLayer;
    [Range(0, 10)] public float loseRadius;
    [Header("Attack")]
    [Range(0, 10)] public float attackRadius;
    [Range(0, 10)] public float attackInterval;
    public GameObject bodyAttack;
    

    Transform target;
    public GameObject dropedCoin;
    public GameObject bloom;

    private float attackTimer;
    private float RoundDuration;

    private bool hasDie;

    private CinemachineImpulseSource impulseSource;

    Vector2 startPoint;
    Vector2 endPoint;

    Vector2 moveVelocity;

    HP_Controller hpController;

    Animator _anim;
    Rigidbody2D _rb;
    SpriteRenderer _spriteRenderer;


    private void Start()
    {
        hasDie = false;
        _anim = GetComponentInChildren<Animator>();
        _rb = GetComponent<Rigidbody2D>();
        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        startPoint = transform.position + Vector3.left * roundRadius;
        endPoint = transform.position + Vector3.right * roundRadius;
        RoundDuration = (endPoint - startPoint).magnitude / roundSpeed;

        impulseSource = GetComponent<CinemachineImpulseSource>();
        hpController = GetComponentInChildren<HP_Controller>();
    }

    private void FixedUpdate()
    {
        if (!hasDie) 
        { 
            if (target)
            {
                Track();
            }
            else
            {
                _anim.Play("S_Walk");   
                EnemyRoundWalk();
                Search(); 
            }
            UpdateFacing();
            moveVelocity.y = _rb.velocity.y;
            _rb.velocity = moveVelocity;
            moveVelocity.x = 0f;

            attackTimer += Time.deltaTime;
            }
    }

    private void Update()
    {
        
    }

    void EnemyRoundWalk()
    {
        float t = Mathf.InverseLerp(0,RoundDuration, Mathf.PingPong(Time.time, RoundDuration) );
        Vector2 position = Vector2.Lerp(startPoint, endPoint, t);
        moveVelocity.x = (position - (Vector2)transform.position).normalized.x * roundSpeed;
    }

    void UpdateFacing()
    {
        if(moveVelocity.x >= 0.01)
        {
            transform.localScale = new Vector3(-1f,1f,1f);
        }
        if(moveVelocity.x <= -0.01)
        {
            transform.localScale = new Vector3(1f,1f,1f);
        }
    }

    void Search()
    {
        Collider2D collider = Physics2D.OverlapCircle(transform.position, searchRadius, searchLayer);
        if (collider)
        {
            target = collider.transform;
        }
    }

    void Track()
    {
        float sqrDistance = (transform.position - target.position).sqrMagnitude;
        if(sqrDistance <= attackRadius * attackRadius)
        {
            EnemyAttack();
        }else if(sqrDistance < loseRadius * loseRadius)
        {
            moveVelocity.x = (target.position - transform.position).normalized.x * trackSpeed;

        }
        else
        {
            target = null;
        }
    }

    void EnemyAttack()
    {
        if(attackTimer >= attackInterval)
        {
            attackTimer = 0;
            _anim.Play("S_Attack1");

        }
    }

    public void Die()
    {
        
        _anim.Play("S_Die");
        
    }

    void CloseBodyAttack()
    {

    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRadius);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, searchRadius);
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere (transform.position, loseRadius);
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "PlayerAttack" && !hasDie) 
        {
            float currentHP = hpController.GetCurrentHP();
            Debug.Log("Skeleton's current HP is: " + currentHP);

            currentHP -= 20; 
            if (currentHP > 0)
            {
                
                hpController.SkeleHPChange(currentHP);
                CameraShakeManager.instance.CameraShake(impulseSource);
                bloom.SetActive(true);
                _anim.Play("S_Hurt");
            }
            else
            {
                
                if (!hasDie) 
                {
                    hasDie = true; 
                    currentHP = 0; 
                    hpController.SkeleHPChange(currentHP); 
                    bodyAttack.SetActive(false);
                    _anim.Play("S_Die");
                    Instantiate(dropedCoin, transform.position, Quaternion.identity);
                    
                }
            }
        }
    }

}
 