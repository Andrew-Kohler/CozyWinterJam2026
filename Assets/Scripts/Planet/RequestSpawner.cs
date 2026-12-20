using UnityEngine;
using Unity.Mathematics;
using System.Collections.Generic;
using System.Collections;

public class RequestSpawner : MonoBehaviour
{
    // TODO
    // Overlap checking for each spawn instead of just last spawn (we should never spawn if it will overlap another spot)
    // Active instance counting so we can have an upper limit
    [SerializeField, Tooltip("The prefab of a typical request")]
    private GameObject requestPrefab;
    [SerializeField, Tooltip("The prefab of an empty so that we can check our rotations")]
    private GameObject checkerPrefab;
    [SerializeField, Tooltip("The rotating planet transform")]
    private Transform parentTransform;
    [SerializeField, Tooltip("Time between spawning new requests")]
    private float secondsBetweenRequests;

    private float timeToNextRequest;

    private float lastYRot;
    private float lastZRot;

    public List<PlanetRequestSpot> activeTargets;

    void Start()
    {
        //timeToNextRequest = secondsBetweenRequests;
    }

    private void OnEnable()
    {
        activeTargets.Clear();
    }

    // Update is called once per frame
    void Update()
    {
        timeToNextRequest -= Time.deltaTime;
        if(timeToNextRequest < 0)
        {
            StartCoroutine(DoSpawnNewRequest());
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

        GameObject checker = Instantiate(checkerPrefab, Vector3.zero, Quaternion.Euler(-90, 0, -90));
        checker.transform.localScale = new Vector3(10.1f, 10.1f, 10.1f);
        checker.transform.Rotate(new Vector3(0, nextYRot, nextZRot));
        checker.transform.SetParent(parentTransform);

        float safetyTimer = .4f;

        while (!passedCheck)
        {
            if(checker.GetComponent<OverlapChecker>().Collided)
            {
                Debug.Log("Collided, retrying");
                nextYRot = UnityEngine.Random.Range(23, -26);
                nextZRot = UnityEngine.Random.Range(0, -60);
                passedCheck = false;

                Destroy(checker);
                checker = Instantiate(checkerPrefab, Vector3.zero, Quaternion.Euler(-90, 0, -90));
                checker.transform.localScale = new Vector3(10.1f, 10.1f, 10.1f);
                checker.transform.Rotate(new Vector3(0, nextYRot, nextZRot));
                checker.transform.SetParent(parentTransform);

                safetyTimer = .4f;
                break;
            }
            else
            {
                safetyTimer -= Time.deltaTime;
                if(safetyTimer < 0)
                {
                    passedCheck = true;
                }
                
            }

/*            if(activeTargets.Count > 0)
            {
                foreach (PlanetRequestSpot spot in activeTargets)
                {
                    // Global measures don't work, need to go by local
                    if (math.distance(checker.transform.localEulerAngles.y, spot.transform.localEulerAngles.y) > 13 || math.distance(checker.transform.localEulerAngles.z, spot.transform.localEulerAngles.z) > 13)
                    {
                        passedCheck = true;
                        Debug.Log("ACCEPTED Y DISTANCE: " + math.distance(nextYRot, spot.transform.rotation.eulerAngles.y));
                        Debug.Log("ACCEPTED Z DISTANCE: " + math.distance(nextZRot, spot.transform.rotation.eulerAngles.z));
                    }
                    else
                    {
                        nextYRot = UnityEngine.Random.Range(23, -26);
                        nextZRot = UnityEngine.Random.Range(0, -60);
                        passedCheck = false;

                        Destroy(checker);
                        checker = Instantiate(checkerPrefab, Vector3.zero, Quaternion.Euler(-90, 0, -90));
                        checker.transform.Rotate(new Vector3(0, nextYRot, nextZRot));
                        checker.transform.SetParent(parentTransform);
                        break;
                    }
                }
            }
            else
            {
                passedCheck = true;
            }*/
        }
        Destroy(checker);

        GameObject newRequest = Instantiate(requestPrefab, Vector3.zero, Quaternion.Euler(-90, 0, -90));
        newRequest.transform.localScale = new Vector3(10.1f, 10.1f, 10.1f);
        newRequest.transform.Rotate(new Vector3(0, nextYRot, nextZRot));
        newRequest.transform.SetParent(parentTransform);

        activeTargets.Add(newRequest.GetComponent<PlanetRequestSpot>());
    }

    private IEnumerator DoSpawnNewRequest()
    {
        // Check to make sure that we don't overlap the next spawn with the last one
        // Doesn't entirely prevent overlaps but does well enough for now
        bool passedCheck = false;
        float nextYRot = UnityEngine.Random.Range(23, -26);
        float nextZRot = UnityEngine.Random.Range(0, -60);

        GameObject checker = Instantiate(checkerPrefab, Vector3.zero, Quaternion.Euler(-90, 0, -90));
        checker.transform.localScale = new Vector3(10.1f, 10.1f, 10.1f);
        checker.transform.Rotate(new Vector3(0, nextYRot, nextZRot));
        checker.transform.SetParent(parentTransform);

        while (!passedCheck)
        {
            yield return new WaitForSeconds(.1f);
            if (checker.GetComponent<OverlapChecker>().Collided)
            {
                Debug.Log("Collided, retrying");
                nextYRot = UnityEngine.Random.Range(23, -26);
                nextZRot = UnityEngine.Random.Range(0, -60);
                passedCheck = false;

                Destroy(checker);
                checker = Instantiate(checkerPrefab, Vector3.zero, Quaternion.Euler(-90, 0, -90));
                checker.transform.localScale = new Vector3(10.1f, 10.1f, 10.1f);
                checker.transform.Rotate(new Vector3(0, nextYRot, nextZRot));
                checker.transform.SetParent(parentTransform);
            }
            else
            {
                passedCheck = true;
            }
            
        }
        Destroy(checker);

        GameObject newRequest = Instantiate(requestPrefab, Vector3.zero, Quaternion.Euler(-90, 0, -90));
        newRequest.transform.localScale = new Vector3(10.1f, 10.1f, 10.1f);
        newRequest.transform.Rotate(new Vector3(0, nextYRot, nextZRot));
        newRequest.transform.SetParent(parentTransform);

        activeTargets.Add(newRequest.GetComponent<PlanetRequestSpot>());
    }
}
