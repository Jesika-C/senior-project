//using Mono.Cecil.Cil;
using UnityEngine;
using UnityEngine.UIElements;

public class MainSettings : MonoBehaviour
{
    public UIDocument document;

    public GameObject settingsMenuUI;

    private void OnEnable() {
        document = FindAnyObjectByType<UIDocument>();
    }

    public void LoadMainMenu() {
        settingsMenuUI.SetActive(false);
        document.rootVisualElement.style.display = DisplayStyle.Flex;
    }
}
