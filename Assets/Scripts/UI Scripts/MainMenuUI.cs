using UnityEngine;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField, Tooltip("Always-on manager to give commands to about hiding or showing our crucial pieces")]
    private ResetManager resetManager;

    [Header("Setting Elements")]
    [SerializeField, Tooltip("Starry BG")]
    private StarScrollTexture starScroll;
    [SerializeField, Tooltip("Planet")]
    private Planet planet;

    [Header("Menu Tabs")]
    [SerializeField, Tooltip("Main menu tab")]
    private GameObject mainTab;
    [SerializeField, Tooltip("Credits menu tab")]
    private GameObject creditsTab;

    Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlayButton()
    {
        resetManager.ResetAllUtilities();

        // Do the motion transition
        starScroll.PlayAgainTransition();
        planet.DestroyAllRequests();
        planet.MainMenuStartTransition();

        resetManager.EnableAllUtilities(3f);

        anim.Play("Leave", 0, 0);
    }

    public void CreditsButton()
    {
        mainTab.SetActive(false);
        creditsTab.SetActive(true);
    }

    public void CreditsBackButton()
    {
        mainTab.SetActive(true);
        creditsTab.SetActive(false);
    }
}
