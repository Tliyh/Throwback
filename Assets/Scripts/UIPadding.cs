using UnityEngine;

public class Pin2DObjectToTopLeft : MonoBehaviour
{
    public Vector2 worldOffset = new Vector2(1f, -1f); // Offset in world units from top-left
    public Camera cam;

    void Start()
    {
        if (cam == null)
            cam = Camera.main;
    }

    void LateUpdate()
    {
        Vector3 topLeftScreen = new Vector3(0, Screen.height, cam.nearClipPlane);
        Vector3 topLeftWorld = cam.ScreenToWorldPoint(topLeftScreen);

        // Apply offset in world units
        transform.position = topLeftWorld + (Vector3)worldOffset;
    }
}
