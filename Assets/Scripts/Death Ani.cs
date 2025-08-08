using UnityEngine;

public class DeathScreenAnimator : MonoBehaviour
{

    public GameController gameController;
    public float lerpSpeed = 5f;

    private Vector3 offscreenLeft = new Vector3(-1920f, 0f, 0f);
    private Vector3 center = new Vector3(0f, 0f, 0f);
    private Vector3 offscreenRight = new Vector3(1920f, 0f, 0f);

    private RectTransform rectTransform;

    private enum State { Idle, MovingIn, WaitingAtCenter, MovingOut }
    private State currentState = State.Idle;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        rectTransform.anchoredPosition = offscreenLeft;
    }

    void Update()
    {
        switch (currentState)
        {
            case State.MovingIn:
                rectTransform.anchoredPosition = Vector3.Lerp(rectTransform.anchoredPosition, center, Time.deltaTime * lerpSpeed);

                if (Vector3.Distance(rectTransform.anchoredPosition, center) < 0.1f)
                {
                    rectTransform.anchoredPosition = center;
                    currentState = State.WaitingAtCenter;
                }
                break;

            case State.MovingOut:
                rectTransform.anchoredPosition = Vector3.Lerp(rectTransform.anchoredPosition, offscreenRight, Time.deltaTime * lerpSpeed);

                if (Vector3.Distance(rectTransform.anchoredPosition, offscreenRight) < 0.1f)
                {
                    gameController.Screen = "menu";
                    rectTransform.anchoredPosition = offscreenLeft;
                    currentState = State.Idle;
                    Time.timeScale = 0;

                }
                break;
            case State.Idle:
                break;
        }
    }

    public void Death()
    {
        currentState = State.MovingIn;
    }

    public void Revive()
    {
        if (currentState == State.WaitingAtCenter)
        {
            currentState = State.MovingOut;
        }
    }
}
