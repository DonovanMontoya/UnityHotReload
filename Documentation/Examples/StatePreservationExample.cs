using UnityEngine;
using UnityHotReload;

/// <summary>
/// Example showing how to preserve state during hot reload.
/// The score will be maintained even when the code is reloaded.
/// </summary>
[HotReload]
public class StatePreservationExample : MonoBehaviour, IHotReloadable
{
    private int score = 0;
    private float timer = 0f;

    // Temporary storage for hot reload
    private int savedScore;
    private float savedTimer;

    void Start()
    {
        Debug.Log("StatePreservationExample: Started! Press Space to increase score.");
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            score += 10;
            Debug.Log($"Score: {score}, Time: {timer:F2}");
        }

        // Try changing the score increment above while playing!
        // The score value will be preserved during reload.
    }

    public void OnBeforeHotReload()
    {
        // Save state before hot reload
        savedScore = score;
        savedTimer = timer;
        Debug.Log($"[Hot Reload] Saving state - Score: {score}, Timer: {timer:F2}");
    }

    public void OnAfterHotReload()
    {
        // Restore state after hot reload
        score = savedScore;
        timer = savedTimer;
        Debug.Log($"[Hot Reload] State restored - Score: {score}, Timer: {timer:F2}");
    }
}
