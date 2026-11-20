using System;
using System.Collections.Immutable;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class DistractionsController : MonoBehaviour
{
    [SerializeField]
    private Animator animator;
    [SerializeField]
    private DistractionInfo[] distractions;

    private PlayableDirector[,] _directors;

    public ImmutableArray<DistractionInfo> Distractions => distractions.ToImmutableArray();

    private void Awake()
    {
        _directors = new PlayableDirector[2, distractions.Length];
        for (int i = 0; i < distractions.Length; i++)
        {
            _directors[0, i] = new GameObject($"{distractions[i].loopingCutscene.name} director", new Type[] { typeof(PlayableDirector) }).GetComponent<PlayableDirector>();
            _directors[0, i].transform.SetParent(transform);
            _directors[0, i].playOnAwake = false;
            _directors[0, i].playableAsset = distractions[i].loopingCutscene;

            TimelineAsset timeline0 = _directors[0, i].playableAsset as TimelineAsset;
            foreach (TrackAsset track in timeline0.GetOutputTracks())
            {
                if (track is AnimationTrack)
                {
                    _directors[0, i].SetGenericBinding(track, animator);
                    break;
                }
            }

            _directors[1, i] = new GameObject($"{distractions[i].distractedCutscene.name} director", new Type[] { typeof(PlayableDirector) }).GetComponent<PlayableDirector>();
            _directors[1, i].transform.SetParent(transform);
            _directors[1, i].playOnAwake = false;
            _directors[1, i].playableAsset = distractions[i].distractedCutscene;

            TimelineAsset timeline1 = _directors[1, i].playableAsset as TimelineAsset;
            foreach (TrackAsset track in timeline1.GetOutputTracks())
            {
                if (track is AnimationTrack)
                {
                    _directors[1, i].SetGenericBinding(track, animator);
                    break;
                }
            }
        }
    }

    public void PlayCutscene(int cutsceneIndex, bool isLooping)
    {
        RevertCutscene(cutsceneIndex, isLooping);
        if (isLooping)
        {
            _directors[0, cutsceneIndex].extrapolationMode = DirectorWrapMode.Loop;
            _directors[0, cutsceneIndex].Play();
        }
        else
        {
            _directors[1, cutsceneIndex].Play();
        }
    }

    public void StopLoopingCutscene(int cutsceneIndex)
    {
        _directors[0, cutsceneIndex].extrapolationMode = DirectorWrapMode.None;
    }

    private void RevertCutscene(int cutsceneIndex, bool isLooping)
    {
        if (isLooping)
        {
            _directors[0, cutsceneIndex].Pause();
            _directors[0, cutsceneIndex].time = 0;
            _directors[0, cutsceneIndex].Evaluate();
        }
        else
        {
            _directors[1, cutsceneIndex].Pause();
            _directors[1, cutsceneIndex].time = 0;
            _directors[1, cutsceneIndex].Evaluate();
        }
    }
}
