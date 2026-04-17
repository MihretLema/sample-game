using UnityEngine;
using System.Collections;

public enum LightState { Red, Yellow, Green }

public class TrafficLight : MonoBehaviour
{
    public LightState state = LightState.Red;
    public float greenTime = 6f;
    public float yellowTime = 2f;
    public float redTime = 6f;

    private Coroutine cycle;

    void Start()
    {
        cycle = StartCoroutine(CycleRoutine());
    }

    IEnumerator CycleRoutine()
    {
        while (true)
        {
            SetState(LightState.Green);
            yield return new WaitForSeconds(greenTime);
            SetState(LightState.Yellow);
            yield return new WaitForSeconds(yellowTime);
            SetState(LightState.Red);
            yield return new WaitForSeconds(redTime);
        }
    }

    public void SetState(LightState s)
    {
        state = s;
        // TODO: update visual indicator (materials/animator)
        // Broadcast to nearby systems that light changed (e.g., traffic manager)
        SendMessage("OnTrafficLightChanged", state, SendMessageOptions.DontRequireReceiver);
    }
}
