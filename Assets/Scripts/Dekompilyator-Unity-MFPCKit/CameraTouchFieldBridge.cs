using UnityEngine;

public class CameraTouchFieldBridge : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private TouchField touchField;
    [SerializeField] private PlayerCamera cameraLook;

    private void Update()
    {
        cameraLook.LockAxis = touchField.TouchDist;
    }
}