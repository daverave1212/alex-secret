using UnityEngine;

// This script simply generates the visuals of the darts board
// Modify the properties and rerun the game to see the effects

public class BoardSlicesGenerator : MonoBehaviour
{
    public GameObject DartsBoardSettingsGameObject;
    private DartsBoardSettings Settings;

    private int arcResolution = 4;

    void Start()
    {
        Setup();
    }

    public void Setup()
    {
        Utils.RemoveAllChildren(gameObject);

        Settings = DartsBoardSettingsGameObject.GetComponent<DartsBoardSettings>();
        int nSectors = Settings.SectorScores.Length;
        float angleStep = 360f / nSectors;

        for (int i = 0; i < nSectors; i++)
        {
            // Offset by 90° so first sector starts at 12 o'clock
            float startAngle = i * angleStep + 90f;
            float endAngle = startAngle + angleStep;

            GameObject sector = new GameObject($"Sector_{i}");
            sector.transform.SetParent(transform, false);

            MeshFilter mf = sector.AddComponent<MeshFilter>();
            MeshRenderer mr = sector.AddComponent<MeshRenderer>();

            mr.material = (i % 2 == 0) ? Settings.SliceMaterialA : Settings.SliceMaterialB;

            mf.mesh = CreateSectorMesh(startAngle, endAngle);
        }
    }

    Mesh CreateSectorMesh(float startAngle, float endAngle)
    {
        Debug.Log($"Creating mesh from angle {startAngle} to {endAngle}");
        Mesh mesh = new Mesh();

        int triangleCount = arcResolution;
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
            vertices[v + 1] = new Vector3(Mathf.Cos(a0), Mathf.Sin(a0), 0) * Settings.Radius;
            vertices[v + 2] = new Vector3(Mathf.Cos(a1), Mathf.Sin(a1), 0) * Settings.Radius;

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
}
