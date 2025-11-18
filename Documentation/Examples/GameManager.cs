using UnityEngine;
using UnityHotReload;
using System.Collections.Generic;

/// <summary>
/// Example game manager that demonstrates hot reload with complex state.
/// Shows how to preserve collections and game state.
/// </summary>
[HotReload]
public class GameManager : MonoBehaviour, IHotReloadable
{
    private int level = 1;
    private int totalScore = 0;
    private List<string> achievements = new List<string>();
    private Dictionary<string, int> enemyKills = new Dictionary<string, int>();

    // State preservation
    private int savedLevel;
    private int savedTotalScore;
    private List<string> savedAchievements;
    private Dictionary<string, int> savedEnemyKills;

    void Start()
    {
        HotReloadManager.Register(this);
        Debug.Log("GameManager: Initialized. Press numbers 1-5 to test features.");
    }

    void OnDestroy()
    {
        HotReloadManager.Unregister(this);
    }

    void Update()
    {
        // Test commands
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            AddScore(100);
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            LevelUp();
        }

        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            UnlockAchievement("Hot Reload Master");
        }

        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            RecordEnemyKill("Zombie");
        }

        if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            PrintStats();
        }

        // Try modifying these methods while playing to change behavior!
    }

    private void AddScore(int points)
    {
        // Try changing the score multiplier here!
        totalScore += points;
        Debug.Log($"Score +{points}! Total: {totalScore}");
    }

    private void LevelUp()
    {
        level++;
        Debug.Log($"Level Up! Now at level {level}");

        // Try adding new level-up effects here!
        // - Play sound
        // - Spawn particles
        // - Increase difficulty
    }

    private void UnlockAchievement(string achievement)
    {
        if (!achievements.Contains(achievement))
        {
            achievements.Add(achievement);
            Debug.Log($"Achievement Unlocked: {achievement}");

            // Try adding achievement notification here!
        }
    }

    private void RecordEnemyKill(string enemyType)
    {
        if (!enemyKills.ContainsKey(enemyType))
        {
            enemyKills[enemyType] = 0;
        }

        enemyKills[enemyType]++;
        Debug.Log($"Killed {enemyType}! Total: {enemyKills[enemyType]}");

        // Try adding kill streak tracking here!
    }

    private void PrintStats()
    {
        Debug.Log("=== Game Stats ===");
        Debug.Log($"Level: {level}");
        Debug.Log($"Total Score: {totalScore}");
        Debug.Log($"Achievements: {achievements.Count}");
        Debug.Log($"Enemy Types Killed: {enemyKills.Count}");
        Debug.Log("==================");
    }

    public void OnBeforeHotReload()
    {
        // Save all state
        savedLevel = level;
        savedTotalScore = totalScore;
        savedAchievements = new List<string>(achievements);
        savedEnemyKills = new Dictionary<string, int>(enemyKills);

        Debug.Log($"[Hot Reload] Saving game state: Level {level}, Score {totalScore}");
    }

    public void OnAfterHotReload()
    {
        // Restore all state
        level = savedLevel;
        totalScore = savedTotalScore;
        achievements = savedAchievements ?? new List<string>();
        enemyKills = savedEnemyKills ?? new Dictionary<string, int>();

        Debug.Log($"[Hot Reload] Game state restored: Level {level}, Score {totalScore}");
    }
}
