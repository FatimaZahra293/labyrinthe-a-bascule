using UnityEngine;

/// <summary>
/// Gère le point de réapparition de la bille et la replace
/// avec une vitesse nulle lorsqu'elle tombe dans un trou.
/// </summary>
public class BallRespawn : MonoBehaviour
{
    [SerializeField] private Transform initialSpawnPoint;

    private Transform currentRespawnPoint;
    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        currentRespawnPoint = initialSpawnPoint;
    }

    /// <summary>
    /// Met à jour le point de réapparition (appelé par un Checkpoint).
    /// </summary>
    public void SetRespawnPoint(Transform newPoint)
    {
        currentRespawnPoint = newPoint;
    }

    /// <summary>
    /// Replace la bille au dernier point de réapparition et remet sa vitesse à zéro.
    /// </summary>
    public void Respawn()
    {
        if (currentRespawnPoint == null) return;

        transform.position = currentRespawnPoint.position;

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.WakeUp();
        }
    }
}
