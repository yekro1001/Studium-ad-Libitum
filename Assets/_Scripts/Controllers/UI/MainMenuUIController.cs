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
#if UNITY_WEBGL
        quitButton.gameObject.SetActive(false);
#endif
    }

    public void GoToScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);

        // for web builds Fmod needs to be triggered to load the bank files, so we need to call this function to make sure the audio works
        MusicManager.Instance.PlayTrack(soundForWeb);
        MusicManager.Instance.StopTrack();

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
