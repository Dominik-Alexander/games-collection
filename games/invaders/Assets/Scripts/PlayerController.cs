using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float speed = 5f;

    private Rigidbody2D body;
    private Vector2 moveInput;

    public GameObject projectile;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
        Debug.Log($"Move Input: {moveInput}");
    }

    public void OnShoot(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Instantiate(projectile, transform.position, Quaternion.identity);
        }
    }

    void FixedUpdate()
    {
        body.MovePosition(new Vector2(body.position.x + moveInput.x * speed * Time.fixedDeltaTime, body.position.y));
    }
}
