using UnityEngine;
using UnityEngine.SceneManagement;

public class HazardEffect : MonoBehaviour
{
    public enum HazardType
    {
        Spikes,
        SlowZone,
        PushBlock
    }

    public HazardType hazardType;

    [Header("Slow Zone Settings")]
    public float slowMultiplier = 0.4f;
    public float slowDamping = 4f;
    public float normalDamping = 0f;

    [Header("Push Block Settings")]
    public float pushForce = 8f;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        Rigidbody rb = other.GetComponent<Rigidbody>();

        if (hazardType == HazardType.Spikes)
        {
            LoseGame();
        }
        else if (hazardType == HazardType.SlowZone)
        {
            if (rb != null)
            {
                rb.linearVelocity *= slowMultiplier;
                rb.linearDamping = slowDamping;
            }
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        if (hazardType == HazardType.SlowZone)
        {
            Rigidbody rb = other.GetComponent<Rigidbody>();

            if (rb != null)
            {
                Vector3 velocity = rb.linearVelocity;
                velocity.x *= 0.85f;
                velocity.z *= 0.85f;
                rb.linearVelocity = velocity;
                rb.linearDamping = slowDamping;
            }
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        if (hazardType == HazardType.SlowZone)
        {
            Rigidbody rb = other.GetComponent<Rigidbody>();

            if (rb != null)
            {
                rb.linearDamping = normalDamping;
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
        {
            return;
        }

        Rigidbody rb = collision.gameObject.GetComponent<Rigidbody>();

        if (hazardType == HazardType.Spikes)
        {
            LoseGame();
        }
        else if (hazardType == HazardType.PushBlock)
        {
            if (rb != null)
            {
                Vector3 pushDirection = collision.transform.position - transform.position;
                pushDirection.y = 0.5f;
                rb.AddForce(pushDirection.normalized * pushForce, ForceMode.Impulse);
            }
        }
    }

    private void LoseGame()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.GameOver();
        }
    }
}