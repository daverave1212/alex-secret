using UnityEngine;

// This script simply generates the visuals of the darts board
// Modify the properties and rerun the game to see the effects

public class BoardSlicesGenerator : MonoBehaviour
{
    public GameObject DartsBoardSettingsGameObject;
    private DartsBoardSettings Settings;

    void Start()
    {
        Setup();
    }

    public void Setup()
    {
        Utils.RemoveAllChildren(gameObject);

        Settings = DartsBoardSettingsGameObject.GetComponent<DartsBoardSettings>();

        var nSectors = Settings.SectorLabels.Length;
        var angleStep = 360f / nSectors;

        for (int i = 0; i < nSectors; i++)
        {
            // Offset by 90° so first sector starts at 12 o'clock
            var startAngle = i * angleStep + 90f;
            var endAngle = startAngle + angleStep;

            GameObject sector = new GameObject($"Sector_{i}");
            sector.transform.SetParent(transform, false);

            MeshFilter mf = sector.AddComponent<MeshFilter>();
            MeshRenderer mr = sector.AddComponent<MeshRenderer>();

            mf.mesh = Utils.CreatePieSliceMesh(startAngle, endAngle, Settings.Radius);

            if (i % 2 == 0) {
                mr.material = Settings.SliceMaterialA;
            }
            else
            {
                mr.material = Settings.SliceMaterialB;
            }
        }
    }
}
