using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{
    public Animator fadeAnimator;  // assign FadeCanvas Animator
    private string sceneToLoad;

    public void FadeToScene(string sceneName)
    {
        sceneToLoad = sceneName;
        fadeAnimator.SetTrigger("FadeOut");
    }

    // This function is called by an Animation Event at the end of FadeOut
    public void OnFadeComplete()
    {
        SceneManager.LoadScene(sceneToLoad);
    }
}
