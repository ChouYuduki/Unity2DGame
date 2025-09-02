using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;
using DG.Tweening;

public class BossJump : EnemyAction
{
    public float horizontalForce = 5.0f;
    public float jumpForce = 10.0f;

    public float buildTime;
    public float jumpTime;

    public string animationTriggerName;
    public bool shakeCameraOnLanding;

    private bool hasLanded;

    private Tween buildupTween;
    private Tween jumpTween;

    public override void OnStart()
    {
        buildupTween = DOVirtual.DelayedCall(buildTime, StartJump, false);
        anim.SetTrigger(animationTriggerName);
    }

    public override TaskStatus OnUpdate()
    {
        return hasLanded ? TaskStatus.Success : TaskStatus.Running;   
    }

    void StartJump()
    {
        var direction = player.transform.position.x < transform.position.x ? -1 : 1;
        rb.AddForce(new Vector2(horizontalForce * direction, jumpForce), ForceMode2D.Impulse);

        jumpTween = DOVirtual.DelayedCall(jumpTime, () =>
        {
            hasLanded = true;
            if (shakeCameraOnLanding)
            {
                Debug.Log("OnLanding!!!");
                CameraShakeManager.instance.CameraShake(player.impulseSource);
            }

        }, false);

    }

    public override void OnEnd()
    {
        buildupTween?.Kill();
        jumpTween?.Kill();
        hasLanded = false;
    }


}
