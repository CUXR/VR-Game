using UnityEngine;

public class HidingBox : MonoBehaviour, InteractableInterface
{
    public Animator anim;
    public string tutorialText = "Press E to open";

    public void Interact()
    {
        anim.SetTrigger("OpenDoor");
    }

    public void SetGlow(bool state)
    {
        // 暂时不需要效果
    }

    public string GetTutorialText()
    {
        return tutorialText;
    }
}