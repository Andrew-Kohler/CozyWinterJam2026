using UnityEngine;

public class OverlapChecker : MonoBehaviour
{
    public bool Collided;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Target"))
        {
            Collided = true;
        }
    }
}
