using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

public class PlayParticles : EnemyAction
{
    public ParticleSystem effect;
    public override TaskStatus OnUpdate()
    {
        EffectManager.Instance.PlayOneShot(effect, transform.position);
        return TaskStatus.Success;
    }
}
