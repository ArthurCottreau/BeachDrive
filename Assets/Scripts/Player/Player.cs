using UnityEngine;

public class Player : MonoBehaviour
{
    public float acceleration = 20.0f;
    public float deceleration = 5.0f;
    public float max_forward_speed = 10.0f;
    public float max_backward_speed = 5.0f;
    public float steer_speed = 5.0f;
    public float drift_speed = 10.0f;
    public float gravityForce = 9.81f;
    public float min_drift_speed = 4.0f; // Minimum speed needed to drift

    private CharacterController controller;
    private Vector2 player_input;
    private Vector3 velocity;

    private float curr_speed = 0.0f;
    private bool can_move = true;

    private void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        if (!can_move) { return; }

        player_input.x = Input.GetAxisRaw("Horizontal");
        player_input.y = Input.GetAxisRaw("Vertical");
    }

    private void FixedUpdate()
    {
        float turn_velocity = getTurnSpeed();
        velocity = transform.forward * curr_speed;

        handleAcceleration();
        handleGravity();

        transform.Rotate(Vector3.up, turn_velocity * Time.deltaTime);
        controller.Move(velocity * Time.deltaTime);
    }

    private void handleAcceleration()
    {
        if (player_input.y != 0.0f) // Handles acceleration
        {
            // Change max speed depending if player is moving forward or backwards
            float max_speed = curr_speed > 0.0f ? max_forward_speed : max_backward_speed;

            if (Mathf.Abs(curr_speed) < max_speed)
            {
                curr_speed += player_input.y * acceleration * Time.deltaTime;
            }
        }
        else // Handles deceleration
        {
            // Dedepending on if player is moving forward or backwards apply deceleration appropriately
            // 0.1f, -0.1f and setting curr_speed to 0.0f is made to solve a problem with float precision
            if (curr_speed > 0.1f)
            {
                curr_speed -= deceleration * Time.deltaTime;
            }
            else if (curr_speed < -0.1f)
            {
                curr_speed += deceleration * Time.deltaTime;
            }
            else
            {
                curr_speed = 0.0f;
            }
        }
    }

    private float getTurnSpeed()
    {
        float turn_speed = steer_speed;

        if (curr_speed > min_drift_speed)
        {
            if (Input.GetKey(KeyCode.X))
            {
                turn_speed = drift_speed;
            }
        }

        return player_input.x * curr_speed * turn_speed;
    }

    private void handleGravity()
    {
        if (controller.isGrounded)
        {
            velocity.y = 0.0f;
        }
        else
        {
            velocity.y -= gravityForce;
        }
    }

    public void setMovement(bool move)
    {
        can_move = move;
        player_input = Vector2.zero;
    }
}
