using UnityEngine;
using Unity;
using System.Collections;

public class Planet : MonoBehaviour
{
    [SerializeField, Tooltip("The speed at which the planet rotates")]
    private float planetSpeed = 5.0f;

    private Animator anim;

    [SerializeField]
    private Animator mainMenuAnim;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        this.transform.localEulerAngles = new Vector3(this.transform.localEulerAngles.x, this.transform.localEulerAngles.y, this.transform.localEulerAngles.z + (planetSpeed * Time.deltaTime));
    }

    public void DestroyAllRequests()
    {
        while (transform.childCount > 0)
        {
            DestroyImmediate(transform.GetChild(0).gameObject);
        }
    }

    public void PlayAgainTransition()
    {
        StartCoroutine(DoCyclePlanet());
    }

    public void MainMenuStartTransition()
    {
        StartCoroutine(DoFirstPlanet());
    }

    public void MainMenuReturnTransition()
    {
        StartCoroutine(DoLastPlanetBeforeMain());
    }

    private IEnumerator DoCyclePlanet()
    {
        anim.Play("Leave", 0, 0);
        yield return new WaitForSeconds(2f);
        anim.Play("Appear", 0, 0);
    }

    private IEnumerator DoFirstPlanet()
    {
        yield return new WaitForSeconds(2f);
        anim.Play("Appear", 0, 0);
    }

    private IEnumerator DoLastPlanetBeforeMain()
    {
        anim.Play("Leave", 0, 0);
        yield return new WaitForSeconds(2f);
        mainMenuAnim.Play("Appear", 0, 0);
    }
}
