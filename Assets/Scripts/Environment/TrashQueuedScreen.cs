using UnityEngine;

public class ToggleMaterial : MonoBehaviour, InteractableInterface
{
    [SerializeField]
    private Material matOne;
    [SerializeField]
    private Material matTwo;
    [SerializeField]
    private Animator anim;

    public void Interact()
    {
        if(anim.GetBool("toggling") == false){return;}
        gameObject.TryGetComponent<Renderer>(out Renderer objRenderer);
        objRenderer.sharedMaterial = matTwo;
        anim.SetBool("toggling", false);
    }

    public void ToggleMat()
    {
        if (gameObject.TryGetComponent<Renderer>(out Renderer objRenderer))
        {
            if (objRenderer.sharedMaterial == matOne)
            {
                objRenderer.sharedMaterial = matTwo;
            }
            else if (objRenderer.sharedMaterial == matTwo)
            {
                objRenderer.sharedMaterial = matOne;
            }
            else
            {
                Debug.Log("Current material doesn't match matOne or matTwo, check material fields");
            }
        }
    }

    public void SetGlow(bool state)
    {
        
    }

    public string GetTutorialText()
    {
        Debug.Log("TrashQueued screen doesn't have a tutorial text");
        return null;
    }
}
