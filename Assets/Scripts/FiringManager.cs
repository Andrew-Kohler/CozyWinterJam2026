using UnityEngine;

public class FiringManager : MonoBehaviour
{
    [SerializeField, Tooltip("The prefab representing our projectile")]
    private GameObject projectilePrefab;

    private PlayerControls playerControls;
    private Inventory inven;

    private int shotCount;
    void Start()
    {
        playerControls = FindAnyObjectByType<PlayerControls>();
        inven = FindAnyObjectByType<Inventory>();
    }
    // TODO: Link firing manager to inventory endpoint
    // TODO: New input system
    // Update is called once per frame
    void Update()
    {
        if (playerControls != null)
        {
            if (playerControls.ShootPresent.WasPressedThisFrame())
            {
                ++shotCount;
                RaycastHit hit;
                Ray ray = Camera.main.ScreenPointToRay(playerControls.FollowMouse.ReadValue<Vector2>());

                if (Physics.Raycast(ray, out hit))
                {
                    string id = inven.ShootProjectile();

                    if(id != null)
                    {
                        Debug.Log(hit.collider.name);
                        GameObject newProjectile = Instantiate(projectilePrefab, this.transform.position, Quaternion.identity);

                        // If we hit a target...
                        if (hit.transform.CompareTag("Target"))
                        {
                            newProjectile.GetComponent<Projectile>().SpawnTargetLocked(hit.transform.gameObject.GetComponent<PlanetRequestSpot>().XPosRefPoint, id);
                        }

                        // Otherwise...
                        else
                        {
                            newProjectile.GetComponent<Projectile>().SpawnMissed(hit.point, id);
                        }
                    }

                }
            }
        }
    }

    public int GetShotCount()
    {
        return shotCount;
    }

    public void ResetShotCount()
    {
        shotCount = 0;
    }
}
