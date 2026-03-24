using UnityEngine;

public class WallSpring : MonoBehaviour
{
    [SerializeField] float force = 3f;
    public Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        rb.AddForce(Vector3.right * force, ForceMode.Impulse);
    }
}
