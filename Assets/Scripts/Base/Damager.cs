using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class Damager : MonoBehaviour
{
    [Header("Data")]
    public float damage;
    [Header("AttackBox")]
    public Vector2 offset;
    public Vector2 size;
    public LayerMask damageableLayer;

    public ContactFilter2D _attackFilter;
    public Collider2D[] _attackableResults = new Collider2D[8];

    public Transform _playertrans;

    bool _enableDamage;
    bool _triggerDamageOnce;

    // Start is called before the first frame update
    void Start()
    {
        _attackFilter.layerMask = damageableLayer;
        _attackFilter.useLayerMask = true;
        _attackFilter.useTriggers = false;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(!_enableDamage) { return; }
        if(_triggerDamageOnce)
        {
            _enableDamage = false;
            _triggerDamageOnce = false;
        }
        Vector2 tmpOffset = offset;
        //UnityEngine.Debug.Log(_spriteRenderer.flipX);
        if (_playertrans.rotation.y < 0) tmpOffset.x *= -1;
        Vector2 center = (Vector2)transform.position + tmpOffset;
        Vector2 halfSize = size * 0.5f;
        Vector2 pointA = center - halfSize;
        Vector2 pointB = center + halfSize;

        int count = Physics2D.OverlapArea(pointA, pointB, _attackFilter, _attackableResults);

        if (count > 0)
        {
            UnityEngine.Debug.Log("count > 0");
            for (int i = 0; i < count; i++)
            {
                Collider2D collider = _attackableResults[i];
                Damagable damagable = collider.gameObject.GetComponent<Damagable>();
                if (damagable != null)
                {

                    //
                    damagable.TakeDamage(this);
                }
            }
        }
        else
        {
            UnityEngine.Debug.Log("count = 0");
        }
        
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube((Vector2)transform.position + offset, size);
    }

    public void EnableDamage()
    {
        _enableDamage = true;
    }

    public void DisableDamage()
    {
        _enableDamage = false;
        
    }

    public void TriggerDamageOnce()
    {
           
        _enableDamage = true;
        _triggerDamageOnce = true;
    }
}
