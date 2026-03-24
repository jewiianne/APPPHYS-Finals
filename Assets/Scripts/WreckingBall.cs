using UnityEngine;

public class WreckingBall : MonoBehaviour
{
    [SerializeField] float force = 10f;
    [SerializeField] Transform anchor;
    public Rigidbody rb;
    public LineRenderer lineRenderer;

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        rb = GetComponent<Rigidbody>();
        lineRenderer.positionCount = 2;
    }

    void Update()
    {
        lineRenderer.SetPosition(0, anchor.position);
        lineRenderer.SetPosition(1, transform.position);

        rb.AddForce(Vector3.right * force, ForceMode.Impulse);
    }
}
