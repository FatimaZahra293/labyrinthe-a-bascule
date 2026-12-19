using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Contrôle l'inclinaison du plateau à l'aide du clavier,
/// en limitant chaque axe entre -maxAngle et +maxAngle degrés.
/// </summary>
public class BoardController : MonoBehaviour
{
    [Header("Paramètres d'inclinaison")]
    [SerializeField] private float tiltSpeed = 40f;
    [SerializeField] private float maxAngle = 15f;

    private float currentX = 0f;
    private float currentZ = 0f;
    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        if (Keyboard.current == null) return;

        float inputX = 0f; // Avant / Arrière (rotation autour de X)
        float inputZ = 0f; // Gauche / Droite (rotation autour de Z)

        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
            inputX += 1f;
        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
            inputX -= 1f;

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            inputZ += 1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            inputZ -= 1f;

        currentX = Mathf.Clamp(currentX + inputX * tiltSpeed * Time.fixedDeltaTime, -maxAngle, maxAngle);
        currentZ = Mathf.Clamp(currentZ + inputZ * tiltSpeed * Time.fixedDeltaTime, -maxAngle, maxAngle);

        Quaternion targetRotation = Quaternion.Euler(currentX, 0f, currentZ);
        if (rb != null)
            rb.MoveRotation(targetRotation);
        else
            transform.localRotation = targetRotation;
    }
}
