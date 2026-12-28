using UnityEngine;

/// <summary>
/// Plays random footstep sound from the array. Triggered by animation.
/// </summary>
public class PlayerFootsteps : MonoBehaviour
{
    [SerializeField] AudioClip[] footstepSounds;
    [SerializeField] AudioSource audioSource;
	
    public void PlayFootSound()
    {
        audioSource.PlayOneShot(footstepSounds[Random.Range(0, footstepSounds.Length)]);
    }
}
