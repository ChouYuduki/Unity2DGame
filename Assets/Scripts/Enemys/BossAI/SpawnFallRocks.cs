using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BehaviorDesigner.Runtime.Tasks;

public class SpawnFallRocks : EnemyAction
{
    public Collider2D spawnAreaCollider;
    public AbstractProjectile rockPrefab;
    public int spawnCount = 4;
    public float spawnInterval = 0.3f;

    public override TaskStatus OnUpdate()
    {
        var sequence = DOTween.Sequence();
        for (int i = 0; i < spawnCount; i++)
        {
            sequence.AppendCallback(SpawnRock);
            sequence.AppendInterval(spawnInterval);
        }

        return TaskStatus.Success;
    }

    private void SpawnRock()
    {
        var randomX = Random.Range(spawnAreaCollider.bounds.min.x, spawnAreaCollider.bounds.max.x);
        var rock = Object.Instantiate(rockPrefab, new Vector3(randomX, spawnAreaCollider.bounds.min.y),
            Quaternion.identity);
        rock.SetForce(Vector2.zero);
    }
}
