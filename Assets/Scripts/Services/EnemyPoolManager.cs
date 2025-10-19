using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using static RegisterData;

/// <summary>
/// Zarz¹dza pul¹ przeciwników w danej scenie.
/// Odpowiada za selekcjê przeciwników na podstawie Battle Rank (BR) i typu fali,
/// oraz za instancjonowanie i recykling obiektów przeciwników.
/// </summary>
public class EnemyPoolManager
{
    // Prefab przeciwnika, który bêdzie instancjonowany z puli
    private readonly GameObject prefab;

    // Rodzic transform dla instancjonowanych obiektów (np. kontener w hierarchii sceny)
    private readonly Transform parent;

    // Nazwa sceny, u¿ywana do pobrania dostêpnych przeciwników z rejestru
    private readonly string sceneName;

    // Listy przeciwników podzielone wed³ug typu fali
    private readonly List<EnemyPool> Enemies = new(); // zwykli przeciwnicy
    private readonly List<EnemyPool> Elites = new();  // przeciwnicy elitarni
    private readonly List<EnemyPool> Bosses = new();  // bossowie

    // Kolejka obiektów przeciwników do recyklingu (object pooling)
    private readonly Queue<GameObject> pool = new();


    /// <summary>
    /// Tworzy nowy manager puli przeciwników dla danej sceny.
    /// Inicjalizuje prefab, listy przeciwników i prealokuje obiekty.
    /// </summary>
    /// <param name="sceneName">Nazwa sceny, z której maj¹ byæ pobrani przeciwnicy.</param>
    /// <param name="initialSize">Rozmiar pocz¹tkowej puli obiektów.</param>
    /// <param name="parent">Transform, do którego bêd¹ przypisane instancje przeciwników.</param>
    public EnemyPoolManager(string sceneName, int initialSize = 60, Transform parent = default)
    {
        this.parent = parent;
        this.prefab = PrefabDepartment.Prefabs["EnemyPrefab"];
        this.sceneName = sceneName;

        // Wype³nij listy przeciwników na podstawie danych sceny
        PrepareEnemyData();

        // Prealokuj obiekty przeciwników i dodaj je do puli
        for (int i = 0; i < initialSize; i++)
        {
            var objectInstance = Object.Instantiate(prefab, parent);
            objectInstance.SetActive(false);
            pool.Enqueue(objectInstance);
        }
    }

    /// <summary>
    /// Pobiera obiekt przeciwnika z puli, ustawia jego pozycjê i inicjalizuje go.
    /// </summary>
    /// <param name="position">Pozycja, w której ma pojawiæ siê przeciwnik.</param>
    /// <param name="currentBR">Aktualny Battle Rank sceny.</param>
    /// <param name="eliteTime">Czy aktualnie trwa fala elit.</param>
    /// <param name="bossTime">Czy aktualnie trwa fala bossów.</param>
    /// <returns>Gotowy obiekt przeciwnika z zainicjalizowan¹ logik¹.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public GameObject Get(Vector3 position, int currentBR, bool eliteTime, bool bossTime)
    {
        // Pobierz obiekt z puli lub utwórz nowy, jeœli pula jest pusta
        GameObject objectInstance;// = lastCreated = pool.Count > 0 ? pool.Dequeue() : lastCreated;
        if (pool.Count > 0)
        {
            objectInstance = pool.Dequeue();
        }
        else
        {
            Debug.LogWarning("[POOL] Pool limit!");
            return null;
        }

        objectInstance.transform.position = position;

        // Zainicjalizuj logikê przeciwnika na podstawie typu fali i BR
        EnemyController controller = objectInstance.GetComponent<EnemyController>();
        controller.Reset();
        controller.Initialize(PickEnemy(bossTime ? Bosses : eliteTime ? Elites : Enemies, currentBR));
        objectInstance.SetActive(true);

        // Wywo³aj zdarzenie informuj¹ce o pojawieniu siê przeciwnika
        GameEventsManager.TriggerOnEnemySpawned(controller);

        return objectInstance;
    }

    /// <summary>
    /// Zwraca obiekt przeciwnika do puli — dezaktywuje go i dodaje z powrotem do kolejki.
    /// </summary>
    /// <param name="objectInstance">Obiekt przeciwnika do zwrócenia.</param>
    public void Return(GameObject objectInstance)
    {
        objectInstance.SetActive(false);
        pool.Enqueue(objectInstance);
    }

    /// <summary>
    /// Losuje przeciwnika z listy, którego Battle Rank mieœci siê w zakresie.
    /// Wybór jest dokonywany algorytmem rezerwuarowym — bez tworzenia tymczasowych list.
    /// </summary>
    /// <param name="enemies">Lista przeciwników danego typu.</param>
    /// <param name="currentBR">Aktualny Battle Rank.</param>
    /// <returns>Instancja przeciwnika z rejestru danych.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private Enemy PickEnemy(List<EnemyPool> enemies, int currentBR)
    {
        EnemyPool? selected = null;
        int matchCount = 0;

        // Przeszukaj listê przeciwników i wybierz losowo jednego pasuj¹cego do BR
        if (enemies.Count > 0)
        {
            for (int i = 0; i < enemies.Count; i++)
            {
                EnemyPool enemy = enemies[i];
                if (enemy.Min <= currentBR && enemy.Max >= currentBR)
                {
                    matchCount++;
                    if (Random.Range(0, matchCount) == 0)
                        selected = enemy;
                }
            }

            // Zwróæ wybranego przeciwnika
            if (selected.HasValue)
            {
                return EnemyDepartment.GetEnemy(selected.Value.ID, currentBR);
            }
        }

        // Jeœli brak pasuj¹cych przeciwników — fallback do domyœlnego
        Debug.LogWarning($"[POOL] {pool.Count}: No enemies found for BR: {currentBR} in scene: {sceneName}. Fallback.");
        return EnemyDepartment.GetEnemy((int)KeysDepartment.EnemyKeys.enemy_normal_1, currentBR);
    }

    /// <summary>
    /// Wype³nia listy przeciwników na podstawie danych przypisanych do sceny.
    /// Dzieli przeciwników na zwyk³ych, elitarnych i bossów.
    /// </summary>
    private void PrepareEnemyData()
    {
        var availableEnemies = SceneDepartment.GetEnemiesForScene(sceneName);

        // Dodaj zwyk³ych przeciwników
        foreach (int key in availableEnemies[CharacterEnums.CharacterTypes.Enemy])
        {
            var enemy = EnemyDepartment.Enemies[key];
            Enemies.Add(new EnemyPool(enemy.Key, enemy.Profile.Min, enemy.Profile.Max));
        }

        // Dodaj elitarnych przeciwników
        foreach (int key in availableEnemies[CharacterEnums.CharacterTypes.Elite])
        {
            var enemy = EnemyDepartment.Enemies[key];
            Elites.Add(new EnemyPool(enemy.Key, enemy.Profile.Min, enemy.Profile.Max));
        }

        // Dodaj bossów
        foreach (int key in availableEnemies[CharacterEnums.CharacterTypes.Boss])
        {
            var enemy = EnemyDepartment.Enemies[key];
            Bosses.Add(new EnemyPool(enemy.Key, enemy.Profile.Min, enemy.Profile.Max));
        }
    }
}