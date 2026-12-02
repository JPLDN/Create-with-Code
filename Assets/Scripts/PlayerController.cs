using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    // Movement tuning (editable in the Inspector)
    public float speed = 5.0f;
    public float turnSpeed;

    // Input System Action, editable in the Inspector for binding WASD/Arrow Keys
    public InputAction moveAction;

    // Current Input Value (x = left/right, y = forwards/backwards), kept private for internal use
    private Vector2 moveInput;

    /* void OnEnable()
    {
        moveAction.Enable();
        This function is called when the object becomes enabled and active.
    }
    */

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Enables the moveAction so it starts reading input
        moveAction.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        // Reads the 2D vector from the moveAction (x = horizontal, y = vertical)
        moveInput = moveAction.ReadValue<Vector2>();

        // Move Vehicle forward/backwards
        transform.Translate(Vector3.forward * Time.deltaTime * speed * moveInput.y);

        // Move the Vehicle left/right
        transform.Rotate(Vector3.up * Time.deltaTime * turnSpeed * moveInput.x);
    }
}
