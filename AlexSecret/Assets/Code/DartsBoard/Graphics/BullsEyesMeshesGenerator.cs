using UnityEngine;

public class BullsEyesMeshesGenerator : MonoBehaviour
{
    public GameObject DartsBoardSettingsGameObject;
    private DartsBoardSettings Settings;

    void Start() {
        Setup();
    }

    public void Setup() {
        Utils.RemoveAllChildren(gameObject);
        Settings = DartsBoardSettingsGameObject.GetComponent<DartsBoardSettings>();
        BuildOuterBull();
        BuildInnerBull();
    }

    void BuildInnerBull()
    {
        float radius = Settings.Radius * Settings.BullsEyeRadiusPercent;

        GameObject innerBull = new GameObject("InnerBull");
        innerBull.transform.SetParent(transform, false);
        innerBull.transform.localPosition = new Vector3(0, 0, 0.05f);

        MeshFilter mf = innerBull.AddComponent<MeshFilter>();
        MeshRenderer mr = innerBull.AddComponent<MeshRenderer>();

        mf.sharedMesh = CreateDiskMesh(radius, 64);
        mr.sharedMaterial = Settings.BullsEyeMaterial;
    }

    void BuildOuterBull()
    {
        float radius = Settings.Radius * Settings.OuterBullsEyeRadiusPercent;

        GameObject outerBull = new GameObject("OuterBull");
        outerBull.transform.SetParent(transform, false);
        outerBull.transform.localPosition = new Vector3(0, 0, 0f);

        MeshFilter mf = outerBull.AddComponent<MeshFilter>();
        MeshRenderer mr = outerBull.AddComponent<MeshRenderer>();

        mf.sharedMesh = CreateDiskMesh(radius, 64);
        mr.sharedMaterial = Settings.OuterBullsEyeMaterial;
    }



    Mesh CreateDiskMesh(float radius, int resolution)
    {
        Mesh mesh = new Mesh();
        mesh.name = "DiskMesh";

        Vector3[] vertices = new Vector3[resolution * 3];
        int[] triangles = new int[resolution * 3];

        float angleStep = 360f / resolution;
        int v = 0;

        for (int i = 0; i < resolution; i++)
        {
            float a0 = Mathf.Deg2Rad * (i * angleStep);
            float a1 = Mathf.Deg2Rad * ((i + 1) * angleStep);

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

}
