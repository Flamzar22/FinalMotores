using UnityEngine;

public class SpawnEnemys : MonoBehaviour
{
    [SerializeField]private GameObject[] roomEnemys;
    [SerializeField] private Transform[] doors;


    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            SpawnRoomEnemys();
            CloseDoors();
            Destroy(gameObject);
        }
    }
    private void SpawnRoomEnemys()
    {
        foreach (GameObject enemy in roomEnemys)
        {
            enemy.SetActive(true);
        }
    }
    private void CloseDoors()
    {
        foreach(Transform door in doors)
        {
            door.rotation = Quaternion.RotateTowards(door.rotation, Quaternion.Euler(0,270,0), 360f);
        }
    }
}
