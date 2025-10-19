using System.Runtime.InteropServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

[StructLayout(LayoutKind.Sequential)]
[BurstCompile]
public struct EnemyMovementJob : IJobParallelForTransform
{
    [ReadOnly] public Vector3 playerPosition;
    [ReadOnly] public float deltaTime;

    [ReadOnly] public NativeArray<float> speeds;

    public void Execute(int index, TransformAccess transform)
    {
        float distance = math.distance(transform.position, playerPosition);

        if (distance > 0.1f)
        {
            Vector3 direction = math.normalize(playerPosition - transform.position);
            transform.position += direction * speeds[index] * deltaTime;
        }
    }
}