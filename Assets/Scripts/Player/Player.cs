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
    public float min_drift_speed = 5.0f; // Minimum speed needed to drift

    [System.NonSerialized] public Transform respawn_point;

    [System.NonSerialized] public bool can_move = false; // Too prevent the player from controlling the character

    private CharacterController controller;
    private Vector2 player_input;
    private Vector3 velocity;
    private SpriteRenderer sprite_renderer;
    private Animator animator;
    private ParticleSystem.EmissionModule ground_particles;

    private float curr_speed = 0.0f;
    private bool is_drifting = false; // For animation
    private float speed_multiplier = 1.0f;
    private float speed_mod_timer = 0.0f; // Time the speed multiplier will be applied for

    private void Start()
    {
        controller = GetComponent<CharacterController>();

        sprite_renderer = GetComponentInChildren<SpriteRenderer>();
        animator = GetComponentInChildren<Animator>();
        ground_particles = GetComponentInChildren<ParticleSystem>().emission;
        ground_particles.enabled = false;

        respawn_point = GameObject.Find("StartingLine").transform;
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

        handleAnimation(turn_velocity);
        handleSpeedMultiplier();
        handleAcceleration();
        handleGravity();

        transform.Rotate(Vector3.up, turn_velocity * Time.deltaTime);
        controller.Move(velocity * Time.deltaTime);
    }

    private void handleAcceleration()
    {
        // Change max speed depending if player is moving forward or backwards
        float max_speed = curr_speed > 0.0f ? max_forward_speed : max_backward_speed;
        max_speed *= speed_multiplier;

        if (player_input.y != 0.0f && Mathf.Abs(curr_speed) < max_speed) // Handles acceleration
        {
            curr_speed += player_input.y * acceleration * Time.deltaTime;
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

    private void handleSpeedMultiplier()
    {
        if (speed_multiplier == 1.0f) { return; }
        if (speed_mod_timer <= 0.0f)
        {
            speed_multiplier = 1.0f;
            return;
        }

        speed_mod_timer -= Time.deltaTime;
    }

    private void handleAnimation(float turn_speed)
    {
        if (can_move && curr_speed > 0.0f)
        {
            if (turn_speed != 0.0f)
            {
                bool particles_enabled = is_drifting && controller.isGrounded;
                ground_particles.enabled = particles_enabled;
                animator.SetBool("isSteering", true);
                animator.SetBool("isDrifting", is_drifting);
            }
            else
            {
                ground_particles.enabled = false;
                animator.SetBool("isSteering", false);
                animator.SetBool("isDrifting", false);
            }

            if (turn_speed > 0.0f)
            {
                sprite_renderer.flipX = true;
            }
            else if (turn_speed < 0.0f)
            {
                sprite_renderer.flipX = false;
            }
        }
        else
        {
            ground_particles.enabled = false;
            animator.SetBool("isSteering", false);
            animator.SetBool("isDrifting", false);
        }
    }

    private float getTurnSpeed()
    {
        float turn_speed = steer_speed;

        if (Input.GetKey(KeyCode.X) && curr_speed > min_drift_speed)
        {
            is_drifting = true;
            turn_speed = drift_speed;
        }
        else
        {
            is_drifting = false;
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

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.collider.CompareTag("OutOfBounds"))
        {
            // Sets player position to last checkpoint
            transform.position = respawn_point.position;
            transform.rotation = respawn_point.rotation;
            curr_speed = 0.0f;

            return;
        }

        if (hit.collider.CompareTag("SlowDown"))
        {
            speed_multiplier = 0.2f;
            speed_mod_timer = 0.2f;

            return;
        }


        if (hit.collider.CompareTag("SpeedPad"))
        {
            if (curr_speed < 4.0f)
            {
                curr_speed = 4.0f;
            }

            speed_multiplier = 1.5f;
            speed_mod_timer = 2.0f;

            return;
        }
    }
}
