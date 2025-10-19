using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;

public class EnemyController : MonoBehaviour
{
    public Enemy EnemyData { get; private set; } = default;
    public BoxCollider2D EnemyCollider;
    public SpriteRenderer EnemySpriteRenderer;

    public int ID = 0;
    public float BattleRank = 0f;
    public float MaxHealth = 0f;
    public float Health = 0f;
    public float Speed  = 0f;
    public float AttackSpeed = 0f;
    public float AttackTimer = 0f;

    public Transform PlayerTransform = default;
    public bool IsInUse { get; private set; }

    private VisualElement hpBar;
    bool IsCanSeeEnemyHPBar = true; // przenieœæ do globalnego systemu, zmienna zale¿na od aktywnego artefaktu

    private async void OnEnable()
    {
        if (IsCanSeeEnemyHPBar)
        {
            var uiDocument = GetComponentInChildren<UIDocument>();
            uiDocument.transform.localPosition = new Vector3(0, 1.0f, 0);
            await LoadUI(uiDocument);
            hpBar = uiDocument.rootVisualElement.Q<VisualElement>(name: "HP Bar Container").Q<VisualElement>(name: "HP Bar Element");
        }
    }

    public void Initialize(Enemy enemy)
    {
        EnemyData = enemy;

        if (EnemyData == default)
        {
            Debug.LogWarning("EnemyData is null. Please initialize the enemy using the Initialize method.");
            Initialize(RegisterData.EnemyDepartment.Enemies[(int)RegisterData.KeysDepartment.EnemyKeys.TestEnemy]);
        }

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        PlayerTransform = playerObj != null ? playerObj.transform : transform;

        EnemyCollider = GetComponent<BoxCollider2D>();
        EnemyCollider.offset = RegisterData.EnemyDepartment.ColliderData[enemy.Key].Item1;
        EnemyCollider.size = RegisterData.EnemyDepartment.ColliderData[enemy.Key].Item2;

        EnemySpriteRenderer = GetComponent<SpriteRenderer>();
        EnemySpriteRenderer.sprite = EnemyData.IGImage;

        ID = EnemyData.Key;
        MaxHealth = Health = EnemyData.Attributes.Get((int)RegisterData.KeysDepartment.AttributeKeys.Health).GetValues();
        Speed = EnemyData.Attributes.Get((int)RegisterData.KeysDepartment.AttributeKeys.Speed).GetValues() * .5f;
        AttackSpeed = AttackSpeedConverter.Convert(EnemyData.Attributes.Get((int)RegisterData.KeysDepartment.AttributeKeys.AttackSpeed).GetValues());

        BattleRank = BattleRankManager.GetRank(EnemyData.Potentials.GetTotalFactor(), EnemyData.Potentials.GetTotalIntensity());
    }

    private async Task LoadUI(UIDocument uiDocument)
    {
        while (uiDocument.rootVisualElement.panel == null)
        {
            await Task.Yield();
        }
    }

    public void TakeDamage(float damage)
    {
        Health -= damage;
        GameEventsManager.TriggerEnemyDamaged(EnemyData);

        if (IsCanSeeEnemyHPBar)
        {
            float percent = Health / MaxHealth;
            hpBar.style.width = Length.Percent(percent * 100f);
        }

        if (Health <= 0)
        {
            Die();
        }
    }

    public void Die()
    {
        GameEventsManager.TriggerOnEnemyKilled(gameObject, EnemyData, BattleRank);
    }

    //void OnDrawGizmos()
    //{
    //    var collider = GetComponent<Collider2D>();
    //    if (collider != null)
    //    {
    //        Gizmos.color = Color.red;
    //        Gizmos.DrawWireCube(collider.bounds.center, collider.bounds.size);
    //    }
    //}

    public void MarkAsUsed() => IsInUse = true;
    public void MarkAsReturned() => IsInUse = false;

    public void Reset()
    {
        EnemyData = default;
        Health = default;
        Speed = default;
        AttackTimer = default;
        BattleRank = default;
        AttackSpeed = default;
    }

    private void OnDisable()
    {
        Reset();
    }
}
