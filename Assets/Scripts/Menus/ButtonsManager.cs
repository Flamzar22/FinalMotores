using StarterAssets;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class ButtonsManager : MonoBehaviour
{
    [SerializeField]private GameObject optionsMenu;
    [SerializeField]private GameObject retryMenu;
    [SerializeField] private GameObject pauseMenu;

    private StarterAssetsInputs inputs;

    private void Start()
    {
        if (pauseMenu == null || optionsMenu == null) { return; }
        inputs = GameObject.FindGameObjectWithTag("Player").GetComponent<StarterAssetsInputs>();
    }
    private void Update()
    {
        if (pauseMenu == null || optionsMenu == null) { return; }
        if(inputs.pause && (pauseMenu.activeSelf || optionsMenu.activeSelf))
        {
            inputs.pause = false;
            pauseMenu.SetActive(false);
            optionsMenu.SetActive(false);
            Time.timeScale = 1f;
        }
        else if (inputs.pause)
        {
            inputs.pause = false;
            Time.timeScale = 0f;
            pauseMenu.SetActive(true);
        }
    }

    public void StartButton()
    {
        SceneManager.LoadScene("SampleScene");
    }
    public void ExitButton()
    {
        Application.Quit();
    }
    public void RetryButton()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void OptionsButton()
    {
        optionsMenu.SetActive(true);
        retryMenu.SetActive(false);
    }
    public void BackButton()
    {
        optionsMenu.SetActive(false);
        pauseMenu.SetActive(true);
    }
    public void ContinueButton()
    {
        pauseMenu.SetActive(false);
        Time.timeScale = 1.0f;
    }
    public void MenuButton()
    {
        SceneManager.LoadScene("Menu");
    }
}
