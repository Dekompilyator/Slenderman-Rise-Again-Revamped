using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float maxSpeed = 5f;
    [SerializeField] private float gravity = -10f;
	
    [Header("References")]
    [SerializeField] private CharacterController controller;
    [SerializeField] private Joystick joystick; 

    [Header("Animation")]
	[SerializeField] private Animation HeadAnim;
    [SerializeField] private AnimationClip moveClip;
    [SerializeField] private AnimationClip idleClip;
    [SerializeField] private string HeadAnimationName;

    // State properties
    public bool IsPlayerDisabled { get; set; } = false;

    // Internal physics state
    private float _verticalVelocity;
    private bool _isMoving;

    private void Update()
    {
        // Early return if player disabled
        if (IsPlayerDisabled) return;

        HandleMovement();
        HandleAnimation();
    }

    private void HandleMovement()
    {
        // 1. Get Input
        Vector2 input = new Vector2(joystick.Horizontal, joystick.Vertical);
        float inputMagnitude = input.magnitude;

        // Clamp magnitude to 1 so diagonal movement isn't faster than straight movement
        inputMagnitude = Mathf.Clamp01(inputMagnitude);

        // 2. Calculate Horizontal Movement (Relative to player rotation)
        Vector3 moveInput = new Vector3(input.x, 0f, input.y);
        Vector3 worldMoveDirection = transform.TransformDirection(moveInput);
        
        // Scale direction by speed and joystick pull amount
        Vector3 finalMovement = worldMoveDirection.normalized * (maxSpeed * inputMagnitude);

        // 3. Handle Gravity correctly
        if (controller.isGrounded)
        {
            // CharacterControllers need a slight negative Y velocity when grounded to prevent flickering
            _verticalVelocity = -2f; 
        }
        else
        {
            // Accumulate gravity over time (falling gets faster the longer you are in the air)
            _verticalVelocity += gravity * Time.deltaTime;
        }

        // Apply the stored vertical velocity to the movement vector
        finalMovement.y = _verticalVelocity;

        // 4. Move the character
        controller.Move(finalMovement * Time.deltaTime);

        // 5. Update state for animations
        _isMoving = inputMagnitude > 0.05f; // Small threshold to ignore tiny stick drifts

        // Scale head bob speed dynamically based on joystick pull
        if (_isMoving)
        {
            HeadAnim[HeadAnimationName].speed = inputMagnitude;
        }
    }

private void HandleAnimation()
{
    AnimationClip targetClip = _isMoving ? moveClip : idleClip;

    if (HeadAnim.clip != targetClip)
    {
        HeadAnim.clip = targetClip;
        HeadAnim.CrossFade(targetClip.name, 0.1f);
    }
}
}