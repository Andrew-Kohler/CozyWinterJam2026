using UnityEngine;

public class FiringManager : MonoBehaviour
{
    [SerializeField, Tooltip("The prefab representing our projectile")]
    private GameObject projectilePrefab;
    void Start()
    {
        
    }
    // TODO: Link firing manager to inventory endpoint
    // TODO: New input system
    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log("Click");
            RaycastHit hit;
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out hit))
            {
                Debug.Log(hit.collider.name);
                GameObject newProjectile = Instantiate(projectilePrefab, this.transform.position, Quaternion.identity);
                // If we hit a target...
                if(hit.transform.CompareTag("Target"))
                {
                    newProjectile.GetComponent<Projectile>().SpawnTargetLocked(hit.transform.gameObject.GetComponent<PlanetRequestSpot>().XPosRefPoint, "00");
                }

                // Otherwise...
                else
                {
                    newProjectile.GetComponent<Projectile>().SpawnMissed(hit.point, "00");
                }
            }
        }
    }
}
