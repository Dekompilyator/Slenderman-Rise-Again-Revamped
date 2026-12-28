using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Handles user input for a virtual on-screen joystick.
/// </summary>
public class Joystick : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    [Header("UI References")]
    [SerializeField] private RectTransform background;
    [SerializeField] private RectTransform handle;

    [Header("Settings")]
    [Tooltip("How far the handle can move visually from the center (1 = edge of background)")]
    [Range(0f, 1f)]
    [SerializeField] private float handleRange = 1f;

    [Tooltip("Multiplier for backward movement. Set to a positive value (e.g. 0.5 for half speed)")]
    [Range(0f, 1f)]
    [SerializeField] private float backwardSpeedMultiplier = 0.5f;

    [Tooltip("Minimum input magnitude required to register movement. Prevents micro drift")]
    [Range(0f, 0.5f)]
    [SerializeField] private float deadzone = 0.05f;

    // Internal state of the raw input
    private Vector2 _inputVector = Vector2.zero;

    // Public Properties: Read-only access for other scripts
    public float Horizontal => _inputVector.x;
    public float Vertical => ApplyBackwardModifier(_inputVector.y);
    public Vector2 Direction => new Vector2(Horizontal, Vertical);

    public void OnPointerDown(PointerEventData eventData)
    {
        OnDrag(eventData);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        ResetJoystick();
    }

    public void OnDrag(PointerEventData eventData)
    {
        // Get local point inside the background rect
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            background, eventData.position, eventData.pressEventCamera, out Vector2 localPoint))
        {
            // Calculate relative position based on the background's actual rect dimensions
            // (Using rect.width/height is much safer than sizeDelta if anchors are stretched)
            float bgWidth = background.rect.width;
            float bgHeight = background.rect.height;

            // Normalize coordinates to be between -1 and 1
            float normalizedX = (localPoint.x / (bgWidth / 2f));
            float normalizedY = (localPoint.y / (bgHeight / 2f));

            _inputVector = new Vector2(normalizedX, normalizedY);

            // Apply deadzone and clamp to a maximum magnitude of 1 (keeps it circular, not square)
            if (_inputVector.magnitude < deadzone)
            {
                _inputVector = Vector2.zero;
            }
            else if (_inputVector.magnitude > 1f)
            {
                _inputVector.Normalize();
            }

            UpdateHandleVisuals(bgWidth, bgHeight);
        }
    }

    /// <summary>
    /// Resets the joystick visual and input logic to zero.
    /// </summary>
    private void ResetJoystick()
    {
        _inputVector = Vector2.zero;
        handle.anchoredPosition = Vector2.zero;
    }

    /// <summary>
    /// Moves the joystick handle UI component based on the normalized input.
    /// </summary>
    private void UpdateHandleVisuals(float bgWidth, float bgHeight)
    {
        float maxVisualRadiusX = (bgWidth / 2f) * handleRange;
        float maxVisualRadiusY = (bgHeight / 2f) * handleRange;

        handle.anchoredPosition = new Vector2(
            _inputVector.x * maxVisualRadiusX,
            _inputVector.y * maxVisualRadiusY
        );
    }

    /// <summary>
    /// Modifies the downward/backward (negative Y) value based on the multiplier setting.
    /// </summary>
    private float ApplyBackwardModifier(float yValue)
    {        // Only apply multiplier if pulling backward
        if (yValue < 0f)
        {
            //Debug.Log("Moving backwards");
            return yValue * backwardSpeedMultiplier;
        }
        return yValue;
    }
}