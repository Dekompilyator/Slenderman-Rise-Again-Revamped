using UnityEngine;

public class TargetResolution : MonoBehaviour
{
    [Range(0.25f, 1.0f)]
    public float scaleFactor = 0.75f;

    void Start()
    {
        int width = Mathf.RoundToInt(Screen.width * scaleFactor);
        int height = Mathf.RoundToInt(Screen.height * scaleFactor);

        Screen.SetResolution(width, height, FullScreenMode.FullScreenWindow);
    }
}