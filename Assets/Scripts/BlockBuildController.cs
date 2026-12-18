using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class BlockBuildController : MonoBehaviour
{
    public ARRaycastManager raycastManager; //AR Foundation detecting plane
    public Camera arCamera;
    public GameObject dirtPrefab;
    public GameObject glassPrefab;
    public GameObject oakPlankPrefab;
    public GameObject stonePrefab;
    public AudioSource placeAudioSource; //AudioSource that plays on placement

    private GameObject selectedPrefab; //Tracks whichever block button was clicked
    private readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();
    private readonly List<GameObject> spawnedBlocks = new List<GameObject>(); //Tracks spawned blocks so the Reset button can destroy them

    private void Awake()
    {
        selectedPrefab = dirtPrefab; //Default block so tapping works immediately
        if (arCamera == null) arCamera = Camera.main;
    }

    //Public methods wired to BuildPanel UI buttons using the OnClick() function
    public void SelectDirt() => selectedPrefab = dirtPrefab;
    public void SelectGlass() => selectedPrefab = glassPrefab;
    public void SelectOakPlank() => selectedPrefab = oakPlankPrefab;
    public void SelectStone() => selectedPrefab = stonePrefab;

    public void ResetBlocks()
    {
        for (int i = 0; i < spawnedBlocks.Count; i++)
            if (spawnedBlocks[i] != null) Destroy(spawnedBlocks[i]); //Clears spawned scene objects
        spawnedBlocks.Clear(); //Empties tracking list for a fresh Open House visitor
    }

    private void Update()
    {
        if (selectedPrefab == null || arCamera == null) return;
        if (!TryGetTapPosition(out Vector2 screenPos)) return;
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return; //Prevents placing blocks when clicking on UI buttons

        Ray ray = arCamera.ScreenPointToRay(screenPos); //Converts 2D tap coordinates into a 3D coordinates

        if (Physics.Raycast(ray, out RaycastHit blockHit))
        {
            Collider hitCol = blockHit.collider;
            if (hitCol != null && spawnedBlocks.Contains(hitCol.gameObject)) //Confirms click on placed block
            {
                float blockHeight = hitCol.bounds.size.y; //Measures the height of the hit block
                Vector3 stackPos = hitCol.bounds.center + Vector3.up * blockHeight; //Snaps new block directly onto the top of the block
                SpawnBlock(stackPos, hitCol.transform.rotation);
                return;
            }
        }

        if (raycastManager != null && raycastManager.Raycast(screenPos, hits, TrackableType.PlaneWithinPolygon))
        {
            Pose pose = hits[0].pose; //Closest detected plane hit point & orientation
            SpawnBlock(pose.position, Quaternion.identity); //Keeps floor blocks aligned upright
        }
    }

    private void SpawnBlock(Vector3 position, Quaternion rotation)
    {
        GameObject block = Instantiate(selectedPrefab, position, rotation); //Spawns the chosen block prefab
        spawnedBlocks.Add(block); //Registers it for ResetBlocks() and stacking checks

        if (placeAudioSource != null)
            placeAudioSource.Play(); //Plays the placement SFX once per block
    }

    private bool TryGetTapPosition(out Vector2 pos)
    {
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame) //Android touch input
        {
            pos = Touchscreen.current.primaryTouch.position.ReadValue();
            return true;
        }
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            pos = Mouse.current.position.ReadValue();
            return true;
        }
        pos = default;
        return false;
    }
}
