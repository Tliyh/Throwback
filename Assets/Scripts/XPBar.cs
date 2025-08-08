using UnityEngine;

public class XPBarFill : MonoBehaviour
{
    public Transform fillTransform;

    void Update()
    {
        int xp = GameController.playerXP;

        // Find the smallest n such that n^2 > xp
        int upperRoot = 1;
        while (upperRoot * upperRoot <= xp)
        {
            upperRoot++;
        }

        int lowerXP = (upperRoot - 1) * (upperRoot - 1);
        int upperXP = upperRoot * upperRoot;

        float t = Mathf.InverseLerp(lowerXP, upperXP, xp); // value from 0 to 1

        Vector3 scale = fillTransform.localScale;
        scale.x = Mathf.Clamp01(t);
        fillTransform.localScale = scale;
    }
}
