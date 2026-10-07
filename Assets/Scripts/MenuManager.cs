using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public MenuItem initialMenu;
    public MenuItem[] allMenuItems;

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
}
