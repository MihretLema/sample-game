using UnityEngine;
using System.Collections.Generic;

public class ScoreManager : MonoBehaviour
{
    public int coins = 0;
    public int stars = 0;
    public List<string> badges = new List<string>();

    public void AddCoin(int amount = 1)
    {
        coins += amount;
        // TODO: update UI
    }

    public void AddStar(int amount = 1)
    {
        stars += amount;
    }

    public void AwardBadge(string id)
    {
        if (!badges.Contains(id)) badges.Add(id);
        // TODO: show badge UI
    }

    public void OnSafeCrossing()
    {
        AddCoin(5);
        AddStar(1);
    }

    public void OnObeyedTrafficRule()
    {
        AddCoin(2);
    }
}
