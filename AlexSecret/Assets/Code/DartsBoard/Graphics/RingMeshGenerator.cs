using UnityEngine;

public class RingMeshGenerator : MonoBehaviour
{
    public GameObject DartsBoardSettingsGameObject;
    private DartsBoardSettings Settings;

    void Start() {
        Setup();
    }

    public void Setup() {
        Utils.RemoveAllChildren(gameObject);
        
        Settings = DartsBoardSettingsGameObject.GetComponent<DartsBoardSettings>();

        BuildTripleRing();
        BuildDoubleRing();
    }

    void BuildTripleRing()
    {
        BuildRing(
            "TripleRing",
            Settings.TripleRingMinRadiusPercent,
            Settings.TripleRingMaxRadiusPercent
        );
    }

    void BuildDoubleRing()
    {
        BuildRing(
            "DoubleRing",
            Settings.DoubleRingMinRadiusPercent,
            Settings.DoubleRingMaxRadiusPercent
        );
    }

    void BuildRing(string ringName, float minRadiusPercent, float maxRadiusPercent)
    {
        GameObject ringParent = new GameObject(ringName);
        ringParent.transform.SetParent(transform, false);
        ringParent.transform.localPosition = new Vector3(0, 0, 0);

        int sectorCount = Settings.SectorScores.Length;
        float angleStep = 360f / sectorCount;

        float innerRadius = Settings.Radius * minRadiusPercent;
        float outerRadius = Settings.Radius * maxRadiusPercent;

        for (int i = 0; i < sectorCount; i++)
        {
            float startAngle = i * angleStep;
            float endAngle = startAngle + angleStep;

            GameObject sector = new GameObject($"Sector_{i}");
            sector.transform.SetParent(ringParent.transform, false);

            MeshFilter mf = sector.AddComponent<MeshFilter>();
            MeshRenderer mr = sector.AddComponent<MeshRenderer>();

            mr.sharedMaterial = (i % 2 == 0)
                ? Settings.RingMaterialA
                : Settings.RingMaterialB;

            mf.sharedMesh = CreateRingSectorMesh(startAngle, endAngle, innerRadius, outerRadius);
        }
    }


    Mesh CreateRingSectorMesh(float startAngle, float endAngle, float innerRadius, float outerRadius, int arcResolution=4)
    {
        Mesh mesh = new Mesh();
        mesh.name = "RingSectorMesh";

        int quadCount = arcResolution;
        int vertexCount = quadCount * 4;
        int triangleCount = quadCount * 6;

        Vector3[] vertices = new Vector3[vertexCount];
        int[] triangles = new int[triangleCount];

        float angleStep = (endAngle - startAngle) / quadCount;

        int v = 0;
        int t = 0;

        for (int i = 0; i < quadCount; i++)
        {
            float a0 = Mathf.Deg2Rad * (startAngle + i * angleStep);
            float a1 = Mathf.Deg2Rad * (startAngle + (i + 1) * angleStep);

            Vector3 inner0 = new Vector3(Mathf.Cos(a0), Mathf.Sin(a0), 0) * innerRadius;
            Vector3 outer0 = new Vector3(Mathf.Cos(a0), Mathf.Sin(a0), 0) * outerRadius;
            Vector3 inner1 = new Vector3(Mathf.Cos(a1), Mathf.Sin(a1), 0) * innerRadius;
            Vector3 outer1 = new Vector3(Mathf.Cos(a1), Mathf.Sin(a1), 0) * outerRadius;

            vertices[v + 0] = inner0;
            vertices[v + 1] = outer0;
            vertices[v + 2] = inner1;
            vertices[v + 3] = outer1;

            triangles[t + 0] = v + 0;
            triangles[t + 1] = v + 1;
            triangles[t + 2] = v + 2;

            triangles[t + 3] = v + 2;
            triangles[t + 4] = v + 1;
            triangles[t + 5] = v + 3;

            v += 4;
            t += 6;
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        return mesh;
    }

}