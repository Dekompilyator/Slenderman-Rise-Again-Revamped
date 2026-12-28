using UnityEngine;
using System.Collections;

public class GirlRope : MonoBehaviour
{
    [SerializeField] Animation girlAnim;
    [SerializeField] AnimationClip screamAnim;
    [SerializeField] AudioSource audioSource, girlSource;
    [SerializeField] AudioClip girlScream;
    [SerializeField] GameObject girl;
    bool triggered = false;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !triggered)
        {
            StartCoroutine("girlRoutine");
            triggered = true;
        }
    }

    IEnumerator girlRoutine()
    {
        yield return null;
        girlAnim.clip = screamAnim;
        girlAnim.Play();
        audioSource.PlayOneShot(girlScream);
        girlSource.enabled = false;
        yield return new WaitForSeconds(2.5f);
        girl.SetActive(false);

    }
}