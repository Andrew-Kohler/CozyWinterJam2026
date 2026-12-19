using UnityEngine;
using Unity.Mathematics;

public class RequestSpawner : MonoBehaviour
{
    [SerializeField, Tooltip("The prefab of a typical request")]
    private GameObject requestPrefab;
    [SerializeField, Tooltip("The rotating planet transform")]
    private Transform parentTransform;
    [SerializeField, Tooltip("Time between spawning new requests")]
    private float secondsBetweenRequests;

    private float timeToNextRequest;

    private float lastYRot;
    private float lastZRot;

    void Start()
    {
        //timeToNextRequest = secondsBetweenRequests;
    }

    // Update is called once per frame
    void Update()
    {
        timeToNextRequest -= Time.deltaTime;
        if(timeToNextRequest < 0)
        {
            SpawnNewRequest();
            timeToNextRequest = secondsBetweenRequests;
        }
    }

    private void SpawnNewRequest()
    {
        // Check to make sure that we don't overlap the next spawn with the last one
        // Doesn't entirely prevent overlaps but does well enough for now
        bool passedCheck = false;
        float nextYRot = UnityEngine.Random.Range(23, -26);
        float nextZRot = UnityEngine.Random.Range(0, -60);
        while (!passedCheck)
        {
            if(math.abs(nextYRot - lastYRot) > 13 ||  math.abs(nextZRot - lastZRot) > 13)
            {
                passedCheck = true;
            }
            else
            {
                nextYRot = UnityEngine.Random.Range(23, -26);
                nextZRot = UnityEngine.Random.Range(0, -60);
            }
        }
        lastYRot = nextYRot;
        lastZRot = nextZRot;

        GameObject newRequest = Instantiate(requestPrefab, Vector3.zero, Quaternion.Euler(-90, 0, -90));
        newRequest.transform.localScale = new Vector3(10.1f, 10.1f, 10.1f);
        newRequest.transform.Rotate(new Vector3(0, nextYRot, nextZRot));
        newRequest.transform.SetParent(parentTransform);
    }
}
