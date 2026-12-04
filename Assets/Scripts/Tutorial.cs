using TMPro;
using UnityEngine;

public class Tutorial : MonoBehaviour
{
    private bool WPressed;
    private bool APressed;
    private bool DPressed;
    private bool SPressed;
    private bool clickPressed;
    private bool shiftPressed;

    [SerializeField] private TextMeshProUGUI wasdText;
    [SerializeField] private TextMeshProUGUI shiftText;
    [SerializeField] private TextMeshProUGUI clickText;
    [SerializeField] private Transform door1;
    [SerializeField] private Transform door2;
    [SerializeField] private RoomManager roomManager;
    private Tutorial tutorial;

    public void OnWPressed()
    {
        WPressed = true;
    }
    public void OnAPressed()
    {
        APressed = true;
    }
    public void OnDPressed()
    {
        DPressed = true;
    }
    public void OnSPressed()
    {
        SPressed = true;
    }
    public void OnClickPressed()
    {
        clickPressed = true;
    }
    public void OnShiftPressed()
    {
        shiftPressed = true;
    }

    private void Start()
    {
        tutorial = this;
    }
    private void Update()
    {
        if(WPressed && SPressed && APressed && DPressed)
        {
            wasdText.color = Color.green;
        }

        if (shiftPressed)
        {
            shiftText.color = Color.green;
        }

        if (clickPressed)
        {
            clickText.color = Color.green;
        }

        if (WPressed && SPressed && APressed && DPressed && clickPressed && shiftPressed)
        {
            wasdText.gameObject.SetActive(false);
            shiftText.gameObject.SetActive(false);
            clickText.gameObject.SetActive(false);
            roomManager.UpdateObjective("Go towards next room");
            OpenDoors();
            tutorial.enabled = false;
        }
    }
    private void OpenDoors()
    {
        door1.rotation = Quaternion.RotateTowards(door1.rotation, Quaternion.Euler(0, 180, 0), 360f);
        door2.rotation = Quaternion.RotateTowards(door1.rotation, Quaternion.Euler(0, 360, 0), 360f);
    }
}
