using UnityEngine;

public class DartBoardCollider : MonoBehaviour
{
    public GameObject DartsBoardSettingsGameObject;
    
    [HideInInspector] public DartsBoardSettings Settings;

    void Start() {
        Settings = DartsBoardSettingsGameObject.GetComponent<DartsBoardSettings>();

        float width = Settings.Radius * 2;
        BoxCollider boxCollider = gameObject.GetComponent<BoxCollider>();
        boxCollider.size = new Vector3(width, width, 0.5f);
    }

}
