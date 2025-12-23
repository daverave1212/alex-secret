
using UnityEngine;

public class ParticleSpawner : MonoBehaviour {

    public GameObject HitParticlePrefab;

    public void SpawnHitParticle() {
        var p = Instantiate(HitParticlePrefab, transform.position, transform.rotation);
        var ps = p.GetComponent<ParticleSystem>();
        ps.Play();
    }
    public void SpawnBigHitParticle() {
        var p = Instantiate(HitParticlePrefab, transform.position, transform.rotation);
        var ps = p.GetComponent<ParticleSystem>();
        var pMain = p.GetComponent<ParticleSystem>().main;
        pMain.startSize = 3.5f;
        ps.Play();
    }

}