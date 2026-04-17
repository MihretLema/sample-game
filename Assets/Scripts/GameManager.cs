using UnityEngine;

public class GameManager : MonoBehaviour
{
    public ScoreManager scoreManager;
    public VoiceFeedback voiceFeedback;

    public void OnPlayerApproachesCrossing(TrafficLight light)
    {
        if (light.state == LightState.Red)
        {
            voiceFeedback.WarnStopAtRed();
            // Expect player to stop; if they cross, give gentle negative feedback
        }
        else if (light.state == LightState.Green)
        {
            // allow crossing
        }
    }

    public void OnPlayerCrossedAtZebra(bool safe)
    {
        if (safe)
        {
            scoreManager.OnSafeCrossing();
            voiceFeedback.PraiseSafeCrossing();
        }
    }
}
