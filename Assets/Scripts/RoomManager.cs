using TMPro;
using UnityEngine;

public class RoomManager : MonoBehaviour
{
    public float enemysLeft;
    public bool roomStarted;
    [SerializeField] private Transform door1;
    [SerializeField] private Transform door2;
    [SerializeField] private TextMeshProUGUI objectiveText;
    private RoomManager roomManager;
    void Start()
    {
        roomManager = this;
    }
    void Update()
    {
        if(enemysLeft <= 0 && roomStarted)
        {
            OpenDoors();
            UpdateObjective("Go towards next room");
            roomManager.enabled = false;
        }
    }
    private void OpenDoors()
    {     
        door1.rotation = Quaternion.RotateTowards(door1.rotation, Quaternion.Euler(0, 180, 0), 360f);
        door2.rotation = Quaternion.RotateTowards(door1.rotation, Quaternion.Euler(0, 360, 0), 360f);
    }
    public void UpdateObjective(string objective)
    {
        objectiveText.text = objective;
    }
}
