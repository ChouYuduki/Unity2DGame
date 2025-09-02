using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerGroundDetector : MonoBehaviour
{
    [SerializeField] float deteRadius = 0.1f;  // detection Radius
    [SerializeField] LayerMask groundLayer;

    Collider2D[] colliders = new Collider2D[1];

    /*
    public bool IsGrounded
    {
        get
        {
           return Physics.OverlapSphereNonAlloc(transform.position,
                deteRadius, colliders, groundLayer) != 0;
            // when the above is not 0, return true, means overlaped
        }
    } 
    */

    // the above is bit complicated , use the following Expression-bodied members:
    public bool IsGrounded => Physics2D.OverlapCircleNonAlloc(transform.position, deteRadius,
        colliders, groundLayer) != 0;

    private void OnDrawGizmos()
    {
        Gizmos.color = IsGrounded ? Color.green : Color.red;
        Gizmos.DrawWireSphere(transform.position, deteRadius);
    }


}
