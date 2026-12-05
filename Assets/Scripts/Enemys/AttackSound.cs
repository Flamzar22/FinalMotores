using UnityEngine;

public class AttackSound : MonoBehaviour
{
    private AudioSource audioSource;
    [SerializeField] private AudioClip attackClip;

    private void Start()
    {
        audioSource = GetComponentInParent<AudioSource>();
    }
    private void Attack(AnimationEvent animationEvent)
    {
        audioSource.PlayOneShot(attackClip);
    }
}
