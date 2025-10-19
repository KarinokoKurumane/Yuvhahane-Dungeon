using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Jobs;

public class EnemiesController : MonoBehaviour
{
    [SerializeField] private PlayerController playerController;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private Vector3 playerPosition;

    private TransformAccessArray enemyTransform;

    private readonly List<EnemyController> activeEnemies = new();
    private readonly List<Transform> transforms = new();

    private event Action OnTransformListChanged;

    void Awake()
    {
        playerController = FindAnyObjectByType<PlayerController>();
        playerTransform = playerController.transform;
        playerPosition = playerTransform.position;

        GameEventsManager.OnEnemySpawned += HandleOnEnemySpawned;
        GameEventsManager.OnEnemyKilled += HandleOnEnemyKilled;
        GameEventsManager.OnPlayerControllerActivated += HandleOnPlayerControllerActivated;
        GameEventsManager.OnPlayerControllerDeactivated += HandleOnPlayerControllerDeactivated;

        OnTransformListChanged += PrepareTransformArray;
    }

    private void PrepareTransformArray()
    {
        if (enemyTransform.isCreated)
            enemyTransform.Dispose();

        enemyTransform = new TransformAccessArray(transforms.Count);
        for (int i = 0; i < transforms.Count; i++)
            enemyTransform.Add(transforms[i]);
    }

    void Update()
    {
        int count = activeEnemies.Count;
        playerPosition = playerTransform.position;
        /*if (transforms.Count < 1)*/ OnTransformListChanged.Invoke();

        #region MoveJob
        NativeArray<float> speeds = new(count, Allocator.TempJob);

        for (int i = 0; i < count; i++)
        {
            speeds[i] = activeEnemies[i].Speed;
        }

        EnemyMovementJob movementJob = new()
        {
            playerPosition = playerPosition,
            speeds = speeds,
            deltaTime = Time.deltaTime
        };

        JobHandle movementHandle = movementJob.Schedule(enemyTransform);
        movementHandle.Complete();

        speeds.Dispose();
        #endregion

        #region AttackJob
        if (playerController != null && playerController.isActiveAndEnabled)
        {
            NativeArray<float> attackRanges = new(count, Allocator.TempJob);
            NativeArray<float> cooldowns = new(count, Allocator.TempJob);
            NativeArray<float> timers = new(count, Allocator.TempJob);
            NativeArray<bool> canAttack = new(count, Allocator.TempJob);
            NativeArray<int> damageValues = new(count, Allocator.TempJob);

            for (int i = 0; i < count; i++)
            {
                var enemy = activeEnemies[i];
                // poprawić po zdefiniowaniu w jaki sposób określić zasięg wroga (te 1)
                // w momencie pisania tego w planach było wprowadzenie attackEffect dla wrogów
                // no ale... za dużo pierdolenia się
                attackRanges[i] = 1;
                cooldowns[i] = AttackSpeedConverter.Convert(enemy.EnemyData.Attributes.Get((int)RegisterData.KeysDepartment.AttributeKeys.AttackSpeed).GetValues());
                timers[i] = enemy.AttackTimer;
                canAttack[i] = false;
                damageValues[i] = enemy.EnemyData.Attributes.Get((int)RegisterData.KeysDepartment.AttributeKeys.Damage).GetValues();
                //Debug.LogWarning($"Enemy {i} → Range: {attackRanges[i]}, Cooldown: {cooldowns[i]}, Timer: {timers[i]}, Damage: {damageValues[i]}");
            }

            EnemyAttackJob attackJob = new()
            {
                playerPosition = playerPosition,
                attackRanges = attackRanges,
                cooldowns = cooldowns,
                timers = timers,
                canAttack = canAttack,
                deltaTime = Time.deltaTime
            };

            JobHandle attackHandle = attackJob.Schedule(enemyTransform);
            attackHandle.Complete();

            for (int i = 0; i < count; i++)
            {
                activeEnemies[i].AttackTimer = timers[i];
                if (canAttack[i])
                {
                    GameEventsManager.TriggerOnAttack(activeEnemies[i].gameObject);
                    if (playerController != null)
                        playerController.TakeDamage(damageValues[i], RegisterData.EnemyDepartment.ToDisplayInfos[activeEnemies[i].EnemyData.Key].Name);
                    else
                        Debug.LogWarning($"No playerController.");
                }
            }

            attackRanges.Dispose();
            cooldowns.Dispose();
            timers.Dispose();
            canAttack.Dispose();
            damageValues.Dispose();
        }
        #endregion
    }

    private void HandleOnPlayerControllerActivated(PlayerController playerController)
    {
        this.playerController = playerController;
    }

    private void HandleOnPlayerControllerDeactivated()
    {
        this.playerController = null;
        this.playerTransform = this.transform;
        this.playerPosition = Vector3.zero;
    }

    private void HandleOnEnemySpawned(EnemyController enemyController)
    {
        activeEnemies.Add(enemyController);
        transforms.Add(enemyController.transform);
        OnTransformListChanged?.Invoke();
    }

    private void HandleOnEnemyKilled(GameObject gameObject, Enemy enemy, float enemyBattleRank)
    {
        activeEnemies.Remove(gameObject.GetComponent<EnemyController>());
        transforms.Remove(gameObject.transform);
        OnTransformListChanged?.Invoke();
    }

    private void OnDisable()
    {
        enemyTransform.Dispose();

        GameEventsManager.OnEnemySpawned -= HandleOnEnemySpawned;
        GameEventsManager.OnEnemyKilled -= HandleOnEnemyKilled;
        GameEventsManager.OnPlayerControllerActivated -= HandleOnPlayerControllerActivated;
        GameEventsManager.OnPlayerControllerDeactivated -= HandleOnPlayerControllerDeactivated;

        OnTransformListChanged -= PrepareTransformArray;
    }
}
