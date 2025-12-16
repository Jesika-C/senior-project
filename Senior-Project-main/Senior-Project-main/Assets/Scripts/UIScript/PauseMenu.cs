using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


public class PauseMenu : MonoBehaviour
{
    public static bool GameIsPaused = false;

    public GameObject pauseMenuUI;

    public GameObject settingsMenuUI;

    public InputActionReference pauseAction;
    private PlayerInput pm;
    //public GameObject pauseFirstSelected, settingsFirstSelected;

    void Awake()
    {
        pm = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerInput>();
    }

  

    private void OnEnable()
    {
        pauseAction.action.performed += OnPause;
        pauseAction.action.Enable();
        pm.actions.Enable();
    }

    private void OnDisable()
    {
        pauseAction.action.performed -= OnPause;
        pauseAction.action.Disable();
        pm.actions.Disable();
    }



    /*
        // Update is called once per frame
        void Update() {
            if (Input.GetKeyDown(KeyCode.Escape)) {
                if (GameIsPaused) {
                    Resume(); // resumes game if it is paused when escape is pressed
                }
                else {
                    Pause(); // pauses game on escape if that is not the case
                }
            }

        }
    */

    private void OnPause(InputAction.CallbackContext context) {
        if (GameIsPaused) {
            Resume();
        }
        else {
            Pause();
        }
    }

    public void Restart() {
        Time.timeScale = 1.0f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Debug.Log("Restart game...");
    }

    public void Resume() {
        pauseMenuUI.SetActive(false); // Disables game object
        settingsMenuUI.SetActive(false);
        Time.timeScale = 1f; // Time goes back to normal
        GameIsPaused = false; // Tells update that the game is not paused
        Debug.Log("resume");

        EventSystem.current.SetSelectedGameObject(null);
    }

    public void Pause() {
        pauseMenuUI.SetActive(true); // Enables game object
        settingsMenuUI.SetActive(false);
        Time.timeScale = 0f; // freezes game
        GameIsPaused = true; // Tells update that the game is paused
        Debug.Log("Pause");

        //EventSystem.current.SetSelectedGameObject(pauseFirstSelected);
    }

    public void LoadSettings() {
        settingsMenuUI.SetActive(true);
        pauseMenuUI.SetActive(false);

        //EventSystem.current.SetSelectedGameObject(settingsFirstSelected);
        Debug.Log("Load settings...");
    }

    public void LoadLevelSelect() {
        SceneManager.LoadScene("LevelSelect");
        Time.timeScale = 1f;
        GameIsPaused = false;
    }

    public void QuitGame() {
        Debug.Log("Quiting Game...");
        Application.Quit();
    }
}
