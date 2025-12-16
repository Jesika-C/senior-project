using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour {

    public TMP_Dropdown dropdown;
    public GameObject pauseMenuUI;

    public GameObject settingsMenuUI;

    [SerializeField] Slider musicSlider;

    int SelectedResolution;

    void Start() 
    {
        //if (!PlayerPrefs.HasKey("musicVolume")) {
        //    PlayerPrefs.SetFloat("musicVolume", 1);
        //    Load();
        //}
        //else {
        //    Load();
        //}
    }

    // Update is called once per frame
    void OnEnable()
    {
        Time.timeScale = 0f;

    }

    public void LoadPauseMenu() {
        settingsMenuUI.SetActive(false);
        pauseMenuUI.SetActive(true);

    }

    public void toggleFullscreen() 
    {
        Screen.fullScreen = !Screen.fullScreen;
        Debug.Log("toggled fullscreen");
    }

    public void ChangeResolution() {
        SelectedResolution = dropdown.value;
        //Screen.SetResolution(SelectedResolution.width, SelectedResolution.height, );
    }

    public void ChangeVolume() {
        AudioListener.volume = musicSlider.value;
        Save();
    }

    //private void Load() {
    //    musicSlider.value = PlayerPrefs.GetFloat("musicVolume");
    //}

    private void Save() {
        PlayerPrefs.SetFloat("musicVolume", musicSlider.value);
    }

}
