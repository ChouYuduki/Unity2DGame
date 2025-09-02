using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BehaviorDesigner.Runtime.Tasks;

public class Shoot : EnemyAction
{
    public List<Weapon> weapons;
    public bool shakeCamera;

    public override TaskStatus OnUpdate()
    {
        foreach (var weapon in weapons)
        {
            var projectile = Object.Instantiate(weapon.projectilePrefab, weapon.weaponTrans.position,
                Quaternion.identity);
            projectile.Shooter = gameObject;

            var force = new Vector2(weapon.horizontalForce * transform.localScale.x, weapon.verticalForce);
            projectile.SetForce(force);

            if (shakeCamera)
                CameraShakeManager.instance.CameraShake(player.impulseSource);
        }

        return TaskStatus.Success;
    }

}
