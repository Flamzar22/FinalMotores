using UnityEngine;

public class Coin : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            other.GetComponent<Player>().earnedCoins += 1;
            ScoreManager.instance.UpdateScoreUI();
            Destroy(gameObject);
        }
    }

}
