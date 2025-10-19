using UnityEngine;
using static RegisterData;

/// <summary>
/// Reprezentuje efekt ataku generowany przez broñ.
/// Obs³uguje grafikê, kierunek, czas trwania oraz logikê trafienia.
/// </summary>
public class AttackEffectOld : MonoBehaviour
{
    /// <summary>
    /// Dane broni, z której pochodzi efekt ataku.
    /// U¿ywane do pobierania statystyk takich jak obra¿enia, penetracja, szybkoœæ pocisku.
    /// </summary>
    private Weapon weaponData;

    /// <summary>
    /// Czas trwania efektu ataku przed jego automatycznym zniszczeniem.
    /// </summary>
    private float attackDuration = 1f;

    /// <summary>
    /// Liczba trafieñ, które efekt mo¿e wykonaæ zanim zostanie zniszczony.
    /// Bazuje na statystyce penetracji broni.
    /// </summary>
    private float piercing = 1f;

    /// <summary>
    /// Komponent odpowiedzialny za wyœwietlanie grafiki efektu.
    /// </summary>
    private SpriteRenderer spriteRenderer;

    /// <summary>
    /// Inicjalizuje efekt ataku na podstawie danych broni i kierunku.
    /// Ustawia grafikê, kierunek, czas trwania oraz zachowanie zale¿ne od typu ataku.
    /// </summary>
    /// <param name="weapon">Obiekt broni, z której pochodzi atak.</param>
    /// <param name="direction">Kierunek, w którym efekt ma siê poruszaæ.</param>
    public void Initialize(Weapon weapon, Vector2 direction)
    {
        weaponData = weapon;
        piercing = weaponData.Attributes.Get((int)KeysDepartment.AttributeKeys.Penetration).GetValues();

        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.flipX = direction.x < 0;

        if (weapon.AttackTypes.HasFlag(KeysDepartment.WeaponEffectKeys.swordSlash))
        {
            MeleeAttackBehaviour();
            spriteRenderer.sprite = ArtDepartment.RegistredSprites[KeysDepartment.WeaponEffectKeys.swordSlash];
        }

        if (weapon.AttackTypes.HasFlag(KeysDepartment.WeaponEffectKeys.arrow))
        {
            RangedAttackBehaviour(direction);
            spriteRenderer.sprite = ArtDepartment.RegistredSprites[KeysDepartment.WeaponEffectKeys.arrow];
        }
    }

    /// <summary>
    /// Wywo³ywane automatycznie po utworzeniu obiektu.
    /// Ustawia zniszczenie efektu po up³ywie czasu trwania.
    /// </summary>
    void Start()
    {
        Destroy(gameObject, attackDuration);
    }

    /// <summary>
    /// Obs³uguje kolizjê efektu ataku z przeciwnikiem.
    /// Zadaje obra¿enia i obs³uguje logikê penetracji.
    /// </summary>
    /// <param name="collision">Obiekt, z którym nast¹pi³a kolizja.</param>
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent<EnemyController>(out var enemy))
        {
            float damage = weaponData.Attributes.Get((int)KeysDepartment.AttributeKeys.Damage).GetValues();
            enemy.TakeDamage(damage);
            //Debug.Log("Dealt " + damage + " damage to " + collision.gameObject.name);

            if (piercing >= 1f)
            {
                Destroy(gameObject);
            }
            else
            {
                piercing -= 1f;
            }
        }
    }

    /// <summary>
    /// Konfiguruje efekt ataku dla broni wrêcz.
    /// Ustawia czas trwania i skalê obiektu.
    /// </summary>
    private void MeleeAttackBehaviour()
    {
        attackDuration = 0.2f;
        transform.localScale = new Vector3(0.4f, 0.4f, 1f);
    }

    /// <summary>
    /// Konfiguruje efekt ataku dla broni dystansowej.
    /// Ustawia czas trwania, skalê oraz prêdkoœæ pocisku.
    /// </summary>
    /// <param name="direction">Kierunek, w którym pocisk ma siê poruszaæ.</param>
    private void RangedAttackBehaviour(Vector2 direction)
    {
        attackDuration = 2f;
        transform.localScale = new Vector3(0.05f, 0.05f, 1f);
        GetComponent<Rigidbody2D>().linearVelocity = direction.normalized * weaponData.Attributes.Get((int)KeysDepartment.AttributeKeys.ProjectileSpeed).GetValues();
    }
}