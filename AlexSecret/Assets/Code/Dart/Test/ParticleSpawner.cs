
using UnityEngine;

public class ParticleSpawner : MonoBehaviour {

    public GameObject HitParticlePrefab;

    public void SpawnHitParticle() {
        Instantiate(HitParticlePrefab, transform.position, transform.rotation);
    }
    public void SpawnBigHitParticle() {
        var p = Instantiate(HitParticlePrefab, transform.position, transform.rotation);
        var pMain = p.GetComponent<ParticleSystem>().main;
        pMain.startSize = 2.5f;
    }

}