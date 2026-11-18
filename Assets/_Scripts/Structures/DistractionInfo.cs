using System;
using UnityEngine;
using UnityEngine.Playables;

[Serializable]
public struct DistractionInfo
{
    public Sprite noteSprite;
    public PlayableAsset loopingCutscene;
    public PlayableAsset distractedCutscene;
}
