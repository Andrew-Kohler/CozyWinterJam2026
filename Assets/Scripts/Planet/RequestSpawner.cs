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

    void Start()
    {
        timeToNextRequest = secondsBetweenRequests;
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
        GameObject newRequest = Instantiate(requestPrefab, Vector3.zero, Quaternion.Euler(-90, 0, -90));
        newRequest.transform.localScale = new Vector3(10.1f, 10.1f, 10.1f);
        newRequest.transform.Rotate(new Vector3(0, UnityEngine.Random.Range(23, -26), UnityEngine.Random.Range(0, -60)));
        newRequest.transform.SetParent(parentTransform);
    }
}
