using UnityEngine;

/// <summary>
/// Enregistre ce point comme nouveau point de réapparition lorsque la bille le touche.
/// </summary>
public class Checkpoint : MonoBehaviour
{
    [SerializeField] private Renderer flagRenderer;
    [SerializeField] private Color activatedColor = Color.green;

    private bool activated = false;

    private void OnTriggerEnter(Collider other)
    {
        if (activated) return;

        BallRespawn ball = other.GetComponent<BallRespawn>();
        if (ball != null)
        {
            activated = true;
            ball.SetRespawnPoint(transform);

            if (flagRenderer != null)
            {
                flagRenderer.material.color = activatedColor;
            }

            Debug.Log($"Checkpoint activé : {gameObject.name}");
        }
    }
}
