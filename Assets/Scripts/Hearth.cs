using UnityEngine;

public class Hearth : MonoBehaviour
{
    [SerializeField] private float healAmount;
    private void OnTriggerEnter(Collider other)
    {
        
        if (other.gameObject.CompareTag("Player"))
        {
            other.GetComponent<Player>().Heal(healAmount);
            Destroy(gameObject);
        }
    }
}
