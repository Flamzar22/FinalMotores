using UnityEngine;

public class BossSounds : MonoBehaviour
{
    private AudioSource audioSource;
    [SerializeField] private AudioClip roarClip;
    private void Start()
    {
        audioSource = GetComponentInParent<AudioSource>();
    }
    private void Roar(AnimationEvent animationEvent)
    {
        audioSource.PlayOneShot(roarClip);
    }
}
