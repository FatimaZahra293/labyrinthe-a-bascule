using UnityEngine;

/// <summary>
/// Détecte lorsque la bille entre dans un trou et déclenche sa réapparition.
/// </summary>
public class Hole : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        BallRespawn ball = other.GetComponent<BallRespawn>();
        if (ball != null)
        {
            ball.Respawn();
        }
    }
}
