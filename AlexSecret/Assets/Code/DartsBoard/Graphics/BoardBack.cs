using UnityEngine;

public class BoardBack : MonoBehaviour
{
    public GameObject DartsBoardSettingsGameObject;
    private DartsBoardSettings Settings;

    void Start()
    {
        Setup();
    }

    public void Setup() {
        Settings = DartsBoardSettingsGameObject.GetComponent<DartsBoardSettings>();
        var normalDartsBoardSize = Settings.Radius * 2f;
        var boardBackSize = normalDartsBoardSize * 1.15f;
        gameObject.transform.localScale = new Vector3(boardBackSize, transform.localScale.y, boardBackSize);
    }
}