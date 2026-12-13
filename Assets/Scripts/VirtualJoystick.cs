using UnityEngine;
using UnityEngine.EventSystems;

// On-screen joystick. Background pivot must be centered.
public class VirtualJoystick : MonoBehaviour, IDragHandler, IPointerDownHandler, IPointerUpHandler
{
    public RectTransform background;
    public RectTransform handle;
    public float radius = 100f;
    public Vector2 Value { get; private set; }

    public void OnPointerDown(PointerEventData e) { OnDrag(e); }

    public void OnDrag(PointerEventData e)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(background, e.position, e.pressEventCamera, out Vector2 p);
        p = Vector2.ClampMagnitude(p, radius);
        handle.anchoredPosition = p;
        Value = p / radius;
    }

    public void OnPointerUp(PointerEventData e)
    {
        handle.anchoredPosition = Vector2.zero;
        Value = Vector2.zero;
    }
}
