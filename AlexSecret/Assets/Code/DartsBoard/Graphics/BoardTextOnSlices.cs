using UnityEngine;
using TMPro;

public class BoardTextOnSlices : MonoBehaviour
{
    public GameObject DartsBoardSettingsGameObject;
    public DartsBoardSettings Settings;

    void Start()
    {
        Setup();
    }

    public void Setup()
    {
        Utils.RemoveAllChildren(gameObject);

        Settings = DartsBoardSettingsGameObject.GetComponent<DartsBoardSettings>();

        int sectorCount = Settings.SectorLabels.Length;
        float sectorAngle = 360f / sectorCount;
        float radius = Settings.Radius * Settings.NumberRadiusPercent;

        GameObject root = new GameObject("TextsHolder");
        root.transform.SetParent(transform, false);

        for (int i = 0; i < sectorCount; i++)
        {
            var textHere = Settings.SectorLabels[i];

            float angleDeg = -((i * sectorAngle) + (sectorAngle * 0.5f));   // Math magic
            float angleRad = angleDeg * Mathf.Deg2Rad;

            Vector3 localPos = new Vector3(
                Mathf.Sin(angleRad) * radius,
                Mathf.Cos(angleRad) * radius,
                0
            );

            GameObject textGO = new GameObject($"Sector_{i}_{textHere}");
            textGO.transform.SetParent(root.transform, false);
            textGO.transform.localPosition = localPos;

            var textRotationAngle =
                Settings.TextRotationType == TextRotationType.OnWidth?
                    angleDeg
                :Settings.TextRotationType == TextRotationType.OnLength?
                    Settings.ShouldFixRotationToBeReadable?
                        (angleDeg > -180? angleDeg + 90: (angleDeg - 90))       // After the first half, flip the number so it is more readable
                    :(angleDeg + 90)
                :0;
            textGO.transform.localRotation = Quaternion.Euler(0f, 180f, textRotationAngle);

            TextMeshPro tmp = textGO.AddComponent<TextMeshPro>();
            tmp.fontSharedMaterial = Settings.FontMaterial;
            tmp.text = textHere;
            tmp.fontSize = Settings.FontSizePercentOfRadius * Settings.Radius;
            tmp.color = Settings.TextColor;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.enableAutoSizing = false;

            tmp.rectTransform.sizeDelta = Vector2.one;
        }
    }
}