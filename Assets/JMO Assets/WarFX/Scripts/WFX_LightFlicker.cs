using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Light))]
public class WFX_LightFlicker : MonoBehaviour
{
    public float lightDuration = 0.05f;
    [SerializeField] private Light lightComp;
    [SerializeField] private ParticleSystem parentParticle;

    void Update()
    {
        if (parentParticle != null && parentParticle.isPlaying && !lightComp.enabled)
        {
            StartCoroutine(Flicker());
        }
    }

    IEnumerator Flicker()
    {
        lightComp.enabled = true;
        yield return new WaitForSeconds(lightDuration);
        lightComp.enabled = false;
    }
}
