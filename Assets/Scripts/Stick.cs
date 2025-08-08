using UnityEngine;

public class CameraRelativeChild : MonoBehaviour
{
    public Vector3 cameraOffset; // Position offset relative to camera

    private Camera mainCam;

    void Start()
    {
        mainCam = Camera.main;
        if (mainCam == null)
        {
            Debug.LogError("CameraRelativeChild: No main camera found!");
        }
    }

    void LateUpdate()
    {
        if (mainCam == null) return;

        // Set this object’s world position relative to the camera
        transform.position = mainCam.transform.position + cameraOffset;
    }
}
