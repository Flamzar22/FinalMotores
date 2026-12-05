using StarterAssets;
using UnityEngine;

public class Step : MonoBehaviour
{
    private ThirdPersonController ThirdPersonController;
    void Start()
    {
        ThirdPersonController = GetComponentInParent<ThirdPersonController>();
    }
    private void OnStep(AnimationEvent animationEvent)
    {
        ThirdPersonController.OnFootstep(animationEvent);
    }
}
