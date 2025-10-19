using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;
using UnityEngine.UIElements;

public static class RegisterData
{
    public static readonly string ControllerSaveKey = "bb14-1025-a17a";
    public static readonly string GameVersion = "2510191410"; // zmieniając tę wartość, należy dodać ją do SupportedSaveVersions w VersionDepartment
    public static readonly string ConfigFileName = "config.json";
    public static readonly string GameFolderName = "Yuvhahane Dungeon";
    public static readonly string SaveFolderName = "Instance";
    public static readonly string SaveGameFileName = "instance.dat";
    public static readonly string SaveFilePlayer = "b0.a1aa"; // Zapis gracza
    public static readonly string SaveFileCharacters = "aa.b29a"; // Zapis postaci
    public static readonly string SaveFileScenes = "cc.a196"; // Zapis scen

    public static class VersionDepartment
    {
        // wzorzec wersji: YYMMDDVVCC (Year, Month, Day, Version - Controll)
        // YY - dwie ostatnie cyfry roku, MM - miesiąc (01-12), DD - dzień (01-31), VV - wersja główna (00-99), CC - wersja kontrolna (00-99)
        // VV - 10 - 19 i 80 - 99 -> prereview, 20 - 49 -> alpha, 50 - 79 -> beta, 00 - 09 -> release
        // CC - 1 cyfra to etap, 2 cyfra to poprawki błędów
        // etap - postęp prac nad grą według harmonogramu (którego jeszcze nie zrobiłem)
        public static readonly HashSet<string> SupportedSaveVersions = new()
        {
            "2510191410" // wersja początkowa
        };

        public static bool IsVersionSupported(string version)
        {
            return SupportedSaveVersions.Contains(version);
        }
    }

    public static class RecordingData
    {
        private static int _globalIDCounter = 0;
        public static HashSet<WeakReference<object>> IDOwners { get; } = new HashSet<WeakReference<object>>();
        public static int SetID(object caller)
        {
            IDOwners.Add(new WeakReference<object>(caller));
            return _globalIDCounter++;
        }
    }

    public static class KeysDepartment
    {
        public enum FactorKeys : int
        {
            TestFactor = -1,
            Strength,
            Condition,
            Dexterity,
            Perception,
            Wisdom
        }

        public enum AttributeKeys : int
        {
            TestAttribute = 100000,
            AttackSpeed,
            Damage,
            Armor,
            Penetration,
            Range,
            Accuracy,
            Speed,
            Charisma,
            Luck,
            Knowledge,
            Health,
            ProjectileSpeed,
            ProjectileAmount
        }

        public enum CharacterKeys
        {
            TestCharacter = 200000,
            character_1,
            character_2,
            character_3
        }

        public enum WeaponKeys : int
        {
            TestWeapon = 300000,
            sword1,
            sword2,
            sword3,
            axe1,
            bow1,
            bow2,
            bow3,
            bow4
        }

        public enum EnemyKeys : int
        {
            TestEnemy = 400000,
            enemy_normal_1,
            enemy_normal_2,
            enemy_normal_3,
            enemy_normal_4,
            enemy_normal_5,
            enemy_normal_6,
            enemy_normal_7,
            enemy_elite_1,
            enemy_elite_2,
            enemy_elite_3,
            enemy_elite_4,
            enemy_boss_1,
            enemy_boss_2
        }

        public enum WeaponEffectKeys
        {
            TestWeaponEffect = 30000,
            swordSlash,
            arrow
        }

        public enum AugmentKeys
        {
            TestAugment = 500000,
            augment1
        }

        public static int SetKey(Enum key)
        {
            return Convert.ToInt32(key);
        }
    }

    public static class ArtDepartment
    {
        public static SpriteAtlas SpriteAtlasEnemies = Resources.Load<SpriteAtlas>("Arts/Sprites/Enemies/Enemies");

        public static readonly Dictionary<Enum, Sprite> RegistredSprites = new()
        {
            { KeysDepartment.WeaponEffectKeys.swordSlash, Resources.Load<Sprite>("Arts/Sprites/WeaponEffect/swordSlash") },
            { KeysDepartment.WeaponEffectKeys.arrow, Resources.Load<Sprite>("Arts/Sprites/WeaponEffect/arrow") },
            { KeysDepartment.EnemyKeys.enemy_normal_1, SpriteAtlasEnemies.GetSprite("enemyArcher") },
            { KeysDepartment.EnemyKeys.enemy_normal_2, SpriteAtlasEnemies.GetSprite("enemyFly") },
            { KeysDepartment.EnemyKeys.enemy_normal_3, SpriteAtlasEnemies.GetSprite("enemySnail") },
            { KeysDepartment.EnemyKeys.enemy_normal_4, SpriteAtlasEnemies.GetSprite("enemySword1") },
            { KeysDepartment.EnemyKeys.enemy_normal_5, SpriteAtlasEnemies.GetSprite("enemySword2") },
            { KeysDepartment.EnemyKeys.enemy_normal_6, SpriteAtlasEnemies.GetSprite("enemySword3") },
            { KeysDepartment.EnemyKeys.enemy_normal_7, SpriteAtlasEnemies.GetSprite("enemySword4") },
            { KeysDepartment.EnemyKeys.enemy_elite_1, SpriteAtlasEnemies.GetSprite("enemyMiBoss2") },
            { KeysDepartment.EnemyKeys.enemy_elite_2, SpriteAtlasEnemies.GetSprite("enemyMiBoss1") },
            { KeysDepartment.EnemyKeys.enemy_elite_3, SpriteAtlasEnemies.GetSprite("enemyMiBoss3") },
            { KeysDepartment.EnemyKeys.enemy_elite_4, SpriteAtlasEnemies.GetSprite("enemyMiBoss4") },
            { KeysDepartment.EnemyKeys.enemy_boss_1, SpriteAtlasEnemies.GetSprite("enemyBoss1") },
            { KeysDepartment.EnemyKeys.enemy_boss_2, SpriteAtlasEnemies.GetSprite("enemyBoss2") },
            { KeysDepartment.CharacterKeys.character_1, Resources.Load<Sprite>("Arts/Sprites/Characters/postacA_sprite") },
            { KeysDepartment.CharacterKeys.character_2, Resources.Load<Sprite>("Arts/Sprites/Characters/postacB_sprite") },
            { KeysDepartment.CharacterKeys.character_3, Resources.Load<Sprite>("Arts/Sprites/Characters/postacC_sprite") }
        };

        public static readonly Dictionary<Enum, Texture2D> RegistredTextures = new(3)
        {
            { KeysDepartment.CharacterKeys.character_1, Resources.Load<Texture2D>("Arts/Characters/postacA") },
            { KeysDepartment.CharacterKeys.character_2, Resources.Load<Texture2D>("Arts/Characters/postacB") },
            { KeysDepartment.CharacterKeys.character_3, Resources.Load<Texture2D>("Arts/Characters/postacC") },
            { KeysDepartment.WeaponKeys.sword1, Resources.Load<Texture2D>("Arts/Weapons/sword_ai1") },
            { KeysDepartment.WeaponKeys.sword2, Resources.Load<Texture2D>("Arts/Weapons/sword_ai2") },
            { KeysDepartment.WeaponKeys.sword3, Resources.Load<Texture2D>("Arts/Weapons/sword_ai3") },
            { KeysDepartment.WeaponKeys.axe1, Resources.Load<Texture2D>("Arts/Weapons/axe_ai1") },
            { KeysDepartment.WeaponKeys.bow1, Resources.Load<Texture2D>("Arts/Weapons/bow_ai1") },
            { KeysDepartment.WeaponKeys.bow2, Resources.Load<Texture2D>("Arts/Weapons/bow_ai2") },
            { KeysDepartment.WeaponKeys.bow3, Resources.Load<Texture2D>("Arts/Weapons/bow_ai3") },
            { KeysDepartment.WeaponKeys.bow4, Resources.Load<Texture2D>("Arts/Weapons/bow_ai4") }
        };
    }

    public static class AttributeDepartment
    {
        public static readonly Dictionary<int, ToDisplayValues> ToDisplayInfos = new(13)
        {
            { (int)KeysDepartment.AttributeKeys.AttackSpeed, new("Attack Speed", "Determines how quickly SDCharacter character can attack.") },
            { (int)KeysDepartment.AttributeKeys.Damage, new("Damage", "The amount of damage dealt to an enemy.") },
            { (int)KeysDepartment.AttributeKeys.Armor, new("Armor", "Reduces the amount of damage taken from attacks.") },
            { (int)KeysDepartment.AttributeKeys.Penetration, new("Penetration", "Ignores SDCharacter portion of the enemy's armor when attacking.") },
            { (int)KeysDepartment.AttributeKeys.Range, new("Range", "The distance from which SDCharacter character can attack.") },
            { (int)KeysDepartment.AttributeKeys.Accuracy, new("Accuracy", "Determines the likelihood of hitting SDCharacter target.") },
            { (int)KeysDepartment.AttributeKeys.Speed, new("Speed", "Affects movement speed and turn order in combat.") },
            { (int)KeysDepartment.AttributeKeys.Charisma, new("Charisma", "Influences interactions with NPCs and can affect quest outcomes.") },
            { (int)KeysDepartment.AttributeKeys.Luck, new("Luck", "Affects random events, loot drops, and critical hit chances.") },
            { (int)KeysDepartment.AttributeKeys.Knowledge, new("Knowledge", "Impacts the ability to learn new skills and understand complex concepts.") },
            { (int)KeysDepartment.AttributeKeys.Health, new("Health", "Represents the vitality of SDCharacter character. When it reaches zero, the character is defeated.") },
            { (int)KeysDepartment.AttributeKeys.ProjectileSpeed, new("Projectile Speed", "") },
            { (int)KeysDepartment.AttributeKeys.ProjectileAmount, new("Projectile Amount", "") },
        };

        /// <summary>
        /// Należy pamiętać, że atrybuty broni w żaden sposób nie są powiązane z potencjałami postaci
        /// Dlatego ich wartość jest zależna od przekazanago słownika
        /// Jeśli w przekazanym słowniku nie ma wartości dla danego atrybutu, ustawiana jest wartość domyślna 1
        /// Więc jeśli dla broni nie zostanie przekazana wartość Damage, to obrażenia broni będą wynosić 1
        /// </summary>
        public static readonly List<int> WeaponAttributes = new()
        {
            (int)KeysDepartment.AttributeKeys.AttackSpeed,
            (int)KeysDepartment.AttributeKeys.Damage,
            (int)KeysDepartment.AttributeKeys.Range,
            (int)KeysDepartment.AttributeKeys.Penetration,
            (int)KeysDepartment.AttributeKeys.Accuracy,
            (int)KeysDepartment.AttributeKeys.ProjectileSpeed,
            (int)KeysDepartment.AttributeKeys.ProjectileAmount
        };

        private static readonly Dictionary<int, Attribute> _attributes = new(13)
        {
            { (int)KeysDepartment.AttributeKeys.AttackSpeed, new Attribute((int) KeysDepartment.AttributeKeys.AttackSpeed) },
            { (int)KeysDepartment.AttributeKeys.Damage, new Attribute((int) KeysDepartment.AttributeKeys.Damage) },
            { (int)KeysDepartment.AttributeKeys.Armor, new Attribute((int) KeysDepartment.AttributeKeys.Armor) },
            { (int)KeysDepartment.AttributeKeys.Penetration, new Attribute((int) KeysDepartment.AttributeKeys.Penetration) },
            { (int)KeysDepartment.AttributeKeys.Range, new Attribute((int) KeysDepartment.AttributeKeys.Range) },
            { (int)KeysDepartment.AttributeKeys.Accuracy, new Attribute((int) KeysDepartment.AttributeKeys.Accuracy) },
            { (int)KeysDepartment.AttributeKeys.Speed, new Attribute((int) KeysDepartment.AttributeKeys.Speed) },
            { (int)KeysDepartment.AttributeKeys.Charisma, new Attribute((int) KeysDepartment.AttributeKeys.Charisma) },
            { (int)KeysDepartment.AttributeKeys.Luck, new Attribute((int) KeysDepartment.AttributeKeys.Luck) },
            { (int)KeysDepartment.AttributeKeys.Knowledge, new Attribute((int) KeysDepartment.AttributeKeys.Knowledge) },
            { (int)KeysDepartment.AttributeKeys.Health, new Attribute((int) KeysDepartment.AttributeKeys.Health) },
            { (int)KeysDepartment.AttributeKeys.ProjectileSpeed, new Attribute((int) KeysDepartment.AttributeKeys.ProjectileSpeed) },
            { (int)KeysDepartment.AttributeKeys.ProjectileAmount, new Attribute((int) KeysDepartment.AttributeKeys.ProjectileAmount) }
        };

        public static Attribute InitializeAttribute(int key, int value)
        {
            if (_attributes.ContainsKey(key))
            {
                var attr = _attributes[key];
                return new Attribute(attr.Key, value);
            }
            return null;
        }
    }

    public static class AugmentDeapartment
    {
        internal static readonly Dictionary<int, ToDisplayValues> ToDisplayInfos = new(1)
        {
            { (int)KeysDepartment.AugmentKeys.augment1, new("Test name", "Test desc") }
        };

        public static readonly Dictionary<int, Augment> Augments = new(1)
        {
            { (int)KeysDepartment.AugmentKeys.augment1, new((int) KeysDepartment.AugmentKeys.augment1, TierEnums.Tiers.T0, 1, new Dictionary<int, AugmentModifier>{{(int)KeysDepartment.AttributeKeys.Range, new AugmentModifier(10f, AttributeModifierEnums.ValueTypes.Flat)}}, default, default ) }
        };
    }

    public static class CharacterDepartment
    {
        public static readonly Dictionary<int, ToDisplayValues> ToDisplayInfos = new(3)
        {
            { (int)KeysDepartment.CharacterKeys.character_1, new("Sutevhane Yotoule", "The planned description will appear here in the near future.") },
            { (int)KeysDepartment.CharacterKeys.character_2, new("Henurihe II Herugosovhe", "The planned description will appear here in the near future.") },
            { (int)KeysDepartment.CharacterKeys.character_3, new("Emilya Laoubiene", "The planned description will appear here in the near future.") }
        };

        public static readonly Dictionary<int, PotentialsWeight> Weights = new(3)
        {
            { (int)KeysDepartment.CharacterKeys.character_1, new( new float[] { 0.4f, 0.2f, 0.2f, 0.1f, 0.1f } ) },
            { (int)KeysDepartment.CharacterKeys.character_2, new( new float[] { 0.2f, 0.4f, 0.2f, 0.1f, 0.1f } ) },
            { (int)KeysDepartment.CharacterKeys.character_3, new( new float[] { 0.1f, 0.1f, 0.4f, 0.2f, 0.2f } ) }
        };

        public static readonly Dictionary<int, PotentialsValues<int>> InitialPotentials = new(3)
        {
            /* klucz postaci || tablice : Factors, coef || wartości : S, C, D, P, W*/
            { (int)KeysDepartment.CharacterKeys.character_1, new( new int[] { 2, 2, 1, 1, 1 }, new int[] { 5, 10, 1, 1, 1 } ) },
            { (int)KeysDepartment.CharacterKeys.character_2, new( new int[] { 2, 1, 1, 1, 1 }, new int[] { 4, 7, 2, 1, 1 } ) },
            { (int)KeysDepartment.CharacterKeys.character_3, new( new int[] { 1, 1, 2, 2, 1 }, new int[] { 2, 5, 2, 5, 1 } ) }
        };

        public static readonly Dictionary<int, List<DedicatedWeaponsData>> characterDedicatedWeapons = new(3)
        {
            { (int)KeysDepartment.CharacterKeys.character_1, new() { new((int)KeysDepartment.WeaponKeys.sword1, true), new((int)KeysDepartment.WeaponKeys.sword2, true) } },
            { (int)KeysDepartment.CharacterKeys.character_2, new() { new((int)KeysDepartment.WeaponKeys.sword2, true), new((int)KeysDepartment.WeaponKeys.sword3, true), new((int)KeysDepartment.WeaponKeys.axe1, false), new((int)KeysDepartment.WeaponKeys.bow1, false) } },
            { (int)KeysDepartment.CharacterKeys.character_3, new() { new((int)KeysDepartment.WeaponKeys.bow1, true), new((int)KeysDepartment.WeaponKeys.bow2, true), new((int)KeysDepartment.WeaponKeys.bow3, false) } }
        };

        public static Dictionary<int, Character> Characters = new(3)
        {
            { (int)KeysDepartment.CharacterKeys.character_1, new((int)KeysDepartment.CharacterKeys.character_1, CharacterEnums.CharacterTypes.Player, true, InitialPotentials[(int)KeysDepartment.CharacterKeys.character_1]) },
            { (int)KeysDepartment.CharacterKeys.character_2, new((int)KeysDepartment.CharacterKeys.character_2, CharacterEnums.CharacterTypes.Player, false, InitialPotentials[(int)KeysDepartment.CharacterKeys.character_2]) },
            { (int)KeysDepartment.CharacterKeys.character_3, new((int)KeysDepartment.CharacterKeys.character_3, CharacterEnums.CharacterTypes.Player, true, InitialPotentials[(int)KeysDepartment.CharacterKeys.character_3]) }
        };

        public static IEnumerable<int> GetUnlockedCharacterWeapons(int characterID)
        {
            foreach (DedicatedWeaponsData weapon in characterDedicatedWeapons[characterID])
            {
                if (weapon.IsUnlock)
                    yield return weapon.WeaponKey;
            }
        }

        public static IEnumerable<Character> GetUnlockedCharacters()
        {
            foreach (Character character in Characters.Values)
            {
                if (character.isUnlock)
                    yield return character;
            }
        }
    }

    public static class EnemyDepartment
    {
        public static readonly Dictionary<int, ToDisplayValues> ToDisplayInfos = new()
        {
            { (int)KeysDepartment.EnemyKeys.enemy_normal_1, new("Dead Archer", "The planned description will appear here in the near future.") },
            { (int)KeysDepartment.EnemyKeys.enemy_normal_2, new("Dead Fly", "The planned description will appear here in the near future.") },
            { (int)KeysDepartment.EnemyKeys.enemy_normal_3, new("Dead Snail", "The planned description will appear here in the near future.") },
            { (int)KeysDepartment.EnemyKeys.enemy_normal_4, new("Dead Heavy Swordsman", "The planned description will appear here in the near future.") },
            { (int)KeysDepartment.EnemyKeys.enemy_normal_5, new("Dead Lite Swordsman", "The planned description will appear here in the near future.") },
            { (int)KeysDepartment.EnemyKeys.enemy_normal_6, new("Dead Swordsman with litle shield", "The planned description will appear here in the near future.") },
            { (int)KeysDepartment.EnemyKeys.enemy_normal_7, new("Dead Swordsman with medium shield", "The planned description will appear here in the near future.") },
            { (int)KeysDepartment.EnemyKeys.enemy_elite_1, new("The Black", "The planned description will appear here in the near future.") },
            { (int)KeysDepartment.EnemyKeys.enemy_elite_2, new("Dead Flyspider", "The planned description will appear here in the near future.") },
            { (int)KeysDepartment.EnemyKeys.enemy_elite_3, new("The Shield", "The planned description will appear here in the near future.") },
            { (int)KeysDepartment.EnemyKeys.enemy_elite_4, new("The Hands", "The planned description will appear here in the near future.") },
            { (int)KeysDepartment.EnemyKeys.enemy_boss_1, new("The Treeayes", "The planned description will appear here in the near future.") },
            { (int)KeysDepartment.EnemyKeys.enemy_boss_2, new("The Giant", "The planned description will appear here in the near future.") }
        };

        public static readonly Dictionary<int, PotentialsWeight> EnemyPotentialsWeight = new()
        {
            // suma każdego 1 i 2 elementu w indeksie z osobna nie może przekroczyć 1 => {x1, y1}, {x2, y2}, {x3, y3} => x1+x2+x3 = 1; y1+y2+y3 = 1
            // wyższa wartość oznacza więcej punktów w danym czywnniku i współczynniku
            // wartość współczynników wpływa na atrybuty, SDCharacter czynnik na maksymalny poziom współczynnika
            // 1 elemet to czynnik, 2 to współczynnik. Indexy => siła, kondycja, zręczność
            { (int)KeysDepartment.EnemyKeys.enemy_normal_1, new(new PotentialsValues<float>(new float[] { 0.4f, 0.2f, 0.4f }, new float[] { 0.4f, 0.2f, 0.4f } ))},
            { (int)KeysDepartment.EnemyKeys.enemy_normal_2, new(new PotentialsValues<float>(new float[] { 0.4f, 0.1f, 0.5f }, new float[] { 0.4f, 0.1f, 0.5f }))},
            { (int)KeysDepartment.EnemyKeys.enemy_normal_3, new(new PotentialsValues<float>(new float[] { 0.35f, 0.45f, 0.2f }, new float[] { 0.35f, 0.45f, 0.2f }))},
            { (int)KeysDepartment.EnemyKeys.enemy_normal_4, new(new PotentialsValues<float>(new float[] { 0.5f, 0.4f, 0.1f }, new float[] { 0.5f, 0.4f, 0.1f }))},
            { (int)KeysDepartment.EnemyKeys.enemy_normal_5, new(new PotentialsValues<float>(new float[] { 0.4f, 0.4f, 0.2f }, new float[] { 0.4f, 0.4f, 0.2f }))},
            { (int)KeysDepartment.EnemyKeys.enemy_normal_6, new(new PotentialsValues<float>(new float[] { 0.5f, 0.3f, 0.2f }, new float[] { 0.5f, 0.3f, 0.2f }))},
            { (int)KeysDepartment.EnemyKeys.enemy_normal_7, new(new PotentialsValues<float>(new float[] { 0.5f, 0.4f, 0.1f }, new float[] { 0.5f, 0.4f, 0.1f }))},
            { (int)KeysDepartment.EnemyKeys.enemy_elite_1, new(new PotentialsValues<float>(new float[] { 0.45f, 0.35f, 0.2f }, new float[] { 0.45f, 0.35f, 0.2f }))},
            { (int)KeysDepartment.EnemyKeys.enemy_elite_2, new(new PotentialsValues<float>(new float[] { 0.5f, 0.3f, 0.2f }, new float[] { 0.5f, 0.3f, 0.2f }))},
            { (int)KeysDepartment.EnemyKeys.enemy_elite_3, new(new PotentialsValues<float>(new float[] { 0.4f, 0.5f, 0.1f }, new float[] { 0.4f, 0.5f, 0.1f }))},
            { (int)KeysDepartment.EnemyKeys.enemy_elite_4, new(new PotentialsValues<float>(new float[] { 0.4f, 0.5f, 0.1f }, new float[] { 0.4f, 0.5f, 0.1f }))},
            { (int)KeysDepartment.EnemyKeys.enemy_boss_1, new(new PotentialsValues<float>(new float[] { 0.4f, 0.4f, 0.2f }, new float[] { 0.4f, 0.4f, 0.2f }))},
            { (int)KeysDepartment.EnemyKeys.enemy_boss_2, new(new PotentialsValues<float>(new float[] { 0.4f, 0.5f, 0.1f }, new float[] { 0.4f, 0.5f, 0.1f }))  }
        };

        // dane do collider2d -> nazwa przeciwnika, offset x y, size x, y
        internal static readonly Dictionary<int, (Vector2, Vector2)> ColliderData = new()
        {
            { (int)KeysDepartment.EnemyKeys.enemy_normal_1, (new(-0.26f, 0f), new(5.8f, 10f)) },
            { (int)KeysDepartment.EnemyKeys.enemy_normal_2, (new(-0.1f, 0f), new(6.15f, 10f)) },
            { (int)KeysDepartment.EnemyKeys.enemy_normal_3, (new(0.03f, 0f), new(10.2f, 10f)) },
            { (int)KeysDepartment.EnemyKeys.enemy_normal_4, (new(-0.02f, 0f), new(6.5f, 10f)) },
            { (int)KeysDepartment.EnemyKeys.enemy_normal_5, (new(-0.02f, 0f), new(6.5f, 10f)) },
            { (int)KeysDepartment.EnemyKeys.enemy_normal_6, (new(-0.02f, 0f), new(6.5f, 10f)) },
            { (int)KeysDepartment.EnemyKeys.enemy_normal_7, (new(-0.02f, 0f), new(6.5f, 10f)) },
            { (int)KeysDepartment.EnemyKeys.enemy_elite_1, (new(0f, 0f), new(8f, 10f)) },
            { (int)KeysDepartment.EnemyKeys.enemy_elite_2, (new(0.15f, 0f), new(6.2f, 10f)) },
            { (int)KeysDepartment.EnemyKeys.enemy_elite_3, (new(-0.02f, 0f), new(6.5f, 10f)) },
            { (int)KeysDepartment.EnemyKeys.enemy_elite_4, (new(-0.02f, 0f), new(6.5f, 10f)) },
            { (int)KeysDepartment.EnemyKeys.enemy_boss_1, (new(-0.03f, 0f), new(10.2f, 10f)) },
            { (int)KeysDepartment.EnemyKeys.enemy_boss_2, (new(-0.02f, 0f), new(6.5f, 10f)) }
        };

        public static Dictionary<int, Enemy> Enemies = new()
        {
            { (int)KeysDepartment.EnemyKeys.TestEnemy, new((int)KeysDepartment.EnemyKeys.enemy_normal_1, CharacterEnums.CharacterTypes.Enemy, new(1, 8000), 1) },
            { (int)KeysDepartment.EnemyKeys.enemy_normal_1, new((int)KeysDepartment.EnemyKeys.enemy_normal_1, CharacterEnums.CharacterTypes.Enemy, new(50, 5500), 1) },
            { (int)KeysDepartment.EnemyKeys.enemy_normal_2, new((int)KeysDepartment.EnemyKeys.enemy_normal_2, CharacterEnums.CharacterTypes.Enemy, new(500, 5000), 1) },
            { (int)KeysDepartment.EnemyKeys.enemy_normal_3, new((int)KeysDepartment.EnemyKeys.enemy_normal_3, CharacterEnums.CharacterTypes.Enemy, new(500, 4500), 1) },
            { (int)KeysDepartment.EnemyKeys.enemy_normal_4, new((int)KeysDepartment.EnemyKeys.enemy_normal_4, CharacterEnums.CharacterTypes.Enemy, new(1, 1500), 1) },
            { (int)KeysDepartment.EnemyKeys.enemy_normal_5, new((int)KeysDepartment.EnemyKeys.enemy_normal_5, CharacterEnums.CharacterTypes.Enemy, new(250, 4000), 1) },
            { (int)KeysDepartment.EnemyKeys.enemy_normal_6, new((int)KeysDepartment.EnemyKeys.enemy_normal_6, CharacterEnums.CharacterTypes.Enemy, new(1, 2000), 1) },
            { (int)KeysDepartment.EnemyKeys.enemy_normal_7, new((int)KeysDepartment.EnemyKeys.enemy_normal_7, CharacterEnums.CharacterTypes.Enemy, new(500, 8000), 1) },
            { (int)KeysDepartment.EnemyKeys.enemy_elite_1, new((int)KeysDepartment.EnemyKeys.enemy_elite_1, CharacterEnums.CharacterTypes.Elite, new(1, 4000), 1) },
            { (int)KeysDepartment.EnemyKeys.enemy_elite_2, new((int)KeysDepartment.EnemyKeys.enemy_elite_2, CharacterEnums.CharacterTypes.Elite, new(1000, 5500), 1) },
            { (int)KeysDepartment.EnemyKeys.enemy_elite_3, new((int)KeysDepartment.EnemyKeys.enemy_elite_3, CharacterEnums.CharacterTypes.Elite, new(1, 8000), 1) },
            { (int)KeysDepartment.EnemyKeys.enemy_elite_4, new((int)KeysDepartment.EnemyKeys.enemy_elite_4, CharacterEnums.CharacterTypes.Elite, new(4000, 8000), 1) },
            { (int)KeysDepartment.EnemyKeys.enemy_boss_1, new((int)KeysDepartment.EnemyKeys.enemy_boss_1, CharacterEnums.CharacterTypes.Boss, new(2500, 8000), 1) },
            { (int)KeysDepartment.EnemyKeys.enemy_boss_2, new((int)KeysDepartment.EnemyKeys.enemy_boss_2, CharacterEnums.CharacterTypes.Boss, new(1, 4000), 1) }
        };

        public static Enemy GetEnemy(int key, int currentBR)
        {
            Enemy enemy = Enemies[key];
            return new Enemy(key, enemy.CharacterType, enemy.Profile, currentBR);
        }
    }

    public static class PotentialsDepartment
    {
        public static readonly Dictionary<int, ToDisplayValues> ToDisplayFactorInfos = new(5)
        {
            { (int)KeysDepartment.FactorKeys.Strength, new("Strength", "Increases physical power and damage.") },
            { (int)KeysDepartment.FactorKeys.Condition, new("Condition", "Increases health and stamina.") },
            { (int)KeysDepartment.FactorKeys.Dexterity, new("Dexterity", "Increases speed and attack speed.") },
            { (int)KeysDepartment.FactorKeys.Perception, new("Perception", "Increases accuracy.") },
            { (int)KeysDepartment.FactorKeys.Wisdom, new("Wisdom", "Increases knowledge, charisma, and luck.") },
        };

        public static readonly Dictionary<int, ToDisplayValues> ToDisplayCoefficientInfos = new(5)
        {
            { (int)KeysDepartment.FactorKeys.Strength, new("Strength", "Increases damage dealt by physical attacks.") },
            { (int)KeysDepartment.FactorKeys.Condition, new("Condition", "Increases maximum health.") },
            { (int)KeysDepartment.FactorKeys.Dexterity, new("Dexterity", "Increases movement speed and attack speed.") },
            { (int)KeysDepartment.FactorKeys.Perception, new("Perception", "Increases the chance to hit targets.") },
            { (int)KeysDepartment.FactorKeys.Wisdom, new("Wisdom", "Increases knowledge, charisma, and luck.") }
        };

        public static readonly Dictionary<int, Dictionary<int, Func<int, int>>> Dependencies = new(5)
        {
            { (int)KeysDepartment.FactorKeys.Strength, new() { { (int)KeysDepartment.AttributeKeys.Damage, (value) => value * 2 } } },
            { (int)KeysDepartment.FactorKeys.Condition, new() { { (int) KeysDepartment.AttributeKeys.Health, (value) => value * 8 } } },
            { (int)KeysDepartment.FactorKeys.Dexterity, new() { { (int)KeysDepartment.AttributeKeys.Speed, (value) => Mathf.FloorToInt(2f + ((value / 1000f) * (10f - 2f))) }, { (int)KeysDepartment.AttributeKeys.AttackSpeed, (value) => Mathf.FloorToInt(value / 2) + 1 } } },
            { (int)KeysDepartment.FactorKeys.Perception, new() { { (int)KeysDepartment.AttributeKeys.Accuracy, (value) => Mathf.FloorToInt(Mathf.Clamp(50f + (value * 0.045f), 50f, 95f)) } } },
            { (int)KeysDepartment.FactorKeys.Wisdom, new() { { (int)KeysDepartment.AttributeKeys.Knowledge, (value) => value * 1 }, { (int)KeysDepartment.AttributeKeys.Charisma, (value) => value }, { (int)KeysDepartment.AttributeKeys.Luck, (value) => Mathf.FloorToInt(value * 0.5f) } } }
        };

        public static IEnumerable<int> GetDependenciesAttributes()
        {
            foreach (var key in Dependencies)
            {
                yield return key.Key;
            }
        }

        public static IEnumerable<int> GetPotentialsKeys()
        {
            foreach (var key in ToDisplayFactorInfos)
            {
                yield return key.Key;
            }
        }
    }

    public static class PrefabDepartment
    {
        internal static readonly Dictionary<string, GameObject> Prefabs = new(8)
        {
            { "AudioManager", Resources.Load<GameObject>("Prefabs/Other/AudioManager") },
            { "MoneyPrefab", Resources.Load<GameObject>("Prefabs/Other/TheMoney") },
            { "XPPrefab", Resources.Load<GameObject>("Prefabs/Other/BattleXPObject") },
            { "EnemyPrefab", Resources.Load<GameObject>("Prefabs/Enemies/Enemy") },
            { "WSWindow", Resources.Load<GameObject>("Prefabs/UI/WSWindow") },
            { "WSItem", Resources.Load<GameObject>("Prefabs/UI/WSItem") },
            { "HPBar", Resources.Load<GameObject>("Prefabs/UI/HPBar") },
            { "Player", Resources.Load<GameObject>("Prefabs/Player/Player") },
            { "LoadingScreen", Resources.Load<GameObject>("Prefabs/UI/LoadingSceen") },
            { "ResultScreen", Resources.Load<GameObject>("Prefabs/UI/ResultScreen") },
            { "BHGameUI", Resources.Load<GameObject>("Prefabs/UI/BHUIScene") }
        };

        public static readonly Dictionary<string, VisualTreeAsset> UIElements = new(3)
        {
            { "WSWindow", Resources.Load<VisualTreeAsset>("Prefabs/UI/WSWindow") },
            { "WSItem", Resources.Load<VisualTreeAsset>("Prefabs/UI/WSItem") },
            { "CSBasic", Resources.Load<VisualTreeAsset>("Prefabs/UI/CharacterCardBasic") }
        };
    }

    public static class WeaponDepartment
    {
        public static Dictionary<int, GameObject> AttackEffectData = new()
        {
            { (int)KeysDepartment.WeaponEffectKeys.swordSlash, Resources.Load<GameObject>("Prefabs/Player/AttackEffect") },
            { (int)KeysDepartment.WeaponEffectKeys.arrow, Resources.Load<GameObject>("Prefabs/Player/AttackEffect") }
        };

        internal static Dictionary<int, ToDisplayValues> ToDisplayInfos = new(8)
        {
            { (int)KeysDepartment.WeaponKeys.sword1, new("Basic Sword", "The planned description will appear here in the near future.") },
            { (int)KeysDepartment.WeaponKeys.sword2, new("Middle Sword", "The planned description will appear here in the near future.") },
            { (int)KeysDepartment.WeaponKeys.sword3, new("One-handed Sword", "The planned description will appear here in the near future.") },
            { (int)KeysDepartment.WeaponKeys.axe1, new("Basic Axe", "The planned description will appear here in the near future.") },
            { (int)KeysDepartment.WeaponKeys.bow1, new("Basic Bow", "The planned description will appear here in the near future.") },
            { (int)KeysDepartment.WeaponKeys.bow2, new("Middle Bow", "The planned description will appear here in the near future.") },
            { (int)KeysDepartment.WeaponKeys.bow3, new("Long Bow", "The planned description will appear here in the near future.") },
            { (int)KeysDepartment.WeaponKeys.bow4, new("Composite Bow", "The planned description will appear here in the near future.") }
        };

        public static Dictionary<int, Weapon> Weapons = new(8)
        {
            { (int)KeysDepartment.WeaponKeys.sword1, new Sword((int)KeysDepartment.WeaponKeys.sword1, new Dictionary<int, int> { { (int)KeysDepartment.AttributeKeys.Damage, 15 }, { (int)KeysDepartment.AttributeKeys.AttackSpeed, 1 } } ) },
            { (int)KeysDepartment.WeaponKeys.sword2, new Sword((int)KeysDepartment.WeaponKeys.sword2, new Dictionary<int, int> { { (int)KeysDepartment.AttributeKeys.Damage, 16 }, { (int)KeysDepartment.AttributeKeys.AttackSpeed, 1 } } ) },
            { (int)KeysDepartment.WeaponKeys.sword3, new Sword((int)KeysDepartment.WeaponKeys.sword3, new Dictionary<int, int> { { (int)KeysDepartment.AttributeKeys.Damage, 17 }, { (int)KeysDepartment.AttributeKeys.AttackSpeed, 1 } } ) },
            { (int)KeysDepartment.WeaponKeys.axe1, new Sword((int)KeysDepartment.WeaponKeys.axe1, new Dictionary<int, int> { { (int)KeysDepartment.AttributeKeys.Damage, 18 }, { (int)KeysDepartment.AttributeKeys.AttackSpeed, 1 } } ) },
            { (int)KeysDepartment.WeaponKeys.bow1, new Bow((int)KeysDepartment.WeaponKeys.bow1, new Dictionary<int, int> { { (int)KeysDepartment.AttributeKeys.Damage, 16 }, { (int)KeysDepartment.AttributeKeys.AttackSpeed, 2 }, { (int)KeysDepartment.AttributeKeys.ProjectileSpeed, 4 } } ) },
            { (int)KeysDepartment.WeaponKeys.bow2, new Bow((int)KeysDepartment.WeaponKeys.bow2, new Dictionary<int, int> { { (int)KeysDepartment.AttributeKeys.Damage, 17 }, { (int)KeysDepartment.AttributeKeys.AttackSpeed, 2 }, { (int)KeysDepartment.AttributeKeys.ProjectileSpeed, 4 } } ) },
            { (int)KeysDepartment.WeaponKeys.bow3, new Bow((int)KeysDepartment.WeaponKeys.bow3, new Dictionary<int, int> { { (int)KeysDepartment.AttributeKeys.Damage, 18 }, { (int)KeysDepartment.AttributeKeys.AttackSpeed, 2 }, { (int)KeysDepartment.AttributeKeys.ProjectileSpeed, 4 } } ) },
            { (int)KeysDepartment.WeaponKeys.bow4, new Bow((int)KeysDepartment.WeaponKeys.bow4, new Dictionary<int, int> { { (int)KeysDepartment.AttributeKeys.Damage, 19 }, { (int)KeysDepartment.AttributeKeys.AttackSpeed, 2 }, { (int)KeysDepartment.AttributeKeys.ProjectileSpeed, 4 } } ) }
        };

        public static Weapon GetWeapon(int key) => Weapons[key];
        public static Weapon GetWeapon(KeysDepartment.WeaponKeys key) => Weapons[(int)key];
    }

    public static class SceneDepartment
    {
        public static int GetSceneBuildIndex(string sceneName) => sceneName switch
        {
            "MainMenuScene" => 0,
            "CharacterSelectionScene" => 1,
            "ArenaScene" => 2,
            _ => -1
        };

        public static Dictionary<string, Dictionary<CharacterEnums.CharacterTypes, List<int>>> AvailableEnemies = new(1)
        {
            { "ArenaScene", new(3)
                {
                    { CharacterEnums.CharacterTypes.Enemy, new(3) { (int)KeysDepartment.EnemyKeys.enemy_normal_1, (int)KeysDepartment.EnemyKeys.enemy_normal_4, (int)KeysDepartment.EnemyKeys.enemy_normal_5 } },
                    { CharacterEnums.CharacterTypes.Elite, new(2) { (int)KeysDepartment.EnemyKeys.enemy_elite_1, (int)KeysDepartment.EnemyKeys.enemy_elite_3 } },
                    { CharacterEnums.CharacterTypes.Boss, new(1) { (int)KeysDepartment.EnemyKeys.enemy_boss_2 } }
                }
            }
        };

        public static Dictionary<CharacterEnums.CharacterTypes, List<int>> GetEnemiesForScene(string sceneName) => AvailableEnemies[sceneName];
    }

    public static class TierDepartment
    {
        internal static readonly Dictionary<TierEnums.Tiers, ToDisplayValues> ToDisplayInfos = new(7)
        {
            { TierEnums.Tiers.T0, new("T0", "") },
            { TierEnums.Tiers.T1, new("T1", "") },
            { TierEnums.Tiers.T2, new("T2", "") },
            { TierEnums.Tiers.T3, new("T3", "") },
            { TierEnums.Tiers.T4, new("T4", "") },
            { TierEnums.Tiers.T5, new("T5", "") },
            { TierEnums.Tiers.T6, new("T6", "") }
        };

        internal static readonly Dictionary<TierEnums.Tiers, TierAscendency> RegistredTierAscendencies = new(7)
        {
            { TierEnums.Tiers.T0, new(TierEnums.Tiers.T0, (0.8f, 0)) },
            { TierEnums.Tiers.T1, new(TierEnums.Tiers.T1, (1.0f, 1)) },
            { TierEnums.Tiers.T2, new(TierEnums.Tiers.T2, (1.2f, 2)) },
            { TierEnums.Tiers.T3, new(TierEnums.Tiers.T3, (1.4f, 3)) },
            { TierEnums.Tiers.T4, new(TierEnums.Tiers.T4, (2.0f, 4)) },
            { TierEnums.Tiers.T5, new(TierEnums.Tiers.T5, (3.0f, 5)) },
            { TierEnums.Tiers.T6, new(TierEnums.Tiers.T6, (5.0f, 6)) }
        };
    }

    public static class SoundsDepartment
    {
        public static readonly Dictionary<string, AudioClip> Clips = new(3)
        {
            { "click", Resources.Load<AudioClip>("Sounds/click") },
            { "moneyCollected", Resources.Load<AudioClip>("Sounds/money-collect-1-101476") },
            { "xpCollected", Resources.Load<AudioClip>("Sounds/xp-collect") },
            { "sword", Resources.Load<AudioClip>("Sounds/Weapon/sword-sound-2-36274") },
            { "bow", Resources.Load<AudioClip>("Sounds/Weapon/bow-release") },
            { "mainMusik", Resources.Load<AudioClip>("Sounds/Scenes/main_menu_horror-background-atmosphere-019-392501") },
            { "arenaMusik", Resources.Load<AudioClip>("Sounds/Scenes/arena_unsettling-eerie-wind-horror-ambiance-217402") }
        };
    }
}