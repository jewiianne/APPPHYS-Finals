using UnityEngine;

public class CylinderTrampoline : MonoBehaviour
{
    [SerializeField] float force = 10f;

    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Rigidbody playerRb = other.gameObject.GetComponent<Rigidbody>();
            Rigidbody rb = other.GetComponent<Rigidbody>();

            playerRb.AddForce(Vector3.up * force, ForceMode.Impulse);

            if (rb != null)
                rb.AddForce(Vector3.up * force, ForceMode.Impulse);
            Debug.Log("PlayerLaunched");
        }
    }
}
