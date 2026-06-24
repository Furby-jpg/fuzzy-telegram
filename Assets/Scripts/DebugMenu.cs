using UnityEngine;
using System.Collections.Generic;

public class DebugMenu : MonoBehaviour
{
    public static DebugMenu Instance;

    [Header("General")]
    public bool showOnStart = false;
    public KeyCode toggleKey = KeyCode.BackQuote; // ` key for editor/dev builds

    [Header("Furbling Spawning")]
    public GameObject furblingPrefab; // assign via inspector
    public Transform spawnParent;
    public Vector3 spawnOffset = new Vector3(0, 0.5f, 0);

    [Header("Settings")]
    public bool enableVerboseLogging = false;
    public bool godMode = false;

    private bool visible = false;
    private Rect windowRect = new Rect(20, 60, 360, 420);
    private Vector2 scroll = Vector2.zero;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        visible = showOnStart;
    }

    void Update()
    {
        // Toggle with keyboard for desktop/dev
        if (Input.GetKeyDown(toggleKey))
            visible = !visible;

        // Toggle on mobile with 3-finger tap
        #if UNITY_ANDROID || UNITY_IOS
        if (Input.touchCount >= 3)
        {
            for (int i = 0; i < Input.touchCount; i++)
            {
                if (Input.touches[i].phase == TouchPhase.Began)
                {
                    visible = !visible;
                    break;
                }
            }
        }
        #endif
    }

    void OnGUI()
    {
        if (!visible) return;
        windowRect = GUI.Window(123456, windowRect, DrawWindow, "Fuzzy Telegram — Debug Menu");
    }

    void DrawWindow(int id)
    {
        GUILayout.BeginVertical();

        scroll = GUILayout.BeginScrollView(scroll, GUILayout.Width(340), GUILayout.Height(340));

        GUILayout.Label("General");
        if (GUILayout.Button(enableVerboseLogging ? "Disable Verbose Logging" : "Enable Verbose Logging"))
        {
            enableVerboseLogging = !enableVerboseLogging;
            Log("Verbose logging: " + enableVerboseLogging);
        }

        godMode = GUILayout.Toggle(godMode, "God Mode (invulnerable)");

        GUILayout.Space(8);
        GUILayout.Label("Furblings");

        if (furblingPrefab == null)
        {
            GUILayout.Label("No furblingPrefab assigned.");
            if (GUILayout.Button("Try to find a Furbling prefab in scene"))
            {
                var candidate = GameObject.FindObjectOfType<GameObject>();
                // placeholder: user should assign in inspector
                Log("Please assign a furblingPrefab in the inspector.");
            }
        }
        else
        {
            if (GUILayout.Button("Spawn Furbling at Player"))
            {
                SpawnFurblingAtPlayer();
            }
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Spawn +1")) SpawnFurblingAtPosition(spawnParent != null ? spawnParent.position : Vector3.zero + spawnOffset);
            if (GUILayout.Button("Spawn x5")) { for (int i = 0; i < 5; i++) SpawnFurblingAtPosition(RandomSpawnPos()); }
            GUILayout.EndHorizontal();
        }

        GUILayout.Space(8);
        GUILayout.Label("World / Teleport");
        if (GUILayout.Button("Teleport Player to (0,1,0)"))
        {
            TeleportPlayer(Vector3.up);
        }

        GUILayout.Space(8);
        GUILayout.Label("Advanced");
        if (GUILayout.Button("Dump GameObjects to Log"))
        {
            DumpSceneObjects();
        }

        if (GUILayout.Button("Close Menu"))
        {
            visible = false;
        }

        GUILayout.EndScrollView();
        GUILayout.EndVertical();

        GUI.DragWindow(new Rect(0, 0, 10000, 20));
    }

    void SpawnFurblingAtPlayer()
    {
        Vector3 pos = (spawnParent != null) ? spawnParent.position + spawnOffset : Camera.main.transform.position + Camera.main.transform.forward * 2f + spawnOffset;
        SpawnFurblingAtPosition(pos);
    }

    void SpawnFurblingAtPosition(Vector3 pos)
    {
        if (furblingPrefab == null) { Log("furblingPrefab is null"); return; }
        var go = Instantiate(furblingPrefab, pos, Quaternion.identity, spawnParent);
        go.name = furblingPrefab.name + "_debug";
        Log("Spawned furbling: " + go.name + " at " + pos);
    }

    Vector3 RandomSpawnPos()
    {
        Vector3 center = (spawnParent != null) ? spawnParent.position : Camera.main.transform.position + Camera.main.transform.forward * 2f;
        return center + new Vector3(Random.Range(-1f, 1f), Random.Range(0.1f, 1.5f), Random.Range(-1f, 1f));
    }

    void TeleportPlayer(Vector3 offset)
    {
        var player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            player.transform.position = offset;
            Log("Teleported player to " + offset);
        }
        else
        {
            Log("Player object not found (requires 'Player' tag).");
        }
    }

    void DumpSceneObjects()
    {
        var all = GameObject.FindObjectsOfType<GameObject>();
        Log("Scene objects (" + all.Length + "):");
        int limit = Mathf.Min(all.Length, 200);
        for (int i = 0; i < limit; i++)
        {
            Log(" - " + all[i].name + " (active=" + all[i].activeInHierarchy + ")");
        }
        if (all.Length > limit) Log(" ...and " + (all.Length - limit) + " more");
    }

    void Log(string msg)
    {
        if (enableVerboseLogging)
            Debug.Log("[FuzzyTelegram Debug] " + msg);
    }
}
