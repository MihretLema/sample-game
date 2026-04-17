using UnityEngine;

public class SwipeInput : MonoBehaviour
{
    public enum SwipeDir { None, Left, Right, Up, Down }
    public float minSwipeDistance = 50f; // pixels

    private Vector2 startPos;
    private bool couldBeSwipe = false;
    private SwipeDir lastSwipe = SwipeDir.None;

    void Update()
    {
        lastSwipe = SwipeDir.None; // reset each frame unless a swipe is detected

        if (Input.touchSupported && Input.touchCount > 0)
        {
            Touch t = Input.GetTouch(0);
            if (t.phase == TouchPhase.Began)
            {
                startPos = t.position;
                couldBeSwipe = true;
            }
            else if ((t.phase == TouchPhase.Moved || t.phase == TouchPhase.Ended) && couldBeSwipe)
            {
                Vector2 diff = t.position - startPos;
                if (diff.magnitude >= minSwipeDistance)
                {
                    DetermineSwipe(diff);
                    couldBeSwipe = false;
                }
                else if (t.phase == TouchPhase.Ended) couldBeSwipe = false;
            }
        }
        else
        {
            // Mouse fallback for Editor testing
            if (Input.GetMouseButtonDown(0))
            {
                startPos = Input.mousePosition;
                couldBeSwipe = true;
            }
            if (Input.GetMouseButton(0) && couldBeSwipe)
            {
                Vector2 diff = (Vector2)Input.mousePosition - startPos;
                if (diff.magnitude >= minSwipeDistance)
                {
                    DetermineSwipe(diff);
                    couldBeSwipe = false;
                }
            }
            if (Input.GetMouseButtonUp(0)) couldBeSwipe = false;
        }
    }

    void DetermineSwipe(Vector2 diff)
    {
        if (Mathf.Abs(diff.x) > Mathf.Abs(diff.y))
        {
            lastSwipe = diff.x > 0 ? SwipeDir.Right : SwipeDir.Left;
        }
        else
        {
            lastSwipe = diff.y > 0 ? SwipeDir.Up : SwipeDir.Down;
        }
    }

    // Returns last swipe and clears it
    public SwipeDir GetSwipe()
    {
        var s = lastSwipe;
        lastSwipe = SwipeDir.None;
        return s;
    }
}
