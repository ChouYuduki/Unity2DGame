using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BehaviorDesigner.Runtime.Tasks;

public class DestroyBoss : EnemyAction
{
    private bool isDestroyed;

    // Start is called before the first frame update
    public override void OnStart()
    {
        // effect
        isDestroyed = true;
        Object.Destroy(gameObject);
    }

    public override TaskStatus OnUpdate()
    {
        return isDestroyed ? TaskStatus.Success : TaskStatus.Running;
    }
}
