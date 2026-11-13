using NaughtyAttributes;
using System;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class CutsceneObject
{
    [SerializeField]
    private string nameOfCutscene;
    public Sprite[] frames;
}
public class CutsceneManager : MonoBehaviour
{
    [HideInInspector]
    public static CutsceneManager instance;
    [HideInInspector]
    public bool isPlayingCutscene = false;
    private Image cutsceneImage;
   
    [SerializeField]
    private CutsceneObject[] cutscene;

    [SerializeField]
    private float frameDelay = 3f;
    private int cutsceneIndex;
    private int frameIndex;
    private void Start()
    {
        if(instance != null && instance == this)
        {
            Destroy(gameObject);
        }
        
        instance = this;

        cutsceneImage = transform.GetChild(0).GetComponent<Image>();
        cutsceneImage.enabled = false;

    }

    public void PlayCutscene(int cutsceneIndex)
    {
        cutsceneImage.enabled = true;
        this.cutsceneIndex = cutsceneIndex;
        frameIndex = 0;
        NextCutScene();
        isPlayingCutscene = true;
    }
    private void NextCutScene()
    {
        cutsceneImage.sprite = cutscene[cutsceneIndex].frames[frameIndex]; 

        if(frameIndex < cutscene[cutsceneIndex].frames.Length-1)
        {
            frameIndex++;
            Invoke(nameof(NextCutScene),frameDelay);
        }
        else
        {
            Invoke(nameof(EndCutscene), frameDelay); 
        }
    }
    public void EndCutscene()
    {
        CancelInvoke();
        cutsceneImage.enabled=false;
        isPlayingCutscene=false;
    }
}
