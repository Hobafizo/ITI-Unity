using UnityEngine;

public class MainMenu : MonoBehaviour
{
    public MenuHandler menuHandler;

    public void OnPlayClick()
    {
        if (menuHandler == null)
            return;

        menuHandler.ChangeMenu(MenuType.InGame);
    }

    public void OnSettingClick()
    {
        if (menuHandler == null)
            return;

        menuHandler.ChangeMenu(MenuType.SettingMenu);
    }

    public void OnExit()
    {
        Application.Quit();
    }
}
