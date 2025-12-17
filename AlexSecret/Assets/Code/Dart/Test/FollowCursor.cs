using UnityEngine;
using UnityEngine.InputSystem;

public class FollowCursor : MonoBehaviour
{

    public float DistanceFromCamera = 2.5f;
    public bool IsFollowingCursor = true;

    Camera cam;

    void Awake()
    {
        cam = Camera.main;
    }

    void Update()
    {
        if (IsFollowingCursor)
        {
            MoveToCursorIgnoreZ();
        }
    }

    void MoveToCursorIgnoreZ()
    {
        if (Mouse.current == null) return;

        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
        Ray ray = cam.ScreenPointToRay(mouseScreenPos);

        // Plane 1.5 units in front of the camera
        Vector3 planePoint = cam.transform.position + cam.transform.forward * DistanceFromCamera;
        Plane plane = new Plane(cam.transform.forward, planePoint);

        if (plane.Raycast(ray, out float distance))
        {
            Vector3 hitPoint = ray.GetPoint(distance);

            hitPoint = Vector3.Scale(hitPoint, new Vector3(1.1f, 1.1f, 1f));

            transform.position = hitPoint;
        }
    }
}
