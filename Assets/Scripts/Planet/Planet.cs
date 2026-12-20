using UnityEngine;
using Unity;
using System.Collections;
using System.Collections.Generic;

public class Planet : MonoBehaviour
{
    [SerializeField, Tooltip("The speed at which the planet rotates")]
    private float planetSpeed = 5.0f;
    [SerializeField, Tooltip("Materials to randomize planet with")]
    private List<Material> matList;

    private Animator anim;
    private AudioSource audioSource;

    [SerializeField, Tooltip("Gleepglorp Anim")]
    private Animator animGGC;
    [SerializeField]
    private Animator mainMenuAnim;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        this.transform.localEulerAngles = new Vector3(this.transform.localEulerAngles.x, this.transform.localEulerAngles.y, this.transform.localEulerAngles.z + (planetSpeed * Time.deltaTime));
    }

    public void DestroyAllRequests()
    {
        while (transform.childCount > 1)
        {
            DestroyImmediate(transform.GetChild(1).gameObject);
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
        animGGC.Play("Transition", 0, 0);
        audioSource.Play();
        yield return new WaitForSeconds(2f);
        GetComponent<MeshRenderer>().material = matList[UnityEngine.Random.Range(0, matList.Count)];
        anim.Play("Appear", 0, 0);
    }

    private IEnumerator DoFirstPlanet()
    {
        animGGC.Play("Transition", 0, 0);
        audioSource.Play();
        yield return new WaitForSeconds(2f);
        GetComponent<MeshRenderer>().material = matList[UnityEngine.Random.Range(0, matList.Count)];
        anim.Play("Appear", 0, 0);
    }

    private IEnumerator DoLastPlanetBeforeMain()
    {
        anim.Play("Leave", 0, 0);
        audioSource.Play();
        animGGC.Play("Transition", 0, 0);
        yield return new WaitForSeconds(2f);
        mainMenuAnim.Play("Appear", 0, 0);
    }
}
