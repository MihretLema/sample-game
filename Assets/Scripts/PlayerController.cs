using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float laneDistance = 2.0f; // distance between lanes
    public int currentLane = 1; // 0 = left, 1 = center, 2 = right
    public float forwardSpeed = 4f; // beginner-friendly slow speed
    public float laneChangeSpeed = 8f;
    public float jumpForce = 6f;
    public float gravity = -9.81f;
    public float slideTime = 0.7f;

    private CharacterController controller;
    private Vector3 moveDirection;
    private float verticalVelocity;
    private bool sliding = false;
    private float slideTimer = 0f;
    public SwipeInput swipeInput; // optional reference to swipe input component

    void Start()
    {
        controller = GetComponent<CharacterController>();
        if (swipeInput == null) swipeInput = FindObjectOfType<SwipeInput>();
    }

    void Update()
    {
        HandleInput();
        Move();
    }

    void HandleInput()
    {
        // Simple mouse/keyboard for editor testing
        if (Input.GetKeyDown(KeyCode.LeftArrow)) ChangeLane(-1);
        if (Input.GetKeyDown(KeyCode.RightArrow)) ChangeLane(1);
        if (Input.GetKeyDown(KeyCode.UpArrow)) Jump();
        if (Input.GetKeyDown(KeyCode.DownArrow)) Slide();
        // Mobile swipe input (via SwipeInput component)
        if (swipeInput != null)
        {
            var swipe = swipeInput.GetSwipe();
            switch (swipe)
            {
                case SwipeInput.SwipeDir.Left:
                    ChangeLane(-1);
                    break;
                case SwipeInput.SwipeDir.Right:
                    ChangeLane(1);
                    break;
                case SwipeInput.SwipeDir.Up:
                    Jump();
                    break;
                case SwipeInput.SwipeDir.Down:
                    Slide();
                    break;
            }
        }
    }

    void ChangeLane(int dir)
    {
        if (sliding) return;
        currentLane = Mathf.Clamp(currentLane + dir, 0, 2);
    }

    void Jump()
    {
        if (controller.isGrounded && !sliding)
        {
            verticalVelocity = jumpForce;
        }
    }

    void Slide()
    {
        if (!sliding && controller.isGrounded)
        {
            sliding = true;
            slideTimer = slideTime;
            // TODO: adjust collider height or animation
        }
    }

    void Move()
    {
        Vector3 targetPosition = transform.position.z * Vector3.forward;
        float desiredX = (currentLane - 1) * laneDistance;
        Vector3 desiredPosition = new Vector3(desiredX, 0, transform.position.z);

        Vector3 move = Vector3.zero;
        // Forward
        move.z = forwardSpeed;

        // Horizontal (lane) smooth
        float diffX = desiredX - transform.position.x;
        move.x = diffX * laneChangeSpeed;

        // Vertical
        if (controller.isGrounded)
        {
            if (verticalVelocity < 0) verticalVelocity = -1f;
        }
        verticalVelocity += gravity * Time.deltaTime;
        move.y = verticalVelocity;

        controller.Move(move * Time.deltaTime);

        if (sliding)
        {
            slideTimer -= Time.deltaTime;
            if (slideTimer <= 0f)
            {
                sliding = false;
                // TODO: reset collider/animation
            }
        }
    }
}
