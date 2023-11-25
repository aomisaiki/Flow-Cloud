using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;


public class Saber : MonoBehaviour
{
    [SerializeField] private PointTracker pointTracker;
    [SerializeField] private LayerMask layer;
    [SerializeField] private XRBaseController controller;
    [SerializeField] private GameObject particleEff;
    private float intensity = 0.2f;
    private float duration = 0.1f;
    private Vector3 previousPos;
    private GameObject particleInst;

    void Update()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.forward, out hit, 1.2f, layer))
        {
            if (Vector3.Angle(transform.position-previousPos,hit.transform.up)>130)
            {
                Destroy(hit.transform.gameObject);
                controller.SendHapticImpulse(intensity, duration);
                pointTracker.AddPoints(10);
                particleInst = Instantiate(particleEff, hit.transform.position, Quaternion.identity);
                particleInst.GetComponent<ParticleSystem>().Play();
            }
        }
        previousPos = transform.position;
    }
}
