using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class levelselect : MonoBehaviour
{
    private UIDocument document;

    private Button button1;
    private Button infiltrateButton;
    private VisualElement dataScreen;
    private VisualElement levelScreen;
    private VisualElement level1;
    private VisualElement level1Locked;

    private IntegerField eliminationField;
    private FloatField timeGivenField;
    private FloatField bestTimeField;

    

    private void Start() {
        document = GetComponent<UIDocument>();

        eliminationField = document.rootVisualElement.Q("EliminationField") as IntegerField;
        timeGivenField = document.rootVisualElement.Q("TimeGivenField") as FloatField;
        bestTimeField = document.rootVisualElement.Q("BestTimeField") as FloatField;

        eliminationField.SetEnabled(false);
        timeGivenField.SetEnabled(false);
        bestTimeField.SetEnabled(false);


        eliminationField.value = GameManager.score;
        Debug.Log(GameManager.score);

        timeGivenField.value = GameManager.startTime;
        Debug.Log(GameManager.startTime);
       
        bestTimeField.value = GameManager.timeElapsed;
        Debug.Log(GameManager.timeElapsed);
        
    }

    // Update is called once per frame
    void Update() {
        if (Input.GetKeyDown(KeyCode.Escape)) {
            SceneManager.LoadScene("MainMenu");
        }

    }


    public void changeScene() {
        SceneManager.LoadScene("LevelZero");

    }

    private void OnEnable() {
        document = GetComponent<UIDocument>();

        button1 = document.rootVisualElement.Q("Button1") as Button;
        button1.RegisterCallback<ClickEvent>(OnClickEvent);
        dataScreen = document.rootVisualElement.Q("DataScreen");
        dataScreen.SetEnabled(false);
        dataScreen.style.opacity = 0;
        levelScreen = document.rootVisualElement.Q("LevelScreen");
        infiltrateButton = document.rootVisualElement.Q("InfiltrateButton") as Button;
        infiltrateButton.RegisterCallback<ClickEvent>(OnInfiltrateEvent);
        level1 = document.rootVisualElement.Q("Level1");
        level1.SetEnabled(false);
        level1.style.opacity = 0;
        level1Locked = document.rootVisualElement.Q("Level1Locked");

        if (GameManager.win) {
            level1.SetEnabled(true);
            level1.style.opacity = 100;
            level1Locked.SetEnabled(false);
            level1Locked.style.opacity = 0;

        }




    }

    private void OnDisable() {
        button1.UnregisterCallback<ClickEvent>(OnClickEvent);
        infiltrateButton.UnregisterCallback<ClickEvent>(OnInfiltrateEvent);
        dataScreen.SetEnabled(false);
        levelScreen.SetEnabled(true);
        levelScreen.style.opacity = 100;
    }


    private void OnClickEvent(ClickEvent evt) {
        Debug.Log("level selected");
        //changeScene();
        levelScreen.SetEnabled(false);
        levelScreen.style.opacity = 0;
        dataScreen.SetEnabled(true);
        dataScreen.style.opacity = 100;

        if (PlayerPrefs.HasKey("LevelZeroTime"))
        {
            bestTimeField.value = PlayerPrefs.GetFloat("LevelZeroTime");
            eliminationField.value = PlayerPrefs.GetInt("LevelZeroScore");
            timeGivenField.value = PlayerPrefs.GetFloat("LevelZeroLimit");
        }

    }

    private void OnInfiltrateEvent(ClickEvent evt) {
        Debug.Log("Enter level...");
        changeScene();
    }


}
