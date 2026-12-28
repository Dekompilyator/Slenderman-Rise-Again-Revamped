using UnityEngine;

public class PickupObject : MonoBehaviour
{
    [SerializeField] GameManager gameManager;

    public void Pickup()
    {
        gameManager.CollectPage();
		// Destory is unwanted. It can cause GC pretty quickly, trashing the memory. SetActive instead.
        //Destroy(this.gameObject);
		this.gameObject.SetActive(false);
    }
}
