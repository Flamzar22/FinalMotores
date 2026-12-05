using UnityEngine;

public class Hearth : MonoBehaviour
{
    [SerializeField] private float healAmount;
    [SerializeField] private AudioClip grabSound;

    private void OnTriggerEnter(Collider other)
    {
        
        if (other.gameObject.CompareTag("Player"))
        {
            other.GetComponent<Player>().Heal(healAmount);
            AudioSource.PlayClipAtPoint(grabSound, transform.position, 0.5f);
            Destroy(gameObject);
        }
    }
}
