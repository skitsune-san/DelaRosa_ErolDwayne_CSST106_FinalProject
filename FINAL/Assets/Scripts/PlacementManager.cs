using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using TMPro;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

public class PlacementManager : MonoBehaviour
{
    public ARRaycastManager raycastManager;
    public ARPlaneManager planeManager;
    public GameObject binSetPrefab;
    public TrashSpawner spawner;
    public TMP_Text instructionText;   

    static readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();
    bool active, placed;

    void Start()
    {
        planeManager.enabled = false;
        instructionText.gameObject.SetActive(false);
    }

    // Called by MenuManager after the tutorial
    public void BeginPlacement()
    {
        planeManager.requestedDetectionMode = PlaneDetectionMode.Horizontal;
        planeManager.enabled = true;
        instructionText.gameObject.SetActive(true);
        active = true;
    }

    void Update()
    {
        if (!active || placed) return;

        // Live status message
        bool anyPlane = planeManager.trackables.count > 0;
        instructionText.text = anyPlane
            ? "Surface found! Tap it to place the bins."
            : "Slowly move your phone over the FLOOR or a TABLE to scan.";

        if (Touch.activeTouches.Count == 0) return;
        Touch t = Touch.activeTouches[0];
        if (t.phase != TouchPhase.Began) return;

        if (!raycastManager.Raycast(t.screenPosition, hits, TrackableType.PlaneWithinPolygon))
        {
            Debug.Log("Tap missed: no detected plane under the finger.");
            return;
        }

        if (binSetPrefab == null) { Debug.LogError("BinSet prefab is not assigned!"); return; }

        Pose pose = hits[0].pose;
        GameObject set = Instantiate(binSetPrefab, pose.position, Quaternion.identity);

        Camera cam = Camera.main;
        if (cam != null)
        {
            Vector3 dir = cam.transform.position - pose.position;
            dir.y = 0;
            if (dir != Vector3.zero) set.transform.rotation = Quaternion.LookRotation(dir);
        }
        else Debug.LogWarning("No camera tagged MainCamera found.");

        Transform sp = set.transform.Find("SpawnPoint");
        if (sp == null) Debug.LogError("BinSet prefab has no child named exactly 'SpawnPoint'!");
        spawner.Setup(sp);

        placed = true;
        planeManager.enabled = false;
        foreach (var plane in planeManager.trackables) plane.gameObject.SetActive(false);
        instructionText.gameObject.SetActive(false);

        GameManager.Instance.StartGame();
     }
}