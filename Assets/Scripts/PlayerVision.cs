using UnityEngine;

public class PlayerVision : MonoBehaviour
{
    [Header("Interaction Settings")]
    [SerializeField] private float interactDistance = 4.5f;
    [SerializeField] private Camera camera;

    private void Update()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                TryInteract(touch.position);
            }
        }
    }
    private void TryInteract(Vector2 screenPosition)
    {
        Ray ray = camera.ScreenPointToRay(screenPosition);

        RaycastHit[] hits = Physics.RaycastAll(ray, interactDistance);

        foreach (RaycastHit hit in hits)
        {
            //Debug.Log("Ray hit: " + hit.collider.name);

            if (hit.collider.TryGetComponent(out PickupObject pickupObject))
            {
                pickupObject.Pickup();
                return;
            }
        }
    }
}