using UnityEditor.Toolbars;
using UnityEngine;
using UnityEngine.UI;

public class StoryModeUIController : MonoBehaviour
{
    [SerializeField]
    private Button songButtonPrefab;
    [SerializeField]
    private Button difficultyButtonPrefab;

    private void Start()
    {
        foreach (StoryObject story in StoryManager.instance.SongOrder)
        {
            if (story.song != null)
            {
                // todo add song button
            }
        }
    }
}
