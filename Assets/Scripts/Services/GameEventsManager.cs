using System;
using UnityEngine;
using static RegisterData;

/// <summary>
/// Zbiór zdarzeñ gry, takich jak zabicie lub uszkodzenie wroga. No i wiele innych w przysz³oœci.
/// </summary>
public static class GameEventsManager
{
    public static event Action<Enemy> OnEnemyDamaged;
    public static void TriggerEnemyDamaged(Enemy enemy) => OnEnemyDamaged?.Invoke(enemy);

    public static event Action<int> OnKillConuted;
    public static void TriggerKillCounted(int count) => OnKillConuted?.Invoke(count);

    public static event Action<CombatItemBehaviour> OnLevelUpItem;
    public static void TriggerLevelUpItem(CombatItemBehaviour item) => OnLevelUpItem?.Invoke(item);

    public static event Action<int> OnAugmentInstalled;
    public static void TriggerOnAugmentInstalled(int augmentID) => OnAugmentInstalled?.Invoke(augmentID);

    public static event Action<GameObject> OnAttack;
    public static void TriggerOnAttack(GameObject attackEffect) => OnAttack?.Invoke(attackEffect);


    public static event Action<EnemyController> OnEnemySpawned;
    public static void TriggerOnEnemySpawned(EnemyController enemyController = default) => OnEnemySpawned?.Invoke(enemyController);

    public static event Action<EnemyController> OnEnemyReturned;
    public static void TriggerOnEnemyReturned(EnemyController enemyController = default) => OnEnemyReturned?.Invoke(enemyController);

    // weapon event
    // reakcja na atak broni¹
    public static event Action<KeysDepartment.WeaponEffectKeys> OnWeaponAttack;
    public static void TriggerOnWeaponAttack(KeysDepartment.WeaponEffectKeys weaponEffectKeys) => OnWeaponAttack?.Invoke(weaponEffectKeys);

    // ui event
    // reakcja na wybranie broni dla kontrolera
    public static event Action<Weapon> OnWeaponSelected;
    public static void TriggerOnWeaponSelected(Weapon weapon) => OnWeaponSelected?.Invoke(weapon);
    // reakcja na wybranie broni dla UI
    public static event Action<Weapon> OnWeaponConfirmed;
    public static void TriggerOnWeaponConfirmed(Weapon weapon) => OnWeaponConfirmed?.Invoke(weapon);

    public static event Action OnButtonClicked;
    public static void TriggerOnButtonClicked() => OnButtonClicked?.Invoke();

    /// <summary>
    /// Zdarzenie wywo³ywane po zaktualizowaniu poziomu na³adowania Burst (bonus do dropu).
    /// </summary>
    public static event Action<float> OnBurstLevelUpadated;
    /// <summary>
    /// Wymusza wywo³anie zdarzenia po zaktualizowaniu poziomu na³adowania Burst (bonus do dropu).
    /// </summary>
    /// <param name="value"></param>
    public static void TriggerOnBurstLevelUpadated(float value) => OnBurstLevelUpadated?.Invoke(value);

    /// <summary>
    /// Zdarzenie wywo³ywane po zaktualizowaniu odliczania do resetu Burst.
    /// </summary>
    public static event Action<float> OnBurstCooldownUpdated;
    /// <summary>
    /// Wymusza wywo³anie zdarzenia po zaktualizowaniu odliczania do resetu Burst.
    /// </summary>
    /// <param name="value"></param>
    public static void TriggerOnBurstCooldownUpdated(float value) => OnBurstCooldownUpdated?.Invoke(value);

    /// <summary>
    /// Zdarzenie wywo³ywane po za³adowaniu sceny.
    /// </summary>
    public static event Action OnSceneLoaded;
    /// <summary>
    /// Wymusza wywo³anie zdarzenia po za³adowaniu sceny.
    /// </summary>
    public static void TriggerOnSceneLoaded() => OnSceneLoaded?.Invoke();

    // wymuszenie aktualizacji UI dla lvl gracza
    public static event Action<int> OnLevelUIUpdate;
    public static void TriggerOnLevelUIUpdate(int level) => OnLevelUIUpdate?.Invoke(level);

    // wymuszenie aktualizacji UI dla XP gracza
    public static event Action<XPData> OnXPUIUpdate;
    public static void TriggerOnXPUIUpdate(XPData xp) => OnXPUIUpdate?.Invoke(xp);

    // wymuszenie aktualizacji UI dla HP gracza
    public static event Action<HPData> OnHPUIUpdate;
    public static void TriggerOnHPUIUpdate(HPData hp) => OnHPUIUpdate?.Invoke(hp);

    /// <summary>
    /// Zdarzenie wywo³ywane po prze³¹czeniu stanu pauzy gry.
    /// </summary>
    public static event Action<bool> OnPauseToggled;

    /// <summary>
    /// Wymusza wywo³anie zdarzenia po prze³¹czeniu stanu pauzy gry.
    /// </summary>
    /// <param name="isPaused"></param>
    public static void TriggerOnPauseToggled(bool isPaused) => OnPauseToggled?.Invoke(isPaused);

    /// <summary>
    /// Zdarzenie wywo³ywane w celu wymuszenia aktualizacji interfejsu u¿ytkownika dotycz¹cego pieniêdzy gracza.
    /// </summary>
    public static event Action<int> OnMoneyUIUpdate;
    /// <summary>
    /// Wymusza aktualizacjê interfejsu u¿ytkownika dotycz¹cego pieniêdzy gracza, przekazuj¹c aktualn¹ wartoœæ pieniêdzy.
    /// </summary>
    /// <param name="value">Aktualna iloœæ pieniêdzy</param>
    public static void TriggerOnMoneyUIUpdate(int value) => OnMoneyUIUpdate?.Invoke(value);

    /// <summary>
    /// Zdarzenie wywo³ywane w celu wymuszenia aktualizacji interfejsu u¿ytkownika dotycz¹cego doœwiadczenia bojowego (Combat XP) gracza.
    /// </summary>
    public static event Action<int> OnCombatXPUIUpdate;
    /// <summary>
    /// Wymusza aktualizacjê interfejsu u¿ytkownika dotycz¹cego doœwiadczenia bojowego (Combat XP) gracza, przekazuj¹c aktualn¹ wartoœæ Combat XP.
    /// </summary>
    /// <param name="value">Aktualna iloœæ doœwiadczenia bojowego</param>
    public static void TriggerOnCombatXPUIUpdate(int value) => OnCombatXPUIUpdate?.Invoke(value);

    // zebranie kasy
    public static event Action<int> OnMoneyCollected;
    public static void TriggerOnMoneyCollected(int amount) => OnMoneyCollected?.Invoke(amount);

    // zebranie expa
    public static event Action<int> OnXPCollected;
    public static void TriggerOnXPCollected(int amount) => OnXPCollected?.Invoke(amount);

    // przyciski
    /// <summary>
    /// Zdarzenie wywo³ane w celu wymuszenia reakcji na naciœniêcie przycisku powrotu do menu g³ównego z resultScreen
    /// </summary>
    public static event Action OnReturnToMainMenuClicked;
    /// <summary>
    /// Wymusza event reakcji na naciœciênie przycisku powrotu do menu g³ównego
    /// </summary>
    public static void TriggerOnReturnToMainMenuClicked() => OnReturnToMainMenuClicked?.Invoke();

    // reakcja na zabicie wroga
    public static event Action<GameObject, Enemy, float> OnEnemyKilled;
    public static void TriggerOnEnemyKilled(GameObject gameObject, Enemy enemy, float battleRank) => OnEnemyKilled?.Invoke(gameObject, enemy, battleRank);

    public static event Action OnGameOver;
    public static void TriggerOnGameOver() => OnGameOver?.Invoke();

    public static event Action<PlayerController> OnPlayerControllerActivated;
    public static void TriggerOnPlayerControllerActivated(PlayerController playerController) => OnPlayerControllerActivated?.Invoke(playerController);

    public static event Action OnPlayerControllerDeactivated;
    public static void TriggerOnPlayerControllerDeactivated() => OnPlayerControllerDeactivated?.Invoke();

    public static event Action<Transform> OnPlayerMoved;
    public static void TriggerOnPlayerMoved(Transform transform) => OnPlayerMoved?.Invoke(transform);

    public static event Action<int> On5minPassed;
    public static void TriggerOn5minPassed(int minutes) => On5minPassed?.Invoke(minutes);

    public static event Action<int> On10minPassed;
    public static void TriggerOn10minPassed(int minutes) => On10minPassed?.Invoke(minutes);

    public static event Action<int> OnBRMapIncreased;
    public static void TriggerOnBRMapIncreased(int amount) => OnBRMapIncreased?.Invoke(amount);
}
