using UnityEngine;
using UnityEngine.UI;
using Unity.Mathematics;
using System.Collections.Generic;
using System;
using UnityEngine.Splines;

public class PlanetRequestSpot : MonoBehaviour
{
    [SerializeField, Tooltip("Empty reference point for x position")]
    private Transform xPosRefPoint;

    [Header("UI For Request")]
    [SerializeField, Tooltip("Image slot for the toy being requested")]
    private Image requestedToyImage;
    [SerializeField, Tooltip("RectTransform of the bubble the image is in")]
    private RectTransform requestedToyBubble;

    private string requestedCombinedID;

    void Start()
    {
        ConfigureRequestOnSpawn();
    }

    // Update is called once per frame
    void Update()
    {
        ScaleAndRotateRequestBubble();

        //split.SetKnot(0, )
    }

    private void ConfigureRequestOnSpawn()
    {

        int humanID = UnityEngine.Random.Range(0, 2);
        int alienID = UnityEngine.Random.Range(0, 2);
        requestedCombinedID = humanID.ToString() + alienID.ToString();
        requestedToyImage.sprite = FindAnyObjectByType<CombinedToyManager>()._combinedToys[requestedCombinedID];
    }

    private void ScaleAndRotateRequestBubble()
    {
        // Changes the scale of the request bubble based on its position relative to the 'center' (x=0) of the planet
        double refDistance = math.abs(xPosRefPoint.position.x);
        if (refDistance < 2) refDistance = 2;
        double bubbleScale = math.remap(2, 10, 1, 0, refDistance);
        requestedToyBubble.localScale = new Vector3((float)bubbleScale, (float)bubbleScale);

        // Does the same with rotation, but accounts for direction (left/right)
        double bubbleRot = math.remap(-10, 10, -70, 70, xPosRefPoint.position.x);
        requestedToyBubble.localEulerAngles = new Vector3(0.0f, 0.0f, (float)bubbleRot);
    }
}
