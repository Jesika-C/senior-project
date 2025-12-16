using UnityEngine;

public class MainMenu : MonoBehaviour
{
    public GameObject mainMenuUI;

    public GameObject settingsMenuUI;

    // Update is called once per frame
    void Update()
    {
        
    }

    public void LoadSettingsMenu() {
        settingsMenuUI.SetActive(true);
        mainMenuUI.SetActive(false);
     
    }
}
