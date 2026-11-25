using FMODUnity;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuUIController : MonoBehaviour
{
    [SerializeField]
    private Button quitButton;

    public FMODUnity.EventReference soundForWeb;


    private void Start()
    {
        // Starts FMOD while the menu shows. On WebGL its sound only unlocks on a click or tap made after it's running,
        // so the New Game press has to come after this, or the first scene stays silent until the next tap. Also starts the banks loading early
        _ = RuntimeManager.StudioSystem;


#if UNITY_WEBGL
        quitButton.gameObject.SetActive(false);
#endif
    }

    public void GoToScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);


    }

    public void LeaveGame()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
