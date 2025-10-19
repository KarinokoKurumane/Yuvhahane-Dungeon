using System.Runtime.InteropServices;
using Unity.Burst;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Jobs;

[StructLayout(LayoutKind.Sequential)]
[BurstCompile]
public struct EnemyAttackJob : IJobParallelForTransform
{
    [ReadOnly] public Vector3 playerPosition;
    [ReadOnly] public NativeArray<float> attackRanges;
    [ReadOnly] public NativeArray<float> cooldowns;
    public NativeArray<float> timers;
    public NativeArray<bool> canAttack;
    public float deltaTime;

    public void Execute(int index, TransformAccess transform)
    {
        timers[index] += deltaTime;
        float distance = Vector3.Distance(transform.position, playerPosition);

        canAttack[index] = distance <= attackRanges[index] && timers[index] >= cooldowns[index];

        //Debug.DrawLine(transform.position, playerPosition, Color.red, 0.1f);
        //Debug.Log($"Enemy {index} → Distance: {distance}, Range: {attackRanges[index]}, CanAttack: {canAttack[index]}");

        if (canAttack[index])
        {
            //Debug.DrawLine(transform.position, playerPosition, Color.red, 0.1f);
            timers[index] = 0f;
        }
    }
}