using UnityEngine;
using UnityEngine.UI;

public class MouseMove : MonoBehaviour {

    public float scale;
    public Vector2 og;

    void Start(){
        og = transform.position;
    }


    void FixedUpdate(){
        float x = Input.mousePosition.x;
        float y = Input.mousePosition.y;

        Vector2 offset = new Vector2(
        ((x / Screen.width)-0.5f) * scale,
        ((y / Screen.height)-0.5f) * scale * 0.8f
        );

        transform.position = og + offset;
    }

}