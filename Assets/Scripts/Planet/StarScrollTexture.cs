using UnityEngine;

public class StarScrollTexture : MonoBehaviour
{
    private Renderer quadRenderer;
    private Animator anim;

    [SerializeField, Tooltip("Speed of star scrolling")]
    float scrollSpeed = -0.1f;

    void Start()
    {
        quadRenderer = this.GetComponent<Renderer>();
        anim = this.GetComponent<Animator>();   
    }

    void Update()
    {
        Vector2 textureOffset = new Vector2(quadRenderer.material.mainTextureOffset.x + Time.deltaTime * scrollSpeed, 0);
        quadRenderer.material.mainTextureOffset = textureOffset;
    }

    public void PlayAgainTransition()
    {
        anim.Play("PlayAgain", 0, 0);
    }
}
