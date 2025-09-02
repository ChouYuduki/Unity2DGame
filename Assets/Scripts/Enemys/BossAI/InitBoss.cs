using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

public class InitBoss : EnemyAction
{
    public override TaskStatus OnUpdate()
    {
        GUIManager.Instance.ShowBossName(GetComponent<BossConfig>().bossName);
        return TaskStatus.Success;
    }
}
