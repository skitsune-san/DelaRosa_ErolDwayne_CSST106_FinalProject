using UnityEngine;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

public class DragController : MonoBehaviour
{
    public float dropRadius = 0.15f;
    Camera cam;
    TrashItem held;
    Plane dragPlane;

    void Start() { cam = Camera.main; }

    void Update()
    {
        if (Touch.activeTouches.Count == 0)
        {
            if (held != null) { Drop(); held = null; }
            return;
        }

        Touch t = Touch.activeTouches[0];
        Ray ray = cam.ScreenPointToRay(t.screenPosition);

        if (t.phase == TouchPhase.Began)
        {
            if (Physics.Raycast(ray, out RaycastHit hit, 10f))
            {
                held = hit.collider.GetComponentInParent<TrashItem>();
                if (held != null)
                    dragPlane = new Plane(-cam.transform.forward, held.transform.position);
            }
        }
        else if (held != null && (t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary))
        {
            if (dragPlane.Raycast(ray, out float d))
                held.transform.position = ray.GetPoint(d);
        }
        else if (held != null && (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled))
        {
            Drop();
            held = null;
        }
    
        if (GameManager.Instance != null && GameManager.Instance.IsPaused)
        {
            if (held != null) { held.transform.position = held.homePos; held = null; }
            return;
        }

        if (Touch.activeTouches.Count == 0)
        {
            if (held != null) { Drop(); held = null; }
            return;
        }
        if (t.phase == TouchPhase.Began)
        {
            if (Physics.Raycast(ray, out RaycastHit hit, 10f))
            {
                held = hit.collider.GetComponentInParent<TrashItem>();
                if (held != null)
                {
                    dragPlane = new Plane(-cam.transform.forward, held.transform.position);
                    if (AudioManager.Instance != null) AudioManager.Instance.PlayItemGrab();
                }
            }
        }
    }

    void Drop()
    {
        foreach (var c in Physics.OverlapSphere(held.transform.position, dropRadius))
        {
            Bin bin = c.GetComponentInParent<Bin>();
            if (bin != null) { GameManager.Instance.Submit(held, bin); return; }
        }
        held.transform.position = held.homePos;   // missed: snap back
    }
}