using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum MenuType : byte
{
    MainMenu,
    SettingMenu,
    InGame,
}

public class MenuHandler : MonoBehaviour
{
    public MenuType currentMenu = MenuType.MainMenu;
    public string menuScene;
    public string ingameScene;
    public GameObject mainMenu;
    public GameObject settingMenu;
    
    private GameObject currentMenuObject;

    void Start()
    {
        currentMenuObject = null;

        ChangeMenu(currentMenu);
    }

    public void ChangeMenu(MenuType menu)
    {
        GameObject menuObject = GetMenuObject(menu);
        string menuScene = GetMenuScene(menu);

        if (currentMenuObject != null)
            currentMenuObject.SetActive(false);

        if (menuObject != null)
            menuObject.SetActive(true);

        if (!string.IsNullOrEmpty(menuScene) && menuScene != SceneManager.GetActiveScene().name)
            SceneManager.LoadScene(menuScene);

        currentMenuObject = menuObject;
        currentMenu = menu;
    }

    private GameObject GetMenuObject(MenuType menu)
    {
        switch (menu)
        {
            case MenuType.MainMenu:
                return mainMenu;
            case MenuType.SettingMenu:
                return settingMenu;
        }
        return null;
    }

    private string GetMenuScene(MenuType menu)
    {
        switch (menu)
        {
            case MenuType.MainMenu:
                return menuScene;
            case MenuType.SettingMenu:
                return menuScene;
            case MenuType.InGame:
                return ingameScene;
        }
        return null;
    }
}
