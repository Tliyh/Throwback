using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;           // Drag your player here
    public float maxSpeed = 10f;       // Max follow speed
    public float minSpeed = 2f;        // Min follow speed
    public float slowdownDistance = 5f; // How close before slowing down

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 targetPos = new Vector3(target.position.x, target.position.y, transform.position.z);
        Vector3 direction = targetPos - transform.position;
        float distance = direction.magnitude;

        if (distance > 0.01f)
        {
            float speed = Mathf.Lerp(minSpeed, maxSpeed, distance / slowdownDistance);
            transform.position += direction.normalized * speed * Time.deltaTime;
        }
    }
}
