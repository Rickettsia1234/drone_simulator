using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class TargetController : MonoBehaviour
{
    [SerializeField] private RobotMathConfig config;
    [SerializeField] private Renderer targetRenderer;
    [SerializeField] private Color hitColor = new Color(1f, 0.25f, 0.25f, 1f);
    [SerializeField] private float hitFlashDuration = 0.15f;

    private Rigidbody rb;
    private Material targetMaterial;
    private Color originalColor;
    private Vector2 moveInput;
    private float hitTimer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        targetMaterial = targetRenderer.material;
        originalColor = targetMaterial.color;
    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    private void FixedUpdate()
    {
        Vector3 velocity = rb.linearVelocity;
        velocity.x = moveInput.x * config.TargetMoveSpeed;
        velocity.z = moveInput.y * config.TargetMoveSpeed;
        rb.linearVelocity = velocity;
    }

    private void Update()
    {
        if (hitTimer > 0f)
        {
            hitTimer -= Time.deltaTime;
            if (hitTimer <= 0f)
            {
                targetMaterial.color = originalColor;
            }
        }
    }

    public void TakeHit()
    {
        hitTimer = hitFlashDuration;
        targetMaterial.color = hitColor;
    }
}
