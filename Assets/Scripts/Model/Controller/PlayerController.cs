using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private SpriteRenderer _spriteRenderer = default;
    private Rigidbody2D _rigidbody = default;
    private PlayerInput _playerInput = default;
    private Character _characterData = default;
    private Weapon _weaponData = default;
    private Attributes _attributes = default;

    [Header("Character Statistics")]
    private int _level = 1;
    public int Level
    {
        get => _level;
        set
        {
            _level = value;
            GameEventsManager.TriggerOnLevelUIUpdate(value);
        }
    }
    public float BattleRank = 0;
    private XPData xp;
    private HPData health;
    [SerializeField] private float moveSpeed = default;
    [SerializeField] private float attackSpeed = default;
    [SerializeField] private float attackProgress = 0f;
    
    private Vector2 movement = default;
    private Vector2 lookDirection = Vector2.right;

    private bool canAttack = false;

    public bool isGod = false;
    public bool isAttackEnabled = true;


    public void Initialize(Character character, Weapon weapon)
    {
        _characterData = character;
        _weaponData = weapon;
        _spriteRenderer.sprite = _characterData.IGImage;
        Level = 1;
        xp = new(0, 100);
        health = new(0, 0);

        SetCharacterAttributes();

        attackSpeed = _weaponData.Attributes.Get((int)RegisterData.KeysDepartment.AttributeKeys.AttackSpeed).GetValues();

        _weaponData.OnAttack += HandleOnAttack;
        GameEventsManager.OnEnemyKilled += HandleOnEnemyKilled;
    }

    void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _rigidbody = GetComponent<Rigidbody2D>();
        _playerInput = GetComponent<PlayerInput>();

        _playerInput.actions.Disable();
        _playerInput.actions.FindAction("Move").Enable();

        _playerInput.onActionTriggered += HandleOnActionTriggered;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        canAttack = true;
    }

    // Update is called once per frame
    void Update()
    {
        _rigidbody.linearVelocity = movement * moveSpeed;

        if (isAttackEnabled && canAttack)
        {
            attackProgress += Time.deltaTime;
            if (attackProgress >= 1f / attackSpeed)
            {
                attackProgress = 0f;
                _weaponData.Attack();
            }
        }
    }

    private void SetCharacterAttributes()
    {
        _attributes = _characterData.Attributes;

        moveSpeed = _attributes.Get((int)RegisterData.KeysDepartment.AttributeKeys.Speed).GetValues();
        health.Current = health.Max = _attributes.Get((int)RegisterData.KeysDepartment.AttributeKeys.Health).GetValues();

        BattleRank = BattleRankManager.GetRank(_characterData.Potentials.GetTotalFactor(), _characterData.Potentials.GetTotalIntensity());
    }

    private void LevelUpPlayer()
    {
        Level++;
        _characterData.LevelUp();
        SetCharacterAttributes();
    }

    public void Move(InputAction.CallbackContext context)
    {
        movement = context.ReadValue<Vector2>();
        if (movement.x != 0)
        {
            _spriteRenderer.flipX = movement.x > 0;
            lookDirection = movement.x > 0 ? Vector2.right : Vector2.left;
        }
        GameEventsManager.TriggerOnPlayerMoved(transform);
    }

    public void TakeDamage(float amount, string who)
    {
        if (isGod) return;

        health.Current -= amount;

        if (health.Current <= 0)
            Die(who);
    }

    private void Die(string who)
    {
        GameEventsManager.TriggerOnGameOver();
        ResultStatistics.SetPlayerKiller(who);
        Destroy(gameObject);
    }

    private void XPCalculate(float newValue)
    {
        float reserve = xp.Current + newValue - xp.Max;

        if (reserve >= 0)
        {
            LevelUpPlayer();
            xp.Max *= 1.33f;
            xp.Current = reserve;
        }
        else
        {
            xp.Current += newValue;
        }
    }

    private void HandleOnActionTriggered(InputAction.CallbackContext context)
    {
        if (context.action.name == "Move")
            Move(context);
    }

    private void HandleOnAttack(GameObject attackEffect)
    {
        GameObject effect = Instantiate(attackEffect, transform.position, Quaternion.identity);
        effect.GetComponent<AttackEffectOld>().Initialize(_weaponData, lookDirection);
    }

    private void HandleOnEnemyKilled(GameObject enemyGameObject, Enemy enemy, float enemyBattleRank)
    {
        float _xp = BattleRankManager.GetXP(BattleRank, enemyBattleRank);
        XPCalculate(_xp);
    }

    private void OnDisable()
    {
        GameEventsManager.TriggerOnPlayerControllerDeactivated();
    }

    private void OnDestroy()
    {
        _weaponData.OnAttack -= HandleOnAttack;
        _playerInput.onActionTriggered -= HandleOnActionTriggered;
        GameEventsManager.OnEnemyKilled -= HandleOnEnemyKilled;
    }
}
