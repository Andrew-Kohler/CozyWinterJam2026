using UnityEngine;
using UnityEngine.Splines;

public class FiringMechanism : MonoBehaviour
{
    // DEPRECATED!!!!!!!!!!!!!!!




    // DEPRECATED!!!!!!!!!!!!!!!


    public SplineContainer TestSpline;
    public Transform TestTarget;

    void Start()
    {
        TestSpline.transform.position = this.transform.position;
        BezierKnot val = new BezierKnot();
        val.Position = Vector3.zero;
        TestSpline.Spline.SetKnot(0, val);
    }

    // Update is called once per frame
    void Update()
    {
        BezierKnot val = new BezierKnot();
        val.Position = this.transform.InverseTransformPoint(TestTarget.transform.position);
        val.Rotation = Quaternion.identity;//Quaternion.Euler(300, 300, 300);
        val.TangentIn = 2;
        val.TangentOut = 2;
        TestSpline.Spline.SetKnot(1, val);
    }

    private Vector3 ConvertTargetCoordToSplineSpace(Vector3 target)
    {
        return target - this.transform.position;
    }
}
