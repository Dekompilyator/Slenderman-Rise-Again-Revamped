using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("Score & Pages")]
    [Tooltip("The UI Image that displays the current page count.")]
    [SerializeField] private Image pagesCounterUI;
    [SerializeField] private Sprite[] numberSprites;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip pickupPageClip, buttonClip;

    [Header("Sensitivity")]
    [SerializeField] GameObject sensScreen;
    [SerializeField] Slider sensSlider;
    [SerializeField] GameObject[] SpritesForSensScreen;
    [SerializeField] PlayerCamera playerCam;
    public float ScreenSensitivity;
    [SerializeField] float cameraSensFallback = 25f;

    [Header("Exit Menu")]
    [SerializeField] GameObject exitScreen;

    [Header("Debug")]
    private bool debugEnabled = false;

    private void Start()
    {
        RetrieveSavedSens();
        ApplySensToCamera();
    }

    public int CollectedPages { get; private set; }

    private void UpdatePagesUI()
    {
        pagesCounterUI.sprite = numberSprites[CollectedPages - 1];
    }
    public void CollectPage()
    {
        audioSource.PlayOneShot(pickupPageClip);
        CollectedPages++;
        UpdatePagesUI();
    }

    // ============
    // Sensitivity
    // ============
    public void ToggleSensScreen()
    {
        Time.timeScale = 0f;
        audioSource.PlayOneShot(buttonClip);
        sensScreen.SetActive(true);

        foreach (GameObject spritesToDisable in SpritesForSensScreen)
        {
            spritesToDisable.SetActive(false);
        }

        sensSlider.value = PlayerPrefs.GetFloat("savedScreenSens");
    }

    public void CloseSensScreen()
    {
        Time.timeScale = 1f;
        audioSource.PlayOneShot(buttonClip);
        sensScreen.SetActive(false);

        foreach (GameObject spritesToEnable in SpritesForSensScreen)
        {
            spritesToEnable.SetActive(true);
        }

        ApplySensToCamera();
    }

    public void SetScreenSenitivity()
    {
        ScreenSensitivity = sensSlider.value;
        //Debug.Log("Screen Sens:" + ScreenSensitivity);

        PlayerPrefs.SetFloat("savedScreenSens", ScreenSensitivity);
        PlayerPrefs.Save();
        //Debug.Log("Player Prefs Sens:" + ScreenSensitivity);
    }

    private void RetrieveSavedSens()
    {
        ScreenSensitivity = PlayerPrefs.GetFloat("savedScreenSens");
        //Debug.Log("Retrieved Sens:" + ScreenSensitivity);
    }

    private void ApplySensToCamera()
    {
        if (ScreenSensitivity == 0)
        {
            //Debug.Log("There is NO saved sens for camera, reset to fallback");
            playerCam.Sensivity = cameraSensFallback;

            PlayerPrefs.SetFloat("savedScreenSens", cameraSensFallback);
            PlayerPrefs.Save();
            //Debug.Log("Player Prefs Sens:" + PlayerPrefs.GetFloat("savedScreenSens"));
        }
        else
        {
            playerCam.Sensivity = ScreenSensitivity;
            //Debug.Log("Applied Sens To Camera:" + playerCam.Sensivity);
        }
    }

    // ============
    // Exit Menu
    // ============

    public void ToggleExitScreen()
    {
        audioSource.PlayOneShot(buttonClip);

        sensScreen.SetActive(false);
        exitScreen.SetActive(true);
    }

    public void CloseExitScreen()
    {
        audioSource.PlayOneShot(buttonClip);

        sensScreen.SetActive(true);
        exitScreen.SetActive(false);
    }

    public void LoadMainMenu()
    {
        audioSource.PlayOneShot(buttonClip);
        SceneManager.LoadScene("Menu");
    }





    [ContextMenu("Reset Player Preferenses")]
    private void ResetPlayerPreferenses()
    {
        PlayerPrefs.DeleteAll();
        Debug.Log("Player Prefs RESETED");
    }
}