using UnityEngine;
using UnityEngine.EventSystems;

// Put on a transparent full-right-side UI Image. Drag to look around.
public class TouchLook : MonoBehaviour, IDragHandler, IPointerUpHandler
{
    public Vector2 Delta { get; private set; }
    public void OnDrag(PointerEventData e) { Delta = e.delta; }
    public void OnPointerUp(PointerEventData e) { Delta = Vector2.zero; }
    void LateUpdate() { Delta = Vector2.zero; }
}
