using UnityEngine;

public enum SettingTab : byte
{
    Display,
    Audio,
    Control,
}

public class SettingMenu : MonoBehaviour
{
    public MenuHandler menuHandler;

    public GameObject displayTab;
    public GameObject audioTab;
    public GameObject controlTab;

    private SettingTab currentTab = SettingTab.Display;
    private GameObject currentTabObject;

    void Start()
    {
        ChangeTab(currentTab);
    }

    public void OnDisplayClick()
    {
        ChangeTab(SettingTab.Display);
    }

    public void OnAudioClick()
    {
        ChangeTab(SettingTab.Audio);
    }

    public void OnControlClick()
    {
        ChangeTab(SettingTab.Control);
    }

    public void OnApply()
    {
        
    }

    public void OnBack()
    {
        if (menuHandler == null)
            return;

        menuHandler.ChangeMenu(MenuType.MainMenu);
    }

    private void ChangeTab(SettingTab tab)
    {
        GameObject tabObject = GetTabObject(tab);

        if (currentTabObject != null)
            currentTabObject.SetActive(false);

        if (tabObject != null)
            tabObject.SetActive(true);

        currentTab = tab;
        currentTabObject = tabObject;
    }

    private GameObject GetTabObject(SettingTab tab)
    {
        switch (tab)
        {
            case SettingTab.Display:
                return displayTab;
            case SettingTab.Audio:
                return audioTab;
            case SettingTab.Control:
                return controlTab;
        }
        return null;
    }
}
