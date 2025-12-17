
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MenuSectorHitHandler : MonoBehaviour
{
    // Custom Methods (you can implement them yourself)
    void OnPlay() {
        Debug.Log("Play");
        SceneManager.LoadSceneAsync("GameScene");
    }
    void OnSettings() {
        Debug.Log("Settings");
    }
    void OnQuit() {
        Debug.Log("Quit");
        Application.Quit();
    }



    // Lifecycle Methods
    private void OnCollisionEnter(Collision collision)
    {
        var objectHittingMe = collision.gameObject;
        var pieSlice = gameObject.transform.parent;
        var menuSectorObject = pieSlice.transform.parent;
        var isDart = objectHittingMe.CompareTag("dart");
        if (isDart)
        {
            var myName = menuSectorObject.name;

            switch (myName) {
                case "Play":
                    OnPlay();
                    break;
                case "Settings":
                    OnSettings();
                    break;
                case "Quit":
                    OnQuit();
                    break;
                default:
                    Debug.Log($"Unknown collision of dart with object named '{myName}'");
                    break;
            }
        }
    }
}