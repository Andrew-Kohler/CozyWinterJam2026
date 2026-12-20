using UnityEngine;
using UnityEngine.UI;
using Unity.Mathematics;
using System.Collections.Generic;
using System;
using UnityEngine.Splines;
using Unity.Scripting.LifecycleManagement;

public class PlanetRequestSpot : MonoBehaviour
{
    [SerializeField, Tooltip("Empty reference point for x position")]
    public Transform XPosRefPoint;
    [SerializeField, Tooltip("Material we change to on a good hit")]
    private Material successMaterial;

    [Header("UI For Request")]
    [SerializeField, Tooltip("Image slot for the toy being requested")]
    private Image requestedToyImage;
    [SerializeField, Tooltip("RectTransform of the bubble the image is in")]
    private RectTransform requestedToyBubble;

    private string requestedCombinedID;

    public bool Success;

    public delegate void OnRequestFulfilled(int points);
    [NoAutoStaticsCleanup]
    public static event OnRequestFulfilled onRequestFulfilled;
    public delegate void OnRequestFailed();
    [NoAutoStaticsCleanup]
    public static event OnRequestFailed onRequestFailed;

    void Start()
    {
        ConfigureRequestOnSpawn();
    }

    void Update()
    {
        ScaleAndRotateRequestBubble();
    }

    // Checks a projectile ID to see if it matches this spawn spot
    public void CheckForSuccess(string id)
    {

        if (id == requestedCombinedID)
        {
            // Tell the points manager that we got a hit
            onRequestFulfilled?.Invoke(1000);
            // Turn off the request bubble
            requestedToyBubble.gameObject.SetActive(false);
            // Change the material
            this.GetComponent<MeshRenderer>().SetMaterials(new List<Material>() { successMaterial });
            // Turn off collision
            this.GetComponent<BoxCollider>().enabled = false;

            Success = true;
        }
        else
        {
            // Register a strike
            onRequestFailed?.Invoke();
        }
    }

    // Generates a random toy request on spawn
    private void ConfigureRequestOnSpawn()
    {
        int humanID = UnityEngine.Random.Range(0, 3);
        int alienID = UnityEngine.Random.Range(0, 3);
        requestedCombinedID = humanID.ToString() + alienID.ToString();
        requestedToyImage.sprite = FindAnyObjectByType<CombinedToyManager>()._combinedToys[requestedCombinedID];
    }

    // Responsible for the way the request bubble moves
    private void ScaleAndRotateRequestBubble()
    {
        // Changes the scale of the request bubble based on its position relative to the 'center' (x=0) of the planet
        double refDistance = math.abs(XPosRefPoint.position.x);
        if (refDistance < 2) refDistance = 2;
        double bubbleScale = math.remap(2, 10, 1, 0, refDistance);
        requestedToyBubble.localScale = new Vector3((float)bubbleScale, (float)bubbleScale);

        // Does the same with rotation, but accounts for direction (left/right)
        double bubbleRot = math.remap(-10, 10, -70, 70, XPosRefPoint.position.x);
        requestedToyBubble.localEulerAngles = new Vector3(0.0f, 0.0f, (float)bubbleRot);
    }
}
