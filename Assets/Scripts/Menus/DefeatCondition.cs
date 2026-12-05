using UnityEngine;

public class DefeatCondition : MonoBehaviour
{
    private Player player;
    [SerializeField] private GameObject defeatPanel;
    [SerializeField] private AudioSource audioSource;
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
        defeatPanel.SetActive(false);
    }
    void Update()
    {
        if(player.health <= 0)
        {
            audioSource.Stop();
            Time.timeScale = 0f;            
            defeatPanel.SetActive(true);
        }
    }
}
