using UnityEngine;
using UnityEngine.InputSystem;
#if UNITY_EDITOR
using UnityEditor;
#endif

public static class Utils
{

    // Unity Utils
    public static void RemoveAllChildren(GameObject parent)
    {
        if (parent == null) return;

        for (int i = parent.transform.childCount - 1; i >= 0; i--)
        {
            Transform child = parent.transform.GetChild(i);

            if (Application.isPlaying)
            {
                Object.Destroy(child.gameObject);
            }
        }
    }

    public static GameObject FindChildStartingWith(GameObject parent, string prefix)
    {
        if (parent == null)
        {
            return null;
        }
        
        foreach (Transform child in parent.transform)
        {
            Debug.Log(child.name);
            if (child.name.StartsWith(prefix))
                return child.gameObject;
        }
        return null;
    }


    
    // Mesh Generation
    public static Mesh CreatePieSliceMesh(float startAngle, float endAngle, float radius)
    {
        Mesh mesh = new Mesh();

        int triangleCount = 4;  // How round the edge should be. Higher = more round
        int vertexCount = triangleCount * 3;

        Vector3[] vertices = new Vector3[vertexCount];
        int[] triangles = new int[vertexCount];

        float angleStep = (endAngle - startAngle) / triangleCount;
        int v = 0;

        for (int i = 0; i < triangleCount; i++)
        {
            float a0 = Mathf.Deg2Rad * (startAngle + i * angleStep);
            float a1 = Mathf.Deg2Rad * (startAngle + (i + 1) * angleStep);

            vertices[v + 0] = Vector3.zero;
            vertices[v + 1] = new Vector3(Mathf.Cos(a0), Mathf.Sin(a0), 0) * radius;
            vertices[v + 2] = new Vector3(Mathf.Cos(a1), Mathf.Sin(a1), 0) * radius;

            triangles[v + 0] = v + 0;
            triangles[v + 1] = v + 1;
            triangles[v + 2] = v + 2;

            v += 3;
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        return mesh;
    }

    
    // Geometry / Math Utils
    public static float GetCollisionDistanceFromCenter(GameObject board, Collision collision)
    {
        Vector3 hitPoint = collision.contacts[0].point;
        Vector3 center = board.transform.position;

        Vector3 direction = hitPoint - center;
        Vector3 planeDirection = Vector3.ProjectOnPlane(direction, board.transform.forward);

        return planeDirection.magnitude;
    }

    public static float GetCollisionAngleFromCenter(GameObject board, Collision collision)
    {
        Vector3 hitPoint = collision.contacts[0].point;
        Vector3 center = board.transform.position;

        Vector3 direction = hitPoint - center;
        Vector3 planeDirection = Vector3.ProjectOnPlane(direction, board.transform.forward).normalized;

        float angle = Vector3.SignedAngle(
            board.transform.up,
            planeDirection,
            board.transform.forward
        );

        if (angle < 0f)
            angle += 360f;

        return angle;
    }




    // Darts Specific Utils
    public static int GetSectorIndex(float angle, int sectorCount)
    {
        float sectorAngleSize = 360f / sectorCount;

        int sectorIndex = Mathf.FloorToInt(angle / sectorAngleSize);

        return Mathf.Clamp(sectorIndex, 0, sectorCount - 1);
    }

    public static HitTypes GetHitTypeByDistance(DartsBoardSettings Settings, float distance)
    {
        // Compute distance as percent of board radius
        float boardRadius = Settings.Radius;
        float distancePercent = distance / boardRadius;

        // Outside the board
        if (distancePercent > 1f)
            return HitTypes.Out;

        // Inner bull (50)
        if (distancePercent <= Settings.BullsEyeRadiusPercent)
            return HitTypes.InnerBullsEye;

        // Outer bull (25)
        if (distancePercent <= Settings.OuterBullsEyeRadiusPercent)
            return HitTypes.OuterBullsEye;

        // Triple ring
        if (distancePercent >= Settings.TripleRingMinRadiusPercent &&
            distancePercent <= Settings.TripleRingMaxRadiusPercent)
            return HitTypes.TripleRing;

        // Double ring
        if (distancePercent >= Settings.DoubleRingMinRadiusPercent &&
            distancePercent <= Settings.DoubleRingMaxRadiusPercent)
            return HitTypes.DoubleRing;

        // Everything else is a normal hit
        return HitTypes.Normal;
    }
}