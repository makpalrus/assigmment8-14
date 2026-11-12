using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

[DefaultExecutionOrder(-2000)]
public class LevelLoader : MonoBehaviour
{
    public static LevelData Current;
    public LevelData[] levels;
    public int levelNumber;
    public GameUI ui;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        Current = null;
    }

    public static void Open(int number)
    {
        RunProgress.SelectedLevel = number;
        Time.timeScale = 1f;
        SceneManager.LoadScene("Level_" + number);
    }

    void Awake()
    {
        if (levelNumber == 0)
        {
            Open(RunProgress.SelectedLevel);
            return;
        }
        RunProgress.SelectedLevel = levelNumber;
        Current = levels[levelNumber - 1];
        RunProgress.RunActive = true;
        PreparePlayer();
    }

    void PreparePlayer()
    {
        Player player = ui.player;
        player.stats = Current.playerStats;
        player.transform.position = Current.playerSpawn;
        player.GetComponent<PlayerHealth>().stats = Current.playerStats;
    }

    IEnumerator Start()
    {
        if (levelNumber == 0) yield break;
        int spawnIndex = 0;
        foreach (Wave wave in Current.waves)
        {
            if (wave.delay > 0f) yield return new WaitForSeconds(wave.delay);
            for (int i = 0; i < wave.count; i++)
            {
                Vector2 position = Current.spawnPoints[spawnIndex % Current.spawnPoints.Length];
                SpawnEnemy(wave.enemyPrefab, position);
                spawnIndex++;
            }
        }
    }

    void SpawnEnemy(GameObject prefab, Vector2 position)
    {
        GameObject enemy = Instantiate(prefab, position, Quaternion.identity);
        EnemyBrain brain = enemy.GetComponent<EnemyBrain>();
        if (brain != null) brain.SetTarget(ui);
        Patroller patroller = enemy.GetComponent<Patroller>();
        if (patroller != null) patroller.SetWaypoints(ui.patrolPoints);
        Boss boss = enemy.GetComponent<Boss>();
        if (boss != null) ui.player.boss = boss;
    }
}
