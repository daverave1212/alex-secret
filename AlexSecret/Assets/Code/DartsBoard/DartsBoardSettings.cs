using UnityEngine;

public class DartsBoardSettings : MonoBehaviour
{
    // Materials
    public Material SliceMaterialA;
    public Material SliceMaterialB;
    public Material BullsEyeMaterial;
    public Material OuterBullsEyeMaterial;
    public Material RingMaterialA;
    public Material RingMaterialB;
    public Material FontMaterial;

    public float Radius = 1.5f;

    // Dartboard sector scores, starting from top (12 o'clock) and going clockwise
    public string[] SectorLabels =
    {
        "20", "1", "18", "4", "13",
        "6", "10", "15", "2", "17",
        "3", "19", "7", "16", "8",
        "11", "14", "9", "12", "5"
    };

    // Inner bull (50)
    public float BullsEyeRadiusPercent = 0.037f;

    // Outer bull (25)
    public float OuterBullsEyeRadiusPercent = 0.094f;

    // Triple ring
    public float TripleRingMinRadiusPercent = 0.58f;
    public float TripleRingMaxRadiusPercent = 0.63f;

    // Double ring
    public float DoubleRingMinRadiusPercent = 0.93f;
    public float DoubleRingMaxRadiusPercent = 1.00f;

    // Text
    public TextRotationType TextRotationType = TextRotationType.OnWidth;
    public bool ShouldFixRotationToBeReadable = true;
    public float NumberRadiusPercent = 0.75f;
    public float FontSizePercentOfRadius = 1.5f;
    public Color TextColor = Color.white;
}


public enum TextRotationType
{
    None,
    OnWidth,
    OnLength
}
