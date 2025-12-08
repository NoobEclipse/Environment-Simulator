using UnityEngine;

public class OrbitalCameraController : MonoBehaviour
{
    // --- Public Settings (Adjust in Inspector) ---
    public Transform target;          // The object the camera rotates around (The Jar).
    public float distance = 5.0f;     // The distance the camera is from the target.
    public float rotationSpeed = 5.0f; // How fast the camera rotates.
    public float scrollSpeed = 10.0f;  // How fast the distance changes when scrolling.

    // --- Private Variables ---
    private float currentX = 0.0f;
    private float currentY = 0.0f;
    private float Y_ANGLE_MIN = -30.0f; // Limit camera vertical angle (prevents flipping)
    private float Y_ANGLE_MAX = 80.0f;

    void Start()
    {
        // If no target is set, try to use this object as the pivot (it will be an empty GameObject).
        if (target == null)
        {
            Debug.LogError("Orbital Camera Target not set! Please assign the Jar/Capsule transform.");
        }
    }

    void Update()
    {
        // --- 1. Get User Input (Mouse Movement) ---
        // Only allow rotation when the right mouse button is held down (or adjust to your preference).
        if (Input.GetMouseButton(1)) // Right-click held
        {
            currentX += Input.GetAxis("Mouse X") * rotationSpeed;
            currentY -= Input.GetAxis("Mouse Y") * rotationSpeed;

            // Clamp the vertical angle to keep the camera above/around the jar.
            currentY = Mathf.Clamp(currentY, Y_ANGLE_MIN, Y_ANGLE_MAX);
        }

        // --- 2. Get User Input (Scroll for Zoom) ---
        float scrollInput = Input.GetAxis("Mouse ScrollWheel");
        distance -= scrollInput * scrollSpeed;

        // Clamp the distance to prevent the camera from going too far or clipping inside the jar.
        distance = Mathf.Clamp(distance, 2f, 10f); // Adjust min/max distance as needed.
    }

    void LateUpdate()
    {
        // Only run if the target is set.
        if (target != null)
        {
            // --- 3. Calculate Rotation ---
            Quaternion rotation = Quaternion.Euler(currentY, currentX, 0);

            // --- 4. Calculate Position ---
            // The position is calculated by moving 'distance' units back from the target, rotated by the calculated quaternion.
            Vector3 position = target.position - (rotation * Vector3.forward * distance);

            // --- 5. Apply Position and Rotation to Camera ---
            transform.position = position;
            transform.rotation = rotation;
        }
    }
}