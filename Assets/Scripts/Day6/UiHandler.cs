using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.Video;

public class UiHandler : MonoBehaviour
{
    public Button btn1, btn2, btn3;
    public Toggle toggle;
    public RawImage videoRenderer;
    public VideoPlayer videoPlayer;
    public GameObject inventory;

    void Start()
    {
        toggle.onValueChanged.AddListener(OnToggle);
        videoRenderer.gameObject.SetActive(false);
    }

    public void OnDontClickMe_1()
    {
        btn1.gameObject.SetActive(false);
        CheckButtons();
    }

    public void OnDontClickMe_2()
    {
        btn2.gameObject.SetActive(false);
        CheckButtons();
    }

    public void OnDontClickMe_3()
    {
        btn3.gameObject.SetActive(false);
        CheckButtons();
    }

    private void CheckButtons()
    {
        if (!btn1.gameObject.activeInHierarchy && !btn2.gameObject.activeInHierarchy && !btn3.gameObject.activeInHierarchy)
        {
            toggle.gameObject.SetActive(true);
        }
    }

    public void OnToggle(bool value)
    {
        toggle.gameObject.SetActive(false);

        videoPlayer.Stop();
        videoPlayer.time = 0;
        
        videoRenderer.gameObject.SetActive(true);
        videoPlayer.Play();
    }

    public void OnInventoryToggle()
    {
        if (inventory == null)
            return;

        bool isActive = inventory.activeInHierarchy;
        inventory.SetActive(!isActive);
    }
}
