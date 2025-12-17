using UnityEngine;

[ExecuteAlways]
public class DartsBoardSettings : MonoBehaviour
{
    public bool ShouldUpdateInEditor = true;

    // Materials Materials
    public Material SliceMaterialA;
    public Material SliceMaterialB;
    public Material BullsEyeMaterial;
    public Material OuterBullsEyeMaterial;
    public Material RingMaterialA;
    public Material RingMaterialB;
    public Material FontMaterial;

    public float Radius = 1.5f;
    // Dartboard sector scores, starting from top (12 o'clock) and going clockwise
    public int[] SectorScores =
    {
        20, 1, 18, 4, 13,
        6, 10, 15, 2, 17,
        3, 19, 7, 16, 8,
        11, 14, 9, 12, 5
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
    public float NumberRadiusPercent = 0.75f;
    public float FontSizePercentOfRadius = 1.5f;
    public Color TextColor = Color.white;
    public bool ShouldRotateNumbers = true;

    void OnValidate() {
        // if (!ShouldUpdateInEditor)
        // {
        //     return;
        // }

        // GameObject dartBoardParent = transform.parent.gameObject;
        
        // var graphicsParent = Utils.FindChildStartingWith(dartBoardParent, "Graphics");

        // var backSideObj = Utils.FindChildStartingWith(graphicsParent, "Back Side");
        // var boardBack = backSideObj.GetComponent<BoardBack>();
        // boardBack.Setup();
        // Utils.FindChildStartingWith(graphicsParent, "Slices").GetComponent<BoardSlicesGenerator>().Setup();
        // Utils.FindChildStartingWith(graphicsParent, "BullsEyes").GetComponent<BullsEyesMeshesGenerator>().Setup();
        // Utils.FindChildStartingWith(graphicsParent, "Rings").GetComponent<RingMeshGenerator>().Setup();
        // Utils.FindChildStartingWith(graphicsParent, "Text").GetComponent<BoardTextOnSlices>().Setup();
    }
}
