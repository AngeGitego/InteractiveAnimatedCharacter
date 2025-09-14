using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitToIntro : MonoBehaviour
{
    [Header("Scene Name")]
    public string introSceneName = "IntroScene"; // Set the exact name of your intro scene here

    // Call this function from the button OnClick
    public void GoToIntroScene()
    {
        SceneManager.LoadScene(introSceneName);
    }

    // Optional: Exit game if running as a build
    public void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // Stops play mode in Editor
#else
            Application.Quit(); // Closes the game in build
#endif
    }
}
