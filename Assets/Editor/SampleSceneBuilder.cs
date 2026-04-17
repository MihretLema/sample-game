#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEditor.PrefabUtility;
using System.IO;

public static class SampleSceneBuilder
{
    [MenuItem("Tools/Setup/Create Sample Scene")]
    public static void CreateSampleScene()
    {
        // ensure folders
        Directory.CreateDirectory("Assets/Scenes");
        Directory.CreateDirectory("Assets/Prefabs");

        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        // Ground
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.position = Vector3.zero;
        ground.transform.localScale = new Vector3(1, 1, 1);

        // Player (capsule) with CharacterController and PlayerController
        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.transform.position = new Vector3(0, 1, 0);
        Object.DestroyImmediate(player.GetComponent<Collider>());
        var cc = player.AddComponent<CharacterController>();
        var pc = player.AddComponent<PlayerController>();
        pc.currentLane = 1;
        pc.forwardSpeed = 3f;

        // SwipeInput
        GameObject swipe = new GameObject("SwipeInput");
        swipe.AddComponent<SwipeInput>();

        // TrafficManager and spawn points
        GameObject tm = new GameObject("TrafficManager");
        var tmanager = tm.AddComponent<TrafficManager>();

        for (int i = 0; i < 3; i++)
        {
            GameObject sp = new GameObject("SpawnPoint_" + i);
            sp.transform.parent = tm.transform;
            sp.transform.position = new Vector3((i - 1) * 2.0f, 0.5f, 15f);
            sp.transform.forward = Vector3.back;
        }
        tmanager.spawnPoints = new Transform[3];
        for (int i = 0; i < 3; i++) tmanager.spawnPoints[i] = tm.transform.GetChild(i);

        // Create simple vehicle prefabs (cubes)
        string[] names = new string[] { "Car", "Bike", "Bus" };
        for (int i = 0; i < names.Length; i++)
        {
            GameObject v = GameObject.CreatePrimitive(PrimitiveType.Cube);
            v.name = names[i];
            v.transform.position = new Vector3(0, 0.5f, 20f + i * 2);
            var rb = v.AddComponent<Rigidbody>();
            rb.useGravity = false;
            string prefabPath = "Assets/Prefabs/" + names[i] + ".prefab";
            PrefabUtility.SaveAsPrefabAsset(v, prefabPath);
            Object.DestroyImmediate(v);
        }

        tmanager.carPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Car.prefab");
        tmanager.bikePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Bike.prefab");
        tmanager.busPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Bus.prefab");

        // TrafficLight
        GameObject tl = new GameObject("TrafficLight");
        var tlight = tl.AddComponent<TrafficLight>();
        tl.transform.position = new Vector3(0, 2, 10f);

        // ScoreManager
        GameObject sm = new GameObject("ScoreManager");
        sm.AddComponent<ScoreManager>();

        // VoiceFeedback
        GameObject vf = new GameObject("VoiceFeedback");
        var vfc = vf.AddComponent<VoiceFeedback>();
        var aus = vf.AddComponent<AudioSource>();
        vfc.audioSource = aus;

        // Save scene
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Main.unity");
        AssetDatabase.Refresh();
        Debug.Log("Sample scene created at Assets/Scenes/Main.unity. Open it and press Play.");
    }
}

#endif
