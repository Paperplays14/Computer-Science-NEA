using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public MenuItem[] allMenuItems;
    public void OpenMenu(MenuItem _menuToOpen)
    {
        foreach(MenuItem item in allMenuItems)
        {
            item.gameObject.SetActive(false);
        }

        _menuToOpen.gameObject.SetActive(true);
    }
}
