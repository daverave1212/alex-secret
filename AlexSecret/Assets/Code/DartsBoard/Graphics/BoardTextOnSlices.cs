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

        int sectorCount = Settings.SectorScores.Length;
        float sectorAngle = 360f / sectorCount;
        float radius = Settings.Radius * Settings.NumberRadiusPercent;

        GameObject root = new GameObject("TextsHolder");
        root.transform.SetParent(transform, false);

        for (int i = 0; i < sectorCount; i++)
        {
            int score = Settings.SectorScores[i];

            float angleDeg = -((i * sectorAngle) + (sectorAngle * 0.5f));   // Math magic
            float angleRad = angleDeg * Mathf.Deg2Rad;

            Vector3 localPos = new Vector3(
                Mathf.Sin(angleRad) * radius,
                Mathf.Cos(angleRad) * radius,
                0
            );

            GameObject textGO = new GameObject($"Sector_{i}_{score}");
            textGO.transform.SetParent(root.transform, false);
            textGO.transform.localPosition = localPos;

            if (Settings.ShouldRotateNumbers) {
                textGO.transform.localRotation = Quaternion.Euler(0f, 180f, angleDeg);
            }

            TextMeshPro tmp = textGO.AddComponent<TextMeshPro>();
            tmp.fontSharedMaterial = Settings.FontMaterial;
            tmp.text = score.ToString();
            tmp.fontSize = Settings.FontSizePercentOfRadius * Settings.Radius;
            tmp.color = Settings.TextColor;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.enableAutoSizing = false;

            tmp.rectTransform.sizeDelta = Vector2.one;
        }
    }
}