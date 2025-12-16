using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class ChangeScene : MonoBehaviour
{

    private UIDocument document;
    public GameObject settingsMenuUI;

    private Button buttonEnter;
    private Button buttonSettings;
    private Button buttonExit;
    private Button buttonCredits;

    private InputActionReference UISubmitAction, UICancelAction;
    private string firstButtonMain = "ButtonEnter";
    private Button firstButtonSettings;

    private void OnEnable()
    {
        document = GetComponent<UIDocument>();

        buttonEnter = document.rootVisualElement.Q<Button>("ButtonEnter");
        if (buttonEnter != null)
        {
            buttonEnter.clicked += OnEnterButtonClicked;
        }

        buttonSettings = document.rootVisualElement.Q<Button>("ButtonSettings");
        if (buttonSettings != null)
        {
            buttonSettings.clicked += OnSettingsClicked;
        }

        buttonCredits = document.rootVisualElement.Q<Button>("ButtonCredits");
        if (buttonCredits != null) {
            buttonCredits.clicked += OnCreditsClicked;
        }

        buttonExit = document.rootVisualElement.Q<Button>("ButtonExit");
        if (buttonExit != null) {
            buttonExit.clicked += OnExitClicked;
        }


        if (UISubmitAction != null)
        {
            UISubmitAction.action.performed += OnSubmitPerformed;
            UISubmitAction.action.Enable();
        }

        if (UICancelAction != null)
        {
            UICancelAction.action.performed += OnCancelPerformed;
            UICancelAction.action.Enable();
        }

        var first = document.rootVisualElement.Q<VisualElement>(firstButtonMain);
        if (first != null)
        {
            first.Focus();
        }

        
    }

    private void OnDisable()
    {
        if (buttonEnter != null)
        {
            buttonEnter.clicked -= OnEnterButtonClicked;
        }
        if (buttonSettings != null)
        {
            buttonSettings.clicked -= OnSettingsClicked;
        }
        if (buttonCredits != null) 
        {
            buttonCredits.clicked -= OnCreditsClicked;
        }

        if (buttonExit != null) {
            buttonExit.clicked -= OnExitClicked;
        }

        if (UISubmitAction != null)
        {
            UISubmitAction.action.performed -= OnSubmitPerformed;
            UISubmitAction.action.Disable();
        }

        if (UICancelAction != null)
        {
            UICancelAction.action.performed -= OnCancelPerformed;
            UICancelAction.action.Disable();
        }
    }

    private void OnEnterButtonClicked()
    {
        changeScene();
    }

    private void OnSettingsClicked()
    {
        OpenSettings();
    }

    private void OnCreditsClicked()
    {
        ToCredits();
    }

    private void OnExitClicked() {
        closeGame();
    }

    private void OnSubmitPerformed(InputAction.CallbackContext context)
    {
        if (settingsMenuUI.activeSelf)
        {
            Debug.Log("settings");
        }
        else
        {
            changeScene();
        }
    }

    private void OnCancelPerformed(InputAction.CallbackContext context)
    {
        if (settingsMenuUI.activeSelf)
        {
            settingsMenuUI.SetActive(false);
            document.rootVisualElement.style.display = DisplayStyle.Flex;
        }        
    }

    private void OpenSettings()
    {
        settingsMenuUI.SetActive(true);
        document.rootVisualElement.style.display = DisplayStyle.None;
    }
    public void changeScene() 
    {
        SceneManager.LoadScene("LevelSelect");

    }

    public void ToCredits() 
    {
        SceneManager.LoadScene("Credits");
    }

    public void closeGame() {
        Application.Quit();
        Debug.Log("Closing game...");
    }




    /*
        private void OnEnable() 
        {
            document = GetComponent<UIDocument>();

            buttonEnter = document.rootVisualElement.Q("ButtonEnter") as Button;
            buttonEnter.RegisterCallback<ClickEvent>(OnClickEvent);
            buttonSettings = document.rootVisualElement.Q("ButtonSettings") as Button;
            buttonSettings.RegisterCallback<ClickEvent>(OnSettingsClick);
            buttonExit = document.rootVisualElement.Q("ButtonExit") as Button;
            buttonExit.RegisterCallback<ClickEvent>(OnExitEvent);
            buttonCredits = document.rootVisualElement.Q("ButtonCredits") as Button;
            buttonCredits.RegisterCallback<ClickEvent>(OnCreditsEvent);

            //if (document.rootVisualElement.style.display == DisplayStyle.None)
              //  document.rootVisualElement.style.display = DisplayStyle.Flex;
        }

        private void OnDisable() 
        {
            buttonEnter.UnregisterCallback<ClickEvent>(OnClickEvent);
        }


        private void OnClickEvent(ClickEvent evt) 
        {
            Debug.Log("Enter button pressed");
            changeScene();
        }

        private void OnSettingsClick(ClickEvent evt) {
            settingsMenuUI.SetActive(true);
            document.rootVisualElement.style.display = DisplayStyle.None;
        }

        public void OnExitEvent(ClickEvent evt) {
            Debug.Log("Quiting Game...");
            Application.Quit();
        }

        private void OnCreditsEvent(ClickEvent evt) {

        } */

}
