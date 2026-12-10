using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public MenuItem initialMenu;
    public MenuItem[] allMenuItems;

    public string gameSceneName;
    public void Awake()
    {
        OpenMenu(initialMenu);
    }

    public void OpenMenu(MenuItem _menuToOpen)
    {
        foreach(MenuItem item in allMenuItems)
        {
            item.gameObject.SetActive(false);
        }

        _menuToOpen.gameObject.SetActive(true);
    }

    public void LoadGameScene()
    {
        SceneManager.LoadScene(gameSceneName);
    }
    public void QuitGame()
    {
        Application.Quit();
    }
}
