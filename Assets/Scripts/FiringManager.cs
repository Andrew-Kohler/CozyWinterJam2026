using UnityEngine;

public class FiringManager : MonoBehaviour
{
    [SerializeField, Tooltip("The prefab representing our projectile")]
    private GameObject projectilePrefab;
    void Start()
    {
        
    }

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
                Transform objectHit = hit.transform;
                GameObject newProjectile = Instantiate(projectilePrefab, this.transform.position, Quaternion.identity);
                // If we hit a target...
                if(hit.transform.CompareTag("Target"))
                {

                }

                // Otherwise...
                else
                {
                    newProjectile.GetComponent<Projectile>().SpawnMissed(hit.point);
                }
            }
        }
    }
}
