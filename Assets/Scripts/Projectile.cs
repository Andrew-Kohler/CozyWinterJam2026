using UnityEngine;
using UnityEngine.Splines;

public class Projectile : MonoBehaviour
{
    [SerializeField]
    private SplineContainer splinePath;

    private Transform targetLockTransform;

    public string ProjectileID;
    public bool TargetLocked;

    void Start()
    {
        // Set the position of the spline path and ensure that the start point is where our spaceship is
        splinePath.transform.position = this.transform.position;
        BezierKnot val = new BezierKnot();
        val.Position = Vector3.zero;
        splinePath.Spline.SetKnot(0, val);
    }

    // Update is called once per frame
    void Update()
    {
        if(TargetLocked)
        {
            // If we have target lock, we want to maintain it as the planet rotates
            BezierKnot val = new BezierKnot();
            val.Position = this.transform.InverseTransformPoint(targetLockTransform.transform.position);
            val.Rotation = Quaternion.identity;
            val.TangentIn = 2;
            val.TangentOut = 2;
            splinePath.Spline.SetKnot(1, val);
        }
    }

    public void SpawnTargetLocked(Transform trackingTransform, string id)
    {
        TargetLocked = true;
        ProjectileID = id;

        targetLockTransform = trackingTransform;
    }

    public void SpawnMissed(Vector3 pointInSpace, string id)
    {
        TargetLocked = false;
        ProjectileID = id;

        // No target lock; we set the spline endpoint once and let it fly
        BezierKnot val = new BezierKnot();
        val.Position = this.transform.InverseTransformPoint(pointInSpace);
        val.Rotation = Quaternion.identity;
        val.TangentIn = 2;
        val.TangentOut = 2;
        splinePath.Spline.SetKnot(1, val);
    }

    public void DestroySelf()
    {
        Destroy(this.gameObject);
    }
}
