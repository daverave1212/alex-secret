using UnityEngine;
using UnityEngine.InputSystem;

public class DartFire : MonoBehaviour
{
    public float Speed = 12f;

    Camera cam;
    Rigidbody rb;

    Vector3 fireDirection;

    // Lifecycle Methods
    void Awake()
    {
        cam = Camera.main;
        rb = GetComponent<Rigidbody>();
        gameObject.GetComponent<TrailRenderer>().enabled = false;
    }

    void Update()
    {
        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            var followCursorScript = gameObject.GetComponent<FollowCursor>();
            followCursorScript.IsFollowingCursor = true;
            transform.position = new Vector3(0f, 0f, -7.25f);
        }
        else
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                var followCursorScript = gameObject.GetComponent<FollowCursor>();
                followCursorScript.IsFollowingCursor = false;
                Shoot();
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        gameObject.GetComponent<TrailRenderer>().enabled = false;
        rb.linearVelocity = Vector3.zero;
        transform.position = collision.contacts[0].point;
    }



    // Custom Methods
    void Shoot()
    {
        if (Mouse.current == null) return;

        Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());

        // Plane in front of the camera, facing the camera
        Vector3 planePoint = cam.transform.position + cam.transform.forward * 20f;
        Plane plane = new Plane(cam.transform.forward, planePoint);

        if (plane.Raycast(ray, out float dist))
        {
            Debug.Log($"Raycast worked with distance {dist}");

            Vector3 target = ray.GetPoint(dist);
            Vector3 direction = (target - transform.position).normalized;

            rb.linearVelocity = direction * Speed;

            var trail = GetComponent<TrailRenderer>();
            if (trail != null)
                trail.enabled = true;
        }
        else
        {
            Debug.Log("Raycast did not work?");
        }
    }

}
