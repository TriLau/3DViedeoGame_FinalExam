using UnityEngine;
using UnityEngine.UI;

public class MainMenuControll : MonoBehaviour
{
    public Button startGame;
    public Button exitGame;
    public Button howToPlay;

    private void Start()
    {
        startGame.onClick.AddListener(StartGame);
        exitGame.onClick.AddListener(ExitGame);
        howToPlay.onClick.AddListener(HowToPlay);
    }

    private void StartGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("GameScene");
    }

    private void ExitGame()
    {
        Application.Quit();
    }

    private void HowToPlay()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("HowToPlayScene");
    }
}
