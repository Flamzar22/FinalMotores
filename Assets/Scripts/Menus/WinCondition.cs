using System.Collections;
using UnityEngine;

public class WinCondition : MonoBehaviour
{
    [SerializeField] private GameObject winPanel;
    void Start()
    {
        winPanel.SetActive(false);
    }
    public IEnumerator Win()
    {
        yield return new WaitForSeconds(3f);
        Time.timeScale = 0f;
        winPanel.SetActive(true);
    }
}
