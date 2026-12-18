using UnityEngine;

public class ProjectileCollision : MonoBehaviour
{
    [SerializeField]
    private Projectile parent;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        // When we make contact, destroy ourselves for now
        parent.DestroySelf();
    }
}
