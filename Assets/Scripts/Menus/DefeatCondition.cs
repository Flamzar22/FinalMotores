using UnityEngine;

public class DefeatCondition : MonoBehaviour
{
    private Player player;
    [SerializeField] private GameObject defeatPanel;
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
        defeatPanel.SetActive(false);
    }
    void Update()
    {
        if(player.health <= 0)
        {
            Time.timeScale = 0f;            
            defeatPanel.SetActive(true);
        }
    }
}
