using UnityEngine;
using UnityEngine.EventSystems;

public class TouchField : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [HideInInspector] public Vector2 TouchDist;
    [HideInInspector] public Vector2 PointerOld;
    [HideInInspector] protected int PointerId;
    [HideInInspector] public bool Pressed;

    void Update()
    {
        if (!Pressed)
        {
            TouchDist = Vector2.zero;
            return;
        }

        Vector2 currentPosition;

        if (PointerId >= 0 && PointerId < Input.touchCount)
            currentPosition = Input.GetTouch(PointerId).position;
        else
            currentPosition = Input.mousePosition;

        TouchDist = currentPosition - PointerOld;
        PointerOld = currentPosition;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        Pressed = true;
        PointerId = eventData.pointerId;
        PointerOld = eventData.position;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        Pressed = false;
        TouchDist = Vector2.zero;
    }
}
