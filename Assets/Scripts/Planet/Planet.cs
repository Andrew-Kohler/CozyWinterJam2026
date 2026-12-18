using UnityEngine;
using Unity;

public class Planet : MonoBehaviour
{

    [SerializeField, Tooltip("The speed at which the planet rotates")]
    private float planetSpeed = 5.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        this.transform.localEulerAngles = new Vector3(this.transform.localEulerAngles.x, this.transform.localEulerAngles.y, this.transform.localEulerAngles.z + (planetSpeed * Time.deltaTime));
    }
}
