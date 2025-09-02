using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;


public class EnemyAction : Action
{
    public Rigidbody2D rb;
    public Animator anim;
    public Destructable destructable;
    public PlayerController player;

    public override void OnAwake()
    {
        rb = GetComponent<Rigidbody2D>();
        player = PlayerController.instance;
        destructable = GetComponent<Destructable>();
        anim = gameObject.GetComponentInChildren<Animator>();
    }

}
