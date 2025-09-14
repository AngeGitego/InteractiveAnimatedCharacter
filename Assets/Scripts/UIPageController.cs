using UnityEngine;

public class UIManager : MonoBehaviour
{
    public Animator pagesAnimator;           // Animator on UIPages
    public CanvasGroup homePageCanvas;
    public CanvasGroup settingsPageCanvas;
    public CanvasGroup aboutPageCanvas;

    private void Start()
    {
        SetPageActive(homePageCanvas, true);
        SetPageActive(settingsPageCanvas, false);
        SetPageActive(aboutPageCanvas, false);
    }

    private void SetPageActive(CanvasGroup page, bool active)
    {
        page.alpha = active ? 1 : 0;
        page.interactable = active;
        page.blocksRaycasts = active;
    }

    // ---------------- Page Navigation ---------------- //

    public void ShowSettingsPage()
    {
        pagesAnimator.SetTrigger("HomeFadeOut");
        pagesAnimator.SetTrigger("SettingsFadeIn");

        SetPageActive(settingsPageCanvas, true);
        SetPageActive(homePageCanvas, false);
    }

    public void ShowAboutPage()
    {
        pagesAnimator.SetTrigger("HomeFadeOut");
        pagesAnimator.SetTrigger("AboutFadeIn");

        SetPageActive(aboutPageCanvas, true);
        SetPageActive(homePageCanvas, false);
    }

    public void ShowHomePageFromSettings()
    {
        pagesAnimator.SetTrigger("SettingsFadeOut");
        pagesAnimator.SetTrigger("HomeFadeIn");

        SetPageActive(homePageCanvas, true);
        SetPageActive(settingsPageCanvas, false);
    }

    public void ShowHomePageFromAbout()
    {
        pagesAnimator.SetTrigger("AboutFadeOut");
        pagesAnimator.SetTrigger("HomeFadeIn");

        SetPageActive(homePageCanvas, true);
        SetPageActive(aboutPageCanvas, false);
    }

    // ---------------- Scene Transition ---------------- //
    public void GoToDancingScene()
    {
        pagesAnimator.SetTrigger("HomeFadeOut"); // fade out HomePage before scene change
        Invoke("LoadDancingScene", 1f);          // 1 second fade duration
    }

    private void LoadDancingScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("DancingCharacterScene");
    }
}
