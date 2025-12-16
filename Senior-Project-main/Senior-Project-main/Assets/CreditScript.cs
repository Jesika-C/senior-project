using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class CreditScript : MonoBehaviour
{
    public float scrollSpeed = 40f; // speed for scrolling credits

    private RectTransform rectTransform;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rectTransform = GetComponent<RectTransform>(); // 
        StartCoroutine(SceneReloadTimer());
    }

    // Update is called once per frame
    void Update()
    {
        // moves text upward
        rectTransform.anchoredPosition += new Vector2(0, scrollSpeed * Time.deltaTime);
    }

    IEnumerator SceneReloadTimer()
    {
        yield return new WaitForSecondsRealtime(55f);
        SceneManager.LoadScene("MainMenu");
    }
}
