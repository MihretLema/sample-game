using UnityEngine;
using System.Collections;

public class TrafficManager : MonoBehaviour
{
    public Transform[] spawnPoints; // lane spawn points
    public GameObject carPrefab;
    public GameObject busPrefab;
    public GameObject bikePrefab;
    public float spawnInterval = 2.5f;
    public float vehicleSpeed = 3.5f;

    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while (true)
        {
            SpawnVehicleRandom();
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    void SpawnVehicleRandom()
    {
        if (spawnPoints.Length == 0) return;
        int laneIndex = Random.Range(0, spawnPoints.Length);
        Transform sp = spawnPoints[laneIndex];
        GameObject prefab = ChoosePrefab();
        GameObject go = Instantiate(prefab, sp.position, sp.rotation);
        var rb = go.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.velocity = sp.forward * vehicleSpeed;
        }
        // Make vehicles listen for traffic lights via messaging or TrafficLight queries
    }

    GameObject ChoosePrefab()
    {
        float r = Random.value;
        if (r < 0.7f) return carPrefab;
        if (r < 0.9f) return bikePrefab;
        return busPrefab;
    }

    // Optional reaction to traffic lights
    void OnTrafficLightChanged(LightState s)
    {
        // Could slow or stop vehicles near crossings when red.
    }
}
