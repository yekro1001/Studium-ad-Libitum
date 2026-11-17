using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class AnalyticsDisclaimer : MonoBehaviour
{
    [SerializeField] private string initialScene;
    public void StartGame()
    {
        var sceneToLoad = initialScene;

        if (string.IsNullOrEmpty(sceneToLoad))
        {
            for (int i = 0; i < SceneManager.sceneCount; i++) {

                if (SceneManager.GetSceneAt(i) != SceneManager.GetActiveScene())
                {
                    sceneToLoad = SceneManager.GetSceneAt(i).name;
                }
            }
        }

        if (!string.IsNullOrEmpty(initialScene))
        {
            SceneManager.LoadScene(sceneToLoad);
        }
        else
        {
            Debug.LogError("Please configure your scenes in the build settings and set up the initial scene field!");
        }
    }
}
