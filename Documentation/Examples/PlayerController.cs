using UnityEngine;
using UnityHotReload;

/// <summary>
/// Example of a player controller with hot reload.
/// Perfect for rapid iteration on gameplay mechanics!
/// </summary>
[HotReload]
public class PlayerController : MonoBehaviour, IHotReloadable
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 10f;

    private Vector3 position;
    private Rigidbody rb;

    [NoHotReload] // Don't hot reload initialization
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
        }
    }

    void Start()
    {
        position = transform.position;
        Debug.Log("PlayerController: Ready! Use WASD to move, Space to jump.");
    }

    void Update()
    {
        HandleMovement();
        HandleJump();

        // Try tweaking these values and see changes instantly!
        // Try adding new abilities:
        // - Double jump
        // - Sprint (hold Shift)
        // - Dash (press E)
    }

    private void HandleMovement()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        // Try changing the move speed multiplier here!
        Vector3 movement = new Vector3(horizontal, 0, vertical) * moveSpeed * Time.deltaTime;
        transform.Translate(movement);
    }

    private void HandleJump()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // Try changing the jump force here!
            if (rb != null)
            {
                rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
                Debug.Log($"Jump! Force: {jumpForce}");
            }
        }
    }

    public void OnBeforeHotReload()
    {
        // Save current position
        position = transform.position;
    }

    public void OnAfterHotReload()
    {
        // Restore position (in case transform was modified)
        // You might not always need this, but it's here as an example
        Debug.Log($"[Hot Reload] Player position preserved: {position}");
    }
}
