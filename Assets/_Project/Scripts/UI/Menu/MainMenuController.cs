using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private string _gameSceneName = "Game";
    [SerializeField] private GameObject _mainMenuPanel;
    [SerializeField] private GameObject _authorsPanel;
    [SerializeField] private GameObject _loading;

    private void Awake()
    {
        ShowMainMenu();
    }

    private void Start()
    {
        _loading.SetActive(false);
    }

    public void Play()
    {
        ShowLoading();
        //SceneManager.LoadScene(_gameSceneName);
    }

    public void ShowAuthors()
    {
        _mainMenuPanel.SetActive(false);
        _authorsPanel.SetActive(true);
    }

    public void HideAuthors()
    {
        ShowMainMenu();
    }

    public void Exit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void ShowMainMenu()
    {
        _mainMenuPanel.SetActive(true);
        _authorsPanel.SetActive(false);
    }

    private void ShowLoading()
    {
        _mainMenuPanel.SetActive(false);
        _loading.SetActive(true);
    }
}