using UnityEngine;
using UnityHotReload;

/// <summary>
/// Basic example of hot reload usage.
/// Try editing the Update() method while the game is running!
/// </summary>
[HotReload]
public class BasicHotReload : MonoBehaviour
{
    private int frameCount = 0;

    void Start()
    {
        Debug.Log("BasicHotReload: Started!");
    }

    void Update()
    {
        frameCount++;

        // Try changing this message while playing!
        if (frameCount % 60 == 0)
        {
            Debug.Log($"Frame {frameCount}: Hot reload is active!");
        }

        // Try adding new input handling here:
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("Space key pressed!");
        }

        // Try adding new behavior here while playing:
        // if (Input.GetKeyDown(KeyCode.R))
        // {
        //     Debug.Log("R key pressed - this was added with hot reload!");
        // }
    }
}
