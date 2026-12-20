using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{

    private PlayerControls playerControls;
    private Animator anim;

    private bool deliveryMode;
    void Start()
    {
        playerControls = FindAnyObjectByType<PlayerControls>();
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (deliveryMode)
        {
            if(playerControls.FollowMouse.ReadValue<Vector2>().x < 500)
            {
                anim.Play("Back", 0, 0);
            }
            else
            {
                anim.Play("Quarter", 0, 0);
            }
        }
    }

    public void EnterDeliveryMode()
    {
        playerControls = FindAnyObjectByType<PlayerControls>();
        deliveryMode = true;
    }

    public void ExitDeliveryMode()
    {
        deliveryMode = false;
        anim.Play("AlienIdle", 0, 0);
    }
}
