using UnityEngine;
using UnityEngine.InputSystem;

public class HitBoardHandler : MonoBehaviour
{

    // Custom Methods
    void OnDartHitSomething(GameObject boxColliderGameObject, float distance, float angle, int sectorIndex, HitTypes hitType)
    {
        // You can implement this function however you like
        // Check out hit type to see what kind of hit you landed!
        if (hitType == HitTypes.InnerBullsEye || hitType == HitTypes.OuterBullsEye)
        {
            gameObject.GetComponent<ParticleSpawner>().SpawnBigHitParticle();
        }
        else
        {
            gameObject.GetComponent<ParticleSpawner>().SpawnHitParticle();
        }

        Debug.Log($"Dart Hit Info:\n" +
                $"- Distance: {distance:F3}\n" +
                $"- Angle: {angle:F1}\n" +
                $"- Sector Index: {sectorIndex}\n" +
                $"- Hit Type: {hitType}");
    }


    // Lifecycle Methods
    private void OnCollisionEnter(Collision collision)
    {
        var boxColliderGameObject = collision.gameObject;
        var didHitTheBoard = boxColliderGameObject.CompareTag("dart-board");
        if (didHitTheBoard)
        {
            var Settings = boxColliderGameObject.GetComponent<DartsBoardCollisionComponent>().Settings;
            float distance = Utils.GetCollisionDistanceFromCenter(boxColliderGameObject, collision);
            float angle = Utils.GetCollisionAngleFromCenter(boxColliderGameObject, collision);
            int sectorIndex = Utils.GetSectorIndex(angle, Settings.SectorScores.Length);
            HitTypes hitType = Utils.GetHitTypeByDistance(Settings, distance);
            OnDartHitSomething(boxColliderGameObject, distance, angle, sectorIndex, hitType);
        }
        else
        {
            OnDartHitSomething(null, -1f, 0f, -1, HitTypes.Out);
        }
    
        gameObject.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
        transform.position = collision.contacts[0].point;
    }

}