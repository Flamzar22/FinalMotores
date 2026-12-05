using System.Runtime.CompilerServices;
using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] private AudioClip grabSound;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            other.GetComponent<Player>().earnedCoins += 1;
            ScoreManager.instance.UpdateScoreUI();
            AudioSource.PlayClipAtPoint(grabSound, transform.position, 0.5f);
            Destroy(gameObject);
        }
    }

}
