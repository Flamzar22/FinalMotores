using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;
    public TextMeshProUGUI scoreText;
    private Player player;
    private void Awake()
    {
        instance = this;
    }
    public void UpdateScoreUI()
    {
        scoreText.text = $"X {player.earnedCoins}";
    }
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
    }
}
