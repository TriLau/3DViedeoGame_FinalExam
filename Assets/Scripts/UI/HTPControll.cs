using UnityEngine;
using UnityEngine.UI;

public class HTPControll : MonoBehaviour
{
    public Button backButton;
    public Button nextButton;
    public Button previousButton;

    public GameObject[] tutorials;

    private int currentIndex = 0;

    void Start()
    {
        backButton.onClick.AddListener(OnBackButtonClicked);
        nextButton.onClick.AddListener(OnNextButtonClicked);
        previousButton.onClick.AddListener(OnPreviousButtonClicked);

        for (int i = 0; i < tutorials.Length; i++)
        {
            tutorials[i].SetActive(false);
        }

        if (tutorials.Length > 0)
        {
            tutorials[0].SetActive(true);
        }
    }

    void OnBackButtonClicked()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }

    void OnNextButtonClicked()
    {
        if (tutorials.Length == 0) return;

        tutorials[currentIndex].SetActive(false);

        currentIndex = (currentIndex + 1) % tutorials.Length;

        tutorials[currentIndex].SetActive(true);
    }

    void OnPreviousButtonClicked()
    {
        if (tutorials.Length == 0) return;

        tutorials[currentIndex].SetActive(false);

        currentIndex = (currentIndex - 1 + tutorials.Length) % tutorials.Length;

        tutorials[currentIndex].SetActive(true);
    }
}
